// SPDX-License-Identifier: AGPL-3.0-only
using System.Reflection;

using BepInEx.Unity.IL2CPP;
using BepInEx;

using HarmonyLib;

using MetaMystia.Extensions.AddonKit;

namespace MetaMystia.Extensions.Give;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("MetaMystia", BepInDependency.DependencyFlags.SoftDependency)]
public sealed class Plugin : BasePlugin
{
    internal static readonly LocalizationCatalog<Text> Texts = new(() => GameLanguage.Current);

    public override void Load()
    {
        LocalizationLoader.LoadEmbedded(Texts, Assembly.GetExecutingAssembly(), "MetaMystia.Extensions.Give.Locales.");
        if (!MetaMystiaIntegration.EnsureAvailable(this, MyPluginInfo.PLUGIN_NAME))
            return;
        var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        CommandRegistrationBridge.Install(harmony, GiveCommand.Register);
        CommandRegistrationBridge.InstallProjectLink(harmony);
        MetaMystiaExtensionStatus.Register(harmony, "Give");
        harmony.PatchAll(typeof(Plugin).Assembly);
        AddonTelemetry.ReportRun(harmony, "Give", MyPluginInfo.PLUGIN_VERSION, Log);
    }
}
