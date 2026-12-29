// SPDX-License-Identifier: AGPL-3.0-only
using System.Text;

using HarmonyLib;

using MetaMystia.ConsoleSystem;

namespace MetaMystia.Extensions.Give;

[HarmonyPatch(typeof(CommandRegistry), nameof(CommandRegistry.Complete))]
internal static class GiveCompletion
{
    [HarmonyPostfix]
    internal static void Complete_Postfix(string text, ref CompletionResult? __result)
    {
        if (!text.StartsWith("/give ", StringComparison.OrdinalIgnoreCase))
            return;
        var words = new List<string>();
        var value = new StringBuilder();
        bool quoted = false;
        int start = 1;
        for (int i = 1; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '"')
            {
                quoted = !quoted;
                continue;
            }
            if (c == ' ' && !quoted)
            {
                if (value.Length > 0)
                {
                    words.Add(value.ToString());
                    value.Clear();
                }
                start = i + 1;
            }
            else
                value.Append(c);
        }
        string partial = value.ToString();
        if (words.Count < 2 || !words[0].Equals("give", StringComparison.OrdinalIgnoreCase))
            return;
        string action = words[1].ToLowerInvariant();
        if (action is not ("add" or "set" or "list"))
            return;
        var args = words.Skip(2).ToArray();
        var candidates = new List<Suggestion>();
        string? usage = __result?.Usage;
        bool submitWhenUnengaged = false;
        if (action == "list")
        {
            if (args.Length > 0 || GiveItems.Categories.Contains(partial, StringComparer.OrdinalIgnoreCase))
            {
                __result = null;
                return;
            }
            candidates.AddRange(Categories(appendSpace: false));
        }
        else
        {
            bool hasCategory = args.Length > 0 && GiveItems.Categories.Contains(args[0], StringComparer.OrdinalIgnoreCase);
            int objectIndex = hasCategory ? 1 : 0;
            string categoryHint = hasCategory ? args[0] : Plugin.Texts.Get(Text.OptionalCategory);
            usage = ConsoleFormat.Plain(Plugin.Texts.Get(action == "add" ? Text.AddUsage : Text.SetUsage, categoryHint));
            if (args.Length == objectIndex)
            {
                if (args.Length == 0)
                    candidates.AddRange(Categories(appendSpace: true));
                if (GiveItems.Ready)
                {
                    string? category = hasCategory ? args[0] : null;
                    var items = GiveItems.All(category);
                    bool numeric = int.TryParse(partial, out int itemId);
                    if (hasCategory && numeric && items.Any(item => item.Id == itemId))
                    {
                        __result = new CompletionResult(text.Length, Quantities(action, " "), usage)
                        {
                            SubmitWhenUnengaged = action == "add"
                        };
                        return;
                    }
                    foreach (var item in items)
                    {
                        if (numeric ? !item.Id.ToString().StartsWith(partial, StringComparison.OrdinalIgnoreCase)
                            : !item.Name.Contains(partial, StringComparison.OrdinalIgnoreCase))
                            continue;
                        candidates.Add(new Suggestion(item.Name, $"{item.Category} {item.Id}", action == "set")
                        {
                            InsertText = category == null ? $"{item.Category} {item.Id}" : item.Id.ToString()
                        });
                    }
                }
            }
            else if (args.Length == objectIndex + 1)
            {
                submitWhenUnengaged = action == "add" && partial.Length == 0;
                candidates.AddRange(Quantities(action, ""));
                if (int.TryParse(partial, out _))
                {
                    __result = null;
                    return;
                }
            }
            else
            {
                __result = null;
                return;
            }
        }
        var filtered = candidates.Where(c => Unquote(c.Label).Contains(partial, StringComparison.OrdinalIgnoreCase)
                || (c.Detail?.Contains(partial, StringComparison.OrdinalIgnoreCase) ?? false))
            .Distinct().ToList();
        if (filtered.Count(c => Unquote(c.Label).Equals(partial, StringComparison.OrdinalIgnoreCase)) == 1)
        {
            filtered.Clear();
            if (action == "add")
            {
                __result = null;
                return;
            }
        }
        __result = new CompletionResult(start, filtered, usage) { SubmitWhenUnengaged = submitWhenUnengaged };
    }

    private static List<Suggestion> Quantities(string action, string prefix)
    {
        string[] counts = action == "set" ? ["0", "1", "10", "100"] : ["1", "10", "100"];
        return counts.Select(count => new Suggestion(prefix + count, null, false)).ToList();
    }

    private static IEnumerable<Suggestion> Categories(bool appendSpace)
    {
        yield return new Suggestion("ingredient", Plugin.Texts.Get(Text.IngredientCategory), appendSpace);
        yield return new Suggestion("beverage", Plugin.Texts.Get(Text.BeverageCategory), appendSpace);
        yield return new Suggestion("food", Plugin.Texts.Get(Text.FoodCategory), appendSpace);
    }

    private static string Unquote(string value) => value.Trim('"');
}
