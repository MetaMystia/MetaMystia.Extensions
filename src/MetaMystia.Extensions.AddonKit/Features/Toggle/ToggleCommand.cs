// SPDX-License-Identifier: AGPL-3.0-only
using System.CommandLine.Completions;
using System.CommandLine.Invocation;
using System.CommandLine;

namespace MetaMystia.Extensions.AddonKit;

internal enum ToggleResult
{
    Enabled,
    Disabled,
    InvalidArgument,
    SaveFailed
}

internal static class ToggleCommand
{
    internal static void Register(
        RootCommand root, string name, string description, string argumentDescription,
        string onDescription, string offDescription, Func<bool> getEnabled,
        Func<bool, bool> setEnabled, Action<InvocationContext, ToggleResult> respond,
        Action<bool>? onChanged = null)
    {
        if (root.Children.OfType<Command>().Any(command =>
                command.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            return;

        var argument = new Argument<string>("state", () => "")
        {
            Arity = ArgumentArity.ZeroOrOne,
            Description = argumentDescription
        }.AddCompletions((CompletionContext _) =>
        [
            new CompletionItem("on", detail: onDescription),
            new CompletionItem("off", detail: offDescription)
        ]);
        var command = new Command(name, description) { argument };
        command.SetHandler(context =>
        {
            string value = (context.ParseResult.GetValueForArgument(argument) ?? "").Trim();
            bool enabled;
            if (value.Length == 0)
                enabled = !getEnabled();
            else if (value.Equals("on", StringComparison.OrdinalIgnoreCase))
                enabled = true;
            else if (value.Equals("off", StringComparison.OrdinalIgnoreCase))
                enabled = false;
            else
            {
                respond(context, ToggleResult.InvalidArgument);
                return;
            }

            if (!setEnabled(enabled))
            {
                respond(context, ToggleResult.SaveFailed);
                return;
            }

            respond(context, enabled ? ToggleResult.Enabled : ToggleResult.Disabled);
            onChanged?.Invoke(enabled);
        });
        root.AddCommand(command);
    }
}
