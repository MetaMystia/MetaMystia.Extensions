// SPDX-License-Identifier: AGPL-3.0-only
using HarmonyLib;

using MetaMystia.ConsoleSystem;
using MetaMystia.UI;

namespace MetaMystia.Extensions.AddonKit;

internal static class OptionalArgumentCompletion
{
    private const string PredicatesKey = "Commands.TerminalArguments";
    private const string PatchKey = "Commands.OptionalArgumentsPatched";

    internal static void Register(Harmony harmony, string command, Func<string, bool> isTerminal, Func<string, string?> describe)
    {
        var state = AddonSharedState.Data;
        lock (state)
        {
            if (!state.ContainsKey(PatchKey))
            {
                harmony.Patch(AccessTools.Method(typeof(CommandRegistry), nameof(CommandRegistry.Complete)),
                    postfix: new HarmonyMethod(AccessTools.Method(typeof(OptionalArgumentCompletion), nameof(Complete_Postfix))));
                harmony.Patch(AccessTools.Method(typeof(CompletionEngine), nameof(CompletionEngine.Accept)),
                    postfix: new HarmonyMethod(AccessTools.Method(typeof(OptionalArgumentCompletion), nameof(Accept_Postfix))));
                harmony.Patch(AccessTools.Method(typeof(InGameConsole), "OnSubmit"),
                    prefix: new HarmonyMethod(AccessTools.Method(typeof(OptionalArgumentCompletion), nameof(OnSubmit_Prefix))));
                state[PatchKey] = true;
            }
            if (!state.TryGetValue(PredicatesKey, out var value))
                state[PredicatesKey] = value = new Dictionary<string, (Func<string, bool> IsTerminal, Func<string, string?> Describe)>(StringComparer.OrdinalIgnoreCase);
            ((Dictionary<string, (Func<string, bool> IsTerminal, Func<string, string?> Describe)>)value)[command] = (isTerminal, describe);
        }
    }

    internal static void Complete_Postfix(string text, ref CompletionResult? __result)
    {
        if (IsTerminal(text)) { __result = null; return; }
        if (!TryGetCommand(text, out var command, out bool root)) return;
        if (root && text.Length > 0 && !char.IsWhiteSpace(text[^1]))
        {
            CompletionResult? next = CommandRegistry.Complete(text + " ");
            if (next == null || next.Items.Count == 0) return;
            __result = new CompletionResult(text.Length,
                next.Items.Select(item => item with { Label = " " + item.Label }).ToList(), next.Usage);
            return;
        }
        if (__result == null || __result.Items.Count == 0) return;
        __result = new CompletionResult(__result.Start,
            __result.Items.Select(item => item with { Detail = command.Describe(item.Label) ?? item.Detail }).ToList(),
            __result.Usage);
    }

    internal static void Accept_Postfix(CompletionEngine __instance, ref string __result)
    {
        string text = __result.TrimEnd();
        if (text.Length == __result.Length || !IsTerminal(text)) return;
        __result = text;
        __instance.Refresh(text);
    }

    internal static void OnSubmit_Prefix(string text, CompletionEngine ____completion)
    {
        if (____completion.IsEngaged) return;
        if (IsRegisteredRoot(text)) ____completion.Dismiss();
    }

    private static bool IsRegisteredRoot(string text)
    {
        string command = text.Trim();
        if (!command.StartsWith('/') || command.Contains(' ')) return false;
        return TryGetCommand(command, out _, out bool root) && root;
    }

    private static bool TryGetCommand(string text,
        out (Func<string, bool> IsTerminal, Func<string, string?> Describe) command, out bool root)
    {
        command = default;
        root = false;
        string input = text.TrimStart();
        if (!input.StartsWith('/')) return false;
        int separator = input.IndexOf(' ');
        root = separator < 0;
        string name = root ? input[1..] : input[1..separator];
        var state = AddonSharedState.Data;
        lock (state)
            return state.TryGetValue(PredicatesKey, out var value)
                && ((Dictionary<string, (Func<string, bool>, Func<string, string?>)>)value).TryGetValue(name, out command);
    }

    private static bool IsTerminal(string text)
    {
        string input = text.Trim();
        int separator = input.IndexOf(' ');
        return separator > 1 && TryGetCommand(input, out var command, out _)
            && command.IsTerminal(input[(separator + 1)..].Trim());
    }
}
