// SPDX-License-Identifier: AGPL-3.0-only
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MetaMystia.Extensions.AddonKit;

namespace MetaMystia.Extensions.SkipQTE;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("MetaMystia", BepInDependency.DependencyFlags.SoftDependency)]
public sealed class Plugin : BasePlugin
{
    internal static readonly LocalizationCatalog<Text> Texts = new(() => GameLanguage.Current);

    internal static Plugin Instance { get; private set; } = null!;
    private ConfigEntry<bool> _enabled = null!;
    internal bool Enabled => _enabled.Value;
    private static bool? _gameVersionSupported;

    internal bool TrySetEnabled(bool value)
    {
        bool previous = _enabled.Value;
        _enabled.Value = value;
        try
        {
            Config.Save();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _enabled.Value = previous;
            Log.LogError($"Failed to save SkipQTE configuration: {exception.Message}");
            return false;
        }
        return true;
    }

    internal static bool EnsureGameVersionSupported()
    {
        if (_gameVersionSupported.HasValue)
            return _gameVersionSupported.Value;

        string? actual = Common.LoadingSceneManager.VersionData;
        if (string.IsNullOrEmpty(actual))
            return false;

        _gameVersionSupported = actual == "RELEASE 4.4.0e";
        if (!_gameVersionSupported.Value)
            MetaMystia.UI.InGameConsole.LogError(Texts.Get(Text.UnsupportedGameVersion, actual, "RELEASE 4.4.0e"));
        return _gameVersionSupported.Value;
    }

    public override void Load()
    {
        Instance = this;
        LocalizationLoader.LoadEmbedded(Texts, Assembly.GetExecutingAssembly(), "MetaMystia.Extensions.SkipQTE.Locales.");
        Config.SaveOnConfigSet = false;
        _enabled = Config.Bind("General", "Enabled", true, Texts.Get(AddonLanguage.English, Text.ConfigDescription));
        if (!MetaMystiaIntegration.EnsureAvailable(this, MyPluginInfo.PLUGIN_NAME, new(0, 31, 3)))
            return;
        var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        CommandRegistrationBridge.Install(harmony, root => SkipQTECommand.Register(root, this));
        CommandRegistrationBridge.InstallProjectLink(harmony);
        MetaMystiaExtensionStatus.Register(harmony, "SkipQTE");
        harmony.PatchAll(typeof(Plugin).Assembly);
        AddonTelemetry.ReportRun("SkipQTE", MyPluginInfo.PLUGIN_VERSION);
    }
}
