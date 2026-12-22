// SPDX-License-Identifier: AGPL-3.0-only
using HarmonyLib;

using MetaMystia.ConsoleSystem;
using MetaMystia.UI;

namespace MetaMystia.Extensions.AddonKit;

[HarmonyPatch(typeof(InGameConsole), "OnSubmit")]
internal static class OptionalSubmitPatch
{
    [HarmonyPrefix]
    internal static void OnSubmit_Prefix(CompletionEngine ____completion)
    {
        if (ConsoleCompletion.OptionalSubmit && !____completion.IsEngaged)
            ____completion.Dismiss();
    }
}
