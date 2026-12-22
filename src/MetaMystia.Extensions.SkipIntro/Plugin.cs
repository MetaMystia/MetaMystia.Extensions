// SPDX-License-Identifier: AGPL-3.0-only
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MetaMystia.Extensions.AddonKit;

namespace MetaMystia.Extensions.SkipIntro;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("MetaMystia", BepInDependency.DependencyFlags.SoftDependency)]
public sealed class Plugin : BasePlugin
{
    internal static readonly LocalizationCatalog<Text> Texts = new(() => GameLanguage.Current);

    internal static Plugin Instance { get; private set; } = null!;
    private ConfigEntry<bool> _enabled = null!;
    internal bool Enabled => _enabled.Value;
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
            Log.LogError($"Failed to save SkipIntro configuration: {exception.Message}");
            return false;
        }
        return true;
    }

    public override void Load()
    {
        Instance = this;
        LocalizationLoader.LoadEmbedded(Texts, Assembly.GetExecutingAssembly(), "MetaMystia.Extensions.SkipIntro.Locales.");
        Config.SaveOnConfigSet = false;
        _enabled = Config.Bind("General", "Enabled", true, Texts.Get(AddonLanguage.English, Text.ConfigDescription));
        if (!MetaMystiaIntegration.EnsureAvailable(this, MyPluginInfo.PLUGIN_NAME))
            return;
        var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        CommandRegistrationBridge.Install(harmony, root => SkipIntroCommand.Register(root, this));
        OptionalArgumentCompletion.Register(harmony, "skipintro", value =>
            value.Equals("on", StringComparison.OrdinalIgnoreCase) || value.Equals("off", StringComparison.OrdinalIgnoreCase),
            value => Plugin.Texts.Get(value.Equals("on", StringComparison.OrdinalIgnoreCase) ? Text.Enabled : Text.Disabled));
        CommandRegistrationBridge.InstallProjectLink(harmony);
        MetaMystiaExtensionStatus.Register(harmony, "SkipIntro");
        harmony.PatchAll(typeof(Plugin).Assembly);
        AddonTelemetry.ReportRun(harmony, "SkipIntro", MyPluginInfo.PLUGIN_VERSION, Log);
    }
}
