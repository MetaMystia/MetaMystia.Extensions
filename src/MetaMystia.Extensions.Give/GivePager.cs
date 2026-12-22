// SPDX-License-Identifier: AGPL-3.0-only
using MetaMystia.ConsoleSystem;
using MetaMystia.Extensions.AddonKit;
using MetaMystia.UI;

namespace MetaMystia.Extensions.Give;

internal static class GivePager
{
    private const int PageSize = 8;

    internal static void Open(string category, Action<string> output)
    {
        var items = GiveItems.All(category);
        if (items.Count == 0) { output(Plugin.Texts.Get(TextId.EmptyList)); return; }
        int pages = (items.Count + PageSize - 1) / PageSize;
        void Show(int page, Action<string> destination)
        {
            var lines = new List<string> { ConsoleFormat.Header(Plugin.Texts.Get(TextId.ListHeader, category, page + 1, pages)) };
            lines.AddRange(items.Skip(page * PageSize).Take(PageSize).Select(item => $"  {item.Id}  {ConsoleFormat.Plain(item.Name)}"));
            lines.Add(ConsoleFormat.Dim(Plugin.Texts.Get(TextId.ListHint)));
            destination(string.Join("\n", lines));
        }
        ConsolePager.Open(pages, page => Show(page, InGameConsole.LogToConsole),
            () => InGameConsole.LogToConsole(ConsoleFormat.Dim(Plugin.Texts.Get(TextId.PageBoundary))));
        Show(0, output);
    }
}
