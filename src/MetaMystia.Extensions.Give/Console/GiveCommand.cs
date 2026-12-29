// SPDX-License-Identifier: AGPL-3.0-only
using System.CommandLine.Invocation;
using System.CommandLine;

using GameData.RunTime.Common;

using MetaMystia.ConsoleSystem;

namespace MetaMystia.Extensions.Give;

internal static class GiveCommand
{
    internal static void Register(RootCommand root)
    {
        if (root.Children.OfType<Command>().Any(command => command.Name.Equals("give", StringComparison.OrdinalIgnoreCase)))
            return;
        var give = new Command("give", Plugin.Texts.Get(Text.Description));
        foreach (string action in new[] { "add", "set" })
        {
            var args = new Argument<string[]>("arguments") { Arity = ArgumentArity.OneOrMore, Description = Plugin.Texts.Get(Text.Arguments) };
            var command = new Command(action, Plugin.Texts.Get(action == "add" ? Text.AddDescription : Text.SetDescription)) { args };
            command.SetHandler(context => Change(context, action, args));
            give.AddCommand(command);
        }
        var category = new Argument<string>("category", Plugin.Texts.Get(Text.Category)).FromAmong(GiveItems.Categories);
        var list = new Command("list", Plugin.Texts.Get(Text.ListDescription)) { category };
        list.SetHandler(context => List(context, category));
        give.AddCommand(list);
        root.AddCommand(give);
    }

    private static void Change(InvocationContext context, string action, Argument<string[]> argument)
    {
        if (!GiveItems.Ready || !IsPlayable() || !GiveItems.StorageReady)
        {
            context.Log(ConsoleFormat.Err(Plugin.Texts.Get(Text.NotReady)));
            return;
        }
        var parsed = GiveArguments.Parse(action, context.ParseResult.GetValueForArgument(argument), RunTimeStorage.MAX_OBJECT_COUNT);
        if (parsed.Error != GiveArgumentError.None)
        {
            context.Log(ConsoleFormat.Err(parsed.Error == GiveArgumentError.Count
                ? Plugin.Texts.Get(Text.InvalidCount, RunTimeStorage.MAX_OBJECT_COUNT)
                : Plugin.Texts.Get(Text.InvalidArguments)));
            return;
        }
        string? category = parsed.Category;
        string name = parsed.Name;
        int amount = parsed.Count;
        bool numeric = int.TryParse(name, out int id);
        var matches = GiveItems.All(category).Where(item => numeric ? item.Id == id : item.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).ToList();
        if (matches.Count == 0)
        {
            context.Log(ConsoleFormat.Err(Plugin.Texts.Get(Text.NotFound, ConsoleFormat.Plain(name))));
            return;
        }
        if (matches.Count > 1)
        {
            context.Log(ConsoleFormat.Warn(Plugin.Texts.Get(Text.Ambiguous)));
            foreach (var match in matches)
                context.Log($"  {match.Category} {match.Id} {ConsoleFormat.Plain(match.Name)}");
            return;
        }
        var item = matches[0];
        int before = GiveItems.Count(item);
        if (before < 0)
        {
            context.Log(ConsoleFormat.Err(Plugin.Texts.Get(Text.Infinite, ConsoleFormat.Plain(item.Name))));
            return;
        }
        int target = GiveArguments.Target(action, before, amount, RunTimeStorage.MAX_OBJECT_COUNT);
        GiveItems.Change(item, target - before);
        int after = GiveItems.Count(item);
        context.Log(ConsoleFormat.Ok(Plugin.Texts.Get(Text.Result, ConsoleFormat.Plain(item.Name), before, after)));
    }

    private static void List(InvocationContext context, Argument<string> category)
    {
        if (!GiveItems.Ready || !IsPlayable())
        {
            context.Log(ConsoleFormat.Err(Plugin.Texts.Get(Text.NotReady)));
            return;
        }
        GivePager.Open(context.ParseResult.GetValueForArgument(category).ToLowerInvariant(), context.Log);
    }

    private static bool IsPlayable() => GameFlow.LocalScene is Common.UI.Scene.DayScene or Common.UI.Scene.IzakayaPrepScene or Common.UI.Scene.WorkScene;
}
