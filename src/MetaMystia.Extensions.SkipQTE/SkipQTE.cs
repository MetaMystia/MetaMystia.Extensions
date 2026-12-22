// SPDX-License-Identifier: AGPL-3.0-only
using System.Collections;

using BepInEx.Unity.IL2CPP.Utils.Collections;
using HarmonyLib;
using Il2CppInterop.Runtime;

using Cysharp.Threading.Tasks;
using GameData.RunTime.Common;
using MetaMystia.Multiplayer;
using MetaMystia.UI;
using NightScene.EventUtility;
using NightScene.UI;
using UnityEngine;

namespace MetaMystia.Extensions.SkipQTE;

internal static class QTEState
{
    private static bool _onlineNotified;
    private static Il2CppSystem.Action? _evaluation;
    private static Il2CppSystem.Action? _patience;
    private static Il2CppSystem.Action? _delivery;
    private static readonly Il2CppSystem.Action EvaluationEnded = DelegateSupport.ConvertDelegate<Il2CppSystem.Action>((Action)(() => _evaluation = null))!;
    private static readonly Il2CppSystem.Action PatienceEnded = DelegateSupport.ConvertDelegate<Il2CppSystem.Action>((Action)(() => _patience = null))!;
    private static readonly Il2CppSystem.Action DeliveryEnded = DelegateSupport.ConvertDelegate<Il2CppSystem.Action>((Action)(() => _delivery = null))!;

    internal static bool IsOnline()
    {
        bool online = GameSession.IsConnectingOrOnline;
        if (online && Plugin.Instance.Enabled && !_onlineNotified)
            InGameConsole.ShowPassive(Plugin.Texts.Get(Text.OnlineDisabled));
        _onlineNotified = online && Plugin.Instance.Enabled;
        return online;
    }

    internal static IEnumerator Maintain(EventManager manager)
    {
        float nextRefresh = 0f;
        while (manager != null && RunTimeScheduler.CurrentGamePhase == RunTimeScheduler.GamePhase.Work)
        {
            if (IsOnline() || !Plugin.Instance.Enabled)
                Clear();
            else if (Time.time >= nextRefresh)
            {
                nextRefresh = Time.time + 1f;
                if (_evaluation == null)
                    manager.GuestInstantEvaluate(86400, out _evaluation, EvaluationEnded);
                if (_patience == null)
                    manager.GuestPatientFreeze(86400, out _patience, PatienceEnded);
                if (_delivery == null)
                    manager.ThrowDeliver(86400, out _delivery, DeliveryEnded);
            }
            yield return null;
        }
        if (manager != null)
            Clear();
        _evaluation = _patience = _delivery = null;
    }

    private static void Clear()
    {
        _evaluation?.Invoke();
        _patience?.Invoke();
        _delivery?.Invoke();
        _evaluation = _patience = _delivery = null;
    }
}

[HarmonyPatch(typeof(NightScene.EventUtility.EventManager))]
internal static class EventManagerPatch
{
    [HarmonyPatch(nameof(EventManager.StartGuestSpawningAndTiming))]
    [HarmonyPostfix]
    private static void StartGuestSpawningAndTiming_Postfix(EventManager __instance)
    {
        if (Plugin.EnsureGameVersionSupported())
            __instance.StartCoroutine(QTEState.Maintain(__instance).WrapToIl2Cpp());
    }
}

[HarmonyPatch(typeof(NightScene.UI.WorkSceneSustainedPannel))]
internal static class WorkSceneSustainedPannelPatch
{
    private static bool _startingCookQte;

    [HarmonyPatch(nameof(WorkSceneSustainedPannel.OpenQTEPanelForCook))]
    [HarmonyPrefix]
    private static void OpenQTEPanelForCook_Prefix()
    {
        _startingCookQte = Plugin.Instance.Enabled && Plugin.EnsureGameVersionSupported();
    }

    [HarmonyPatch(nameof(WorkSceneSustainedPannel.OpenQTEPanelForCook))]
    [HarmonyPostfix]
    private static void OpenQTEPanelForCook_Postfix()
    {
        _startingCookQte = false;
    }

    [HarmonyPatch(nameof(WorkSceneSustainedPannel.OpenQTEPanelInternalAsync))]
    [HarmonyPrefix]
    private static bool OpenQTEPanelInternalAsync_Prefix(ref UniTask<float> __result)
    {
        if (!_startingCookQte)
            return true;

        _startingCookQte = false;
        __result = new UniTask<float>(1f);
        return false;
    }
}

[HarmonyPatch(typeof(MetaMystia.Multiplayer.GameSession))]
internal static class GameSessionPatch
{
    [HarmonyPatch(nameof(GameSession.StartHost))]
    [HarmonyPostfix]
    private static void StartHost_Postfix()
    {
        QTEState.IsOnline();
    }

    [HarmonyPatch(nameof(GameSession.Connect))]
    [HarmonyPostfix]
    private static void Connect_Postfix()
    {
        QTEState.IsOnline();
    }

    [HarmonyPatch(nameof(GameSession.ConnectOfficial))]
    [HarmonyPostfix]
    private static void ConnectOfficial_Postfix()
    {
        QTEState.IsOnline();
    }

    [HarmonyPatch(nameof(GameSession.Stop))]
    [HarmonyPostfix]
    private static void Stop_Postfix()
    {
        QTEState.IsOnline();
    }
}
