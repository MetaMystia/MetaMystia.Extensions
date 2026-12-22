// SPDX-License-Identifier: AGPL-3.0-only
using System.Reflection;

namespace HarmonyLib
{
    public sealed class HarmonyMethod { public HarmonyMethod(MethodInfo? method) => _ = method; }
    public sealed class Harmony
    {
        internal int PatchCount { get; private set; }
        public void Patch(MethodInfo? target, HarmonyMethod? prefix = null, HarmonyMethod? postfix = null) => PatchCount++;
    }
    internal static class AccessTools
    {
        public static FieldInfo? Field(Type type, string name) =>
            type.GetField(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);
        public static MethodInfo? Method(Type type, string name, Type[]? parameters = null) =>
            parameters == null
                ? type.GetMethod(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance)
                : type.GetMethod(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance,
                    null, parameters, null);
    }
}

namespace MetaMystia.ConsoleSystem
{
    internal readonly record struct Suggestion(string Label, string? Detail, bool AppendSpace = true);
    internal sealed record CompletionResult(int Start, List<Suggestion> Items, string? Usage);
    internal static class CommandRegistry
    {
        internal static Func<string, CompletionResult?>? Provider;
        public static CompletionResult? Complete(string text)
        {
            var result = Provider?.Invoke(text);
            MetaMystia.Extensions.AddonKit.OptionalArgumentCompletion.Complete_Postfix(text, ref result);
            return result;
        }
    }
    internal sealed class CompletionEngine
    {
        internal bool IsEngaged { get; set; }
        internal bool Dismissed { get; private set; }
        internal string? Refreshed { get; private set; }
        public string Accept(int index) => "";
        public void Dismiss() => Dismissed = true;
        public void Refresh(string text) => Refreshed = text;
    }
}

namespace MetaMystia.UI
{
    internal static class InGameConsole { private static void OnSubmit(string text) { } }
}
