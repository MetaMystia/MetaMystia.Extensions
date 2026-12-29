// SPDX-License-Identifier: AGPL-3.0-only
using BepInEx.Unity.IL2CPP.Utils.Collections;

using HarmonyLib;

using NightScene.EventUtility;

namespace MetaMystia.Extensions.SkipQTE;

[HarmonyPatch(typeof(NightScene.EventUtility.EventManager))]
internal static class EventManagerPatch
{
    [HarmonyPatch(nameof(EventManager.StartGuestSpawningAndTiming))]
    [HarmonyPostfix]
    private static void StartGuestSpawningAndTiming_Postfix(EventManager __instance)
    {
        __instance.StartCoroutine(QTEState.Maintain(__instance).WrapToIl2Cpp());
    }
}
