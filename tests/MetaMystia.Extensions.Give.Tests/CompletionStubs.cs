// SPDX-License-Identifier: AGPL-3.0-only
namespace HarmonyLib
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    internal sealed class HarmonyPatch : Attribute
    {
        public HarmonyPatch() { }
        public HarmonyPatch(Type type) { }
        public HarmonyPatch(string method) { }
        public HarmonyPatch(Type type, string method) { }
    }
    [AttributeUsage(AttributeTargets.Method)]
    internal sealed class HarmonyPrefix : Attribute { }
    [AttributeUsage(AttributeTargets.Method)]
    internal sealed class HarmonyPostfix : Attribute { }
}

namespace MetaMystia.ConsoleSystem
{
    internal readonly record struct Suggestion(string Label, string? Detail, bool AppendSpace = true);
    internal sealed record CompletionResult(int Start, List<Suggestion> Items, string? Usage);
    internal static class CommandRegistry { public static void Complete() { } }
    internal sealed class CompletionEngine
    {
        internal IReadOnlyList<Suggestion> Items { get; set; } = [];
        internal int Selected { get; set; }
        internal string? Refreshed;
        internal bool IsEngaged { get; set; }
        internal bool Dismissed { get; private set; }
        public void Dismiss() => Dismissed = true;
        public string Accept(int index) => "";
        public string? Cycle(bool reverse) => null;
        public void Refresh(string text) => Refreshed = text;
    }
    internal static class ConsoleFormat
    {
        public static string Header(string text) => text;
        public static string Dim(string text) => text;
        public static string Plain(string text) => text;
    }
}

namespace MetaMystia.Extensions.Give
{
    internal readonly record struct GiveItem(string Category, int Id, string Name);
    internal static class GiveItems
    {
        internal static readonly string[] Categories = GiveArguments.Categories;
        internal static bool Ready => true;
        internal static List<GiveItem> All(string? category = null) =>
            new[] { new GiveItem("ingredient", 0, "Rice"), new GiveItem("ingredient", 101, "Pork"), new GiveItem("ingredient", 102, "Egg"),
                new GiveItem("beverage", 201, "Tea"), new GiveItem("food", 900, "Pork"), new GiveItem("food", 901, "Pork") }
                .Concat(Enumerable.Range(0, 9).Select(i => new GiveItem("food", i, $"Food{i}")))
                .Where(item => category == null || item.Category == category).ToList();
    }
    internal static class Plugin
    {
        internal static readonly FakeTexts Texts = new();
        internal sealed class FakeTexts { internal string Get(TextId id, params object[] args) => id + " " + string.Join(" ", args); }
    }
}

namespace TMPro
{
    internal sealed class TMP_InputField { public string text = ""; }
}

namespace UnityEngine
{
    internal enum KeyCode { LeftArrow, RightArrow }
    internal static class Input
    {
        internal static KeyCode? Pressed;
        internal static string compositionString = "";
        internal static bool GetKeyDown(KeyCode key) => Pressed == key;
    }
}

namespace MetaMystia.UI
{
    internal static class InGameConsole
    {
        internal static readonly List<string> Messages = [];
        internal static void LogToConsole(string message) => Messages.Add(message);
    }
}
