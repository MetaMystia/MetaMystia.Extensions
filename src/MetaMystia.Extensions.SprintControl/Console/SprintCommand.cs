// SPDX-License-Identifier: AGPL-3.0-only
using System.CommandLine.Completions;
using System.CommandLine.Invocation;
using System.CommandLine;

using MetaMystia.ConsoleSystem;

namespace MetaMystia.Extensions.SprintControl;

internal static class SprintCommand
{
    internal static void Register(RootCommand root, Plugin plugin)
    {
        if (root.Children.OfType<Command>().Any(
                command => command.Name.Equals("sprint", StringComparison.OrdinalIgnoreCase)))
            return;

        var multiplierArgument = new Argument<string>("multiplier", () => "")
        {
            Arity = ArgumentArity.ZeroOrOne,
            Description = Plugin.Texts.Get(
                Text.ArgumentHint,
                SprintMath.FormatMultiplier(SprintMath.MinMultiplier),
                SprintMath.FormatMultiplier(SprintMath.MaxMultiplier))
        }.AddCompletions((CompletionContext _) =>
            new[] { "reset", "1", "1.5", "2", "2.5", "3" }.Select(value =>
                new CompletionItem(value, detail: value == "reset"
                    ? Plugin.Texts.Get(Text.CompletionReset, SprintMath.FormatMultiplier(SprintMath.DefaultMultiplier))
                    : Plugin.Texts.Get(Text.CompletionMultiplier, value))));
        var sprintCommand = new Command("sprint", Plugin.Texts.Get(Text.CommandDescription))
        {
            multiplierArgument
        };
        sprintCommand.SetHandler(context => Handle(context, multiplierArgument, plugin));

        root.AddCommand(sprintCommand);
    }

    private static void Handle(
        InvocationContext context,
        Argument<string> multiplierArgument,
        Plugin plugin)
    {
        string raw = (context.ParseResult.GetValueForArgument(multiplierArgument) ?? "").Trim();
        if (raw.Length == 0)
        {
            PrintUsage(context, plugin);
            return;
        }

        if (raw.Equals("reset", StringComparison.OrdinalIgnoreCase))
        {
            if (!plugin.TryResetSprintMultiplier())
            {
                context.Log(ConsoleFormat.Err(
                    Plugin.Texts.Get(Text.ConfigSaveFailed)));
                return;
            }

            context.Log(ConsoleFormat.Ok(
                Plugin.Texts.Get(
                    Text.ResetSuccess,
                    SprintMath.FormatMultiplier(plugin.SprintMultiplier))));
            return;
        }

        if (!SprintMath.TryParseMultiplier(raw, out float multiplier))
        {
            context.Log(ConsoleFormat.Err(
                Plugin.Texts.Get(
                    Text.InvalidMultiplier,
                    raw,
                    SprintMath.FormatMultiplier(SprintMath.MinMultiplier),
                    SprintMath.FormatMultiplier(SprintMath.MaxMultiplier))));
            return;
        }

        if (!plugin.TrySetSprintMultiplier(multiplier))
        {
            context.Log(ConsoleFormat.Err(
                Plugin.Texts.Get(Text.ConfigSaveFailed)));
            return;
        }

        context.Log(ConsoleFormat.Ok(
            Plugin.Texts.Get(
                Text.SetSuccess,
                SprintMath.FormatMultiplier(plugin.SprintMultiplier))));
    }

    private static void PrintUsage(InvocationContext context, Plugin plugin)
    {
        context.Log(ConsoleFormat.Header(Plugin.Texts.Get(Text.UsageHeader)));
        context.Log(ConsoleFormat.SubCmd(
            "/sprint",
            Plugin.Texts.Get(Text.UsageArguments),
            Plugin.Texts.Get(
                Text.UsageLine,
                SprintMath.FormatMultiplier(plugin.SprintMultiplier),
                SprintMath.FormatMultiplier(SprintMath.MinMultiplier),
                SprintMath.FormatMultiplier(SprintMath.MaxMultiplier))));
        context.Log(ConsoleFormat.Line);
    }
}
