// SPDX-License-Identifier: AGPL-3.0-only
using HarmonyLib;

using MetaMystia.ConsoleSystem;

namespace MetaMystia.Extensions.AddonKit;

[HarmonyPatch(typeof(CompletionEngine))]
internal static class CompletionInsertionPatch
{
    [HarmonyPatch(nameof(CompletionEngine.Accept))]
    [HarmonyPrefix]
    internal static void Accept_Prefix(CompletionEngine __instance, int index, out (Suggestion Item, string Value)? __state)
    {
        Suggestion item = __instance.Items[index];
        __state = ConsoleCompletion.Replacements.TryGetValue(item, out string? value) ? (item, value) : null;
    }

    [HarmonyPatch(nameof(CompletionEngine.Accept))]
    [HarmonyPostfix]
    internal static void Accept_Postfix(CompletionEngine __instance, ref string __result, (Suggestion Item, string Value)? __state)
    {
        if (__state is not { } replacement) return;
        string text = Replace(__result, replacement.Item, replacement.Value, replacement.Item.AppendSpace);
        if (text == __result) return;
        __result = text;
        __instance.Refresh(text);
    }

    [HarmonyPatch(nameof(CompletionEngine.Cycle))]
    [HarmonyPrefix]
    internal static void Cycle_Prefix(CompletionEngine __instance, out (Suggestion Item, string Value)?[] __state)
        => __state = __instance.Items.Select(item => ConsoleCompletion.Replacements.TryGetValue(item, out string? value)
            ? ((Suggestion, string)?)(item, value) : null).ToArray();

    [HarmonyPatch(nameof(CompletionEngine.Cycle))]
    [HarmonyPostfix]
    internal static void Cycle_Postfix(CompletionEngine __instance, ref string? __result, (Suggestion Item, string Value)?[] __state)
    {
        if (__result == null || __instance.Selected >= __state.Length || __state[__instance.Selected] is not { } replacement) return;
        __result = Replace(__result, replacement.Item, replacement.Value, false);
    }

    internal static string Replace(string text, Suggestion item, string value, bool appendedSpace)
    {
        string suffix = item.Label + (appendedSpace ? " " : "");
        return text.EndsWith(suffix, StringComparison.Ordinal)
            ? text[..^suffix.Length] + value + (appendedSpace ? " " : "")
            : text;
    }
}
