// SPDX-License-Identifier: AGPL-3.0-only
using Cysharp.Threading.Tasks;

using HarmonyLib;

using NightScene.UI;

namespace MetaMystia.Extensions.SkipQTE;

[HarmonyPatch(typeof(NightScene.UI.WorkSceneSustainedPannel))]
internal static class WorkSceneSustainedPannelPatch
{
    private static bool _startingCookQte;

    [HarmonyPatch(nameof(WorkSceneSustainedPannel.OpenQTEPanelForCook))]
    [HarmonyPrefix]
    private static void OpenQTEPanelForCook_Prefix()
    {
        _startingCookQte = Plugin.Instance.Enabled;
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
