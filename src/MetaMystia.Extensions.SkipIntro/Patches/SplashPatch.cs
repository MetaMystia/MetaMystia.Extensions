// SPDX-License-Identifier: AGPL-3.0-only
using HarmonyLib;

using Il2CppInterop.Runtime.InteropTypes.Arrays;

using TMPro;

namespace MetaMystia.Extensions.SkipIntro;

[HarmonyPatch(typeof(SplashScene.SceneManager))]
internal static class SplashPatch
{
    [HarmonyPatch(nameof(SplashScene.SceneManager.Start))]
    [HarmonyPrefix]
    internal static void Start_Prefix(SplashScene.SceneManager __instance)
    {
        if (!Plugin.Instance.Enabled)
            return;
        __instance.splashVisuals = new Il2CppReferenceArray<SplashScene.SceneManager.SplashVisualPair>(0);
        // In the startup scene, the skip hint is a sibling of the cloud sync panel.
        var hint = __instance.syncWithSteamVisual.transform.parent.Find("Text (TMP)");
        var text = hint != null ? hint.GetComponent<TMP_Text>() : null;
        if (text != null)
            text.enabled = false;
    }
}
