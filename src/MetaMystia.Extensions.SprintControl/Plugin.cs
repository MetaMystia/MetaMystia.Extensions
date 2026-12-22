// SPDX-License-Identifier: AGPL-3.0-only
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

using MetaMystia.Extensions.AddonKit;

namespace MetaMystia.Extensions.SprintControl;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("MetaMystia", BepInDependency.DependencyFlags.SoftDependency)]
public sealed class Plugin : BasePlugin
{
    internal static Plugin Instance { get; private set; } = null!;

    private ConfigEntry<float> _sprintMultiplier = null!;

    internal float SprintMultiplier => SprintMath.IsValidMultiplier(_sprintMultiplier.Value)
        ? _sprintMultiplier.Value
        : SprintMath.DefaultMultiplier;

    public override void Load()
    {
        Instance = this;
        SprintLocalization.Initialize();
        _sprintMultiplier = Config.Bind(
            "SpeedUp",
            "Multiplier",
            SprintMath.DefaultMultiplier,
            new ConfigDescription(
                SprintLocalization.Get(
                    AddonLanguage.English,
                    SprintText.ConfigMultiplierDescription),
                new AcceptableValueRange<float>(SprintMath.MinMultiplier, SprintMath.MaxMultiplier)));

        if (!SprintMath.IsValidMultiplier(_sprintMultiplier.Value))
        {
            Log.LogWarning(
                $"Invalid sprint multiplier {_sprintMultiplier.Value}; restoring {SprintMath.DefaultMultiplier}.");
            _sprintMultiplier.Value = SprintMath.DefaultMultiplier;
        }

        if (!MetaMystiaIntegration.EnsureAvailable(this, MyPluginInfo.PLUGIN_NAME))
        {
            return;
        }

        var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        CommandRegistrationBridge.Install(
            harmony,
            root => SprintCommand.Register(root, this));
        OptionalArgumentCompletion.Register(harmony, "sprint", value =>
            value.Equals("reset", StringComparison.OrdinalIgnoreCase) || SprintMath.TryParseMultiplier(value, out _),
            value => value.Equals("reset", StringComparison.OrdinalIgnoreCase)
                ? SprintLocalization.Get(SprintText.ResetSuccess, SprintMath.FormatMultiplier(SprintMath.DefaultMultiplier))
                : SprintLocalization.Get(SprintText.SetSuccess, value));
        CommandRegistrationBridge.InstallProjectLink(harmony);
        MetaMystiaExtensionStatus.Register(harmony, "SprintControl");
        harmony.PatchAll(typeof(Plugin).Assembly);
        AddonTelemetry.ReportRun(harmony, "SprintControl", MyPluginInfo.PLUGIN_VERSION, Log);
        Log.LogInfo($"Sprint multiplier: {SprintMath.FormatMultiplier(SprintMultiplier)}");
    }

    internal bool TrySetSprintMultiplier(float multiplier)
    {
        if (!SprintMath.IsValidMultiplier(multiplier))
            throw new ArgumentOutOfRangeException(nameof(multiplier));

        float previous = _sprintMultiplier.Value;
        _sprintMultiplier.Value = multiplier;
        try
        {
            Config.Save();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _sprintMultiplier.Value = previous;
            Log.LogError($"Failed to save sprint configuration: {exception.Message}");
            return false;
        }

        SprintRuntimeController.RefreshActiveMultiplier();
        return true;
    }

    internal bool TryResetSprintMultiplier() =>
        TrySetSprintMultiplier(SprintMath.DefaultMultiplier);
}
