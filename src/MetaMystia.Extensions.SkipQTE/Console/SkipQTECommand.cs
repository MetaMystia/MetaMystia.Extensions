// SPDX-License-Identifier: AGPL-3.0-only
using System.CommandLine;

using MetaMystia.ConsoleSystem;
using MetaMystia.Extensions.AddonKit;

namespace MetaMystia.Extensions.SkipQTE;

internal static class SkipQTECommand
{
    internal static void Register(RootCommand root, Plugin plugin)
    {
        ToggleCommand.Register(root, "skipqte",
            Plugin.Texts.Get(Text.CommandDescription), Plugin.Texts.Get(Text.CommandArgument),
            Plugin.Texts.Get(Text.CompletionOn), Plugin.Texts.Get(Text.CompletionOff),
            () => plugin.Enabled, plugin.TrySetEnabled,
            (context, result) =>
            {
                Text text = result switch
                {
                    ToggleResult.Enabled => Text.Enabled,
                    ToggleResult.Disabled => Text.Disabled,
                    ToggleResult.InvalidArgument => Text.InvalidArgument,
                    _ => Text.ConfigSaveFailed
                };
                string message = Plugin.Texts.Get(text);
                context.Log(result is ToggleResult.Enabled or ToggleResult.Disabled
                    ? ConsoleFormat.Ok(message) : ConsoleFormat.Err(message));
            },
            enabled =>
            {
                if (enabled)
                    QTEState.IsOnline();
            });
    }
}
