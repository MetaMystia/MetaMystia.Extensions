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
    internal readonly record struct Suggestion(string Label, string? Detail, bool AppendSpace = true)
    {
        public string? InsertText { get; init; }
    }
    internal sealed record CompletionResult(int Start, List<Suggestion> Items, string? Usage)
    {
        public bool SubmitWhenUnengaged { get; init; }
    }
    internal static class CommandRegistry { public static void Complete() { } }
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

namespace MetaMystia.UI
{
    internal static class InGameConsole
    {
        internal static readonly List<string> Messages = [];
        internal static Action<int>? ShowPage;
        internal static Action? ShowBoundary;
        internal static int Pages;
        internal static void OpenPager(int pages, Action<int> showPage, Action showBoundary)
            => (Pages, ShowPage, ShowBoundary) = (pages, showPage, showBoundary);
        internal static void LogToConsole(string message) => Messages.Add(message);
    }
}
