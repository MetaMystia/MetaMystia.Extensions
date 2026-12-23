// SPDX-License-Identifier: AGPL-3.0-only
using System.CommandLine;
using System.CommandLine.Completions;
using System.CommandLine.Invocation;

using MetaMystia.ConsoleSystem;

namespace MetaMystia.Extensions.SkipIntro;

internal static class SkipIntroCommand
{
    internal static void Register(RootCommand root, Plugin plugin)
    {
        if (root.Children.OfType<Command>().Any(command =>
                command.Name.Equals("skipintro", StringComparison.OrdinalIgnoreCase)))
            return;

        var argument = new Argument<string>("state", () => "")
        {
            Arity = ArgumentArity.ZeroOrOne,
            Description = Plugin.Texts.Get(Text.CommandArgument)
        }.AddCompletions((CompletionContext _) =>
        [
            new CompletionItem("on", detail: Plugin.Texts.Get(Text.CompletionOn)),
            new CompletionItem("off", detail: Plugin.Texts.Get(Text.CompletionOff))
        ]);
        var command = new Command("skipintro", Plugin.Texts.Get(Text.CommandDescription)) { argument };
        command.SetHandler(context => Handle(context, argument, plugin));
        root.AddCommand(command);
    }

    private static void Handle(InvocationContext context, Argument<string> argument, Plugin plugin)
    {
        string value = (context.ParseResult.GetValueForArgument(argument) ?? "").Trim();
        bool enabled;
        if (value.Length == 0)
            enabled = !plugin.Enabled;
        else if (value.Equals("on", StringComparison.OrdinalIgnoreCase))
            enabled = true;
        else if (value.Equals("off", StringComparison.OrdinalIgnoreCase))
            enabled = false;
        else
        {
            context.Log(ConsoleFormat.Err(Plugin.Texts.Get(Text.InvalidArgument)));
            return;
        }

        if (!plugin.TrySetEnabled(enabled))
        {
            context.Log(ConsoleFormat.Err(Plugin.Texts.Get(Text.ConfigSaveFailed)));
            return;
        }

        context.Log(ConsoleFormat.Ok(Plugin.Texts.Get(enabled ? Text.Enabled : Text.Disabled)));
    }
}
