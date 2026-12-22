// SPDX-License-Identifier: AGPL-3.0-only
using HarmonyLib;

using MetaMystia.ConsoleSystem;
using MetaMystia.Extensions.AddonKit;
using MetaMystia.Extensions.SprintControl;

using Xunit;

namespace MetaMystia.Extensions.AddonKit.Tests;

public sealed class OptionalArgumentCompletionTests
{
    private static void RegisterCommands()
    {
        var state = AddonSharedState.Data;
        lock (state)
        {
            state.Remove("Commands.TerminalArguments");
            state.Remove("Commands.OptionalArgumentsPatched");
        }
        var harmony = new Harmony();
        OptionalArgumentCompletion.Register(harmony, "skipqte",
            value => value.Equals("on", StringComparison.OrdinalIgnoreCase) || value.Equals("off", StringComparison.OrdinalIgnoreCase),
            value => value.Equals("on", StringComparison.OrdinalIgnoreCase) ? "Enabled" : "Disabled");
        OptionalArgumentCompletion.Register(harmony, "sprint",
            value => value.Equals("reset", StringComparison.OrdinalIgnoreCase) || SprintMath.TryParseMultiplier(value, out _),
            value => value.Equals("reset", StringComparison.OrdinalIgnoreCase) ? "Reset" : $"Set {value}");
        Assert.Equal(3, harmony.PatchCount);
        CommandRegistry.Provider = text => text switch
        {
            "/skipqte " => new CompletionResult(text.Length, [new("on", null), new("off", null)], "state"),
            "/sprint " => new CompletionResult(text.Length, [new("reset", null), new("2", null), new("2.5", null)], "multiplier"),
            _ => new CompletionResult(text.Length, [], "usage")
        };
    }

    [Theory]
    [InlineData("/skipqte", " on", "Enabled")]
    [InlineData("/sprint", " reset", "Reset")]
    public void ExactCommandShowsArgumentSuggestionsWithoutAnExtraSpace(string command, string expected, string detail)
    {
        RegisterCommands();
        var result = CommandRegistry.Complete(command);
        Assert.NotNull(result);
        Assert.Equal(command.Length, result.Start);
        Assert.Contains(result.Items, item => item.Label == expected && item.Detail == detail);
    }

    [Fact]
    public void StateCandidatesHaveLocalizedDescriptionsAfterTheSpace()
    {
        RegisterCommands();
        var result = CommandRegistry.Complete("/skipqte ");
        Assert.NotNull(result);
        Assert.Equal(new[] { "Enabled", "Disabled" }, result.Items.Select(item => item.Detail));
    }

    [Theory]
    [InlineData("/skipqte", " on", "/skipqte on")]
    [InlineData("/sprint", " 2", "/sprint 2")]
    public void CompletingFromTheCommandNameClosesThePanel(string command, string label, string expected)
    {
        RegisterCommands();
        var result = CommandRegistry.Complete(command);
        Assert.NotNull(result);
        var candidate = Assert.Single(result.Items, item => item.Label == label);
        string completed = command[..result.Start] + candidate.Label + (candidate.AppendSpace ? " " : "");
        var engine = new CompletionEngine();
        OptionalArgumentCompletion.Accept_Postfix(engine, ref completed);
        Assert.Equal(expected, completed);
        Assert.Null(CommandRegistry.Complete(completed));
    }

    [Theory]
    [InlineData("/skipqte on")]
    [InlineData("/skipqte OFF ")]
    [InlineData("/sprint 2")]
    [InlineData("/sprint 2.5 ")]
    [InlineData("/sprint reset")]
    public void CompletedCommandHasNoCompletionPanel(string command)
    {
        RegisterCommands();
        Assert.Null(CommandRegistry.Complete(command));
    }

    [Theory]
    [InlineData("/skipqte on ", "/skipqte on")]
    [InlineData("/sprint 2 ", "/sprint 2")]
    [InlineData("/sprint reset ", "/sprint reset")]
    public void AcceptingATerminalCandidateRemovesTheSpaceAndRefreshes(string input, string expected)
    {
        RegisterCommands();
        var engine = new CompletionEngine();
        OptionalArgumentCompletion.Accept_Postfix(engine, ref input);
        Assert.Equal(expected, input);
        Assert.Equal(expected, engine.Refreshed);
    }

    [Theory]
    [InlineData("/skipqte")]
    [InlineData("/skipqte ")]
    [InlineData("/sprint")]
    [InlineData("/sprint ")]
    public void EnterRunsTheDefaultUnlessTheUserSelectedACandidate(string input)
    {
        RegisterCommands();
        var engine = new CompletionEngine();
        OptionalArgumentCompletion.OnSubmit_Prefix(input, engine);
        Assert.True(engine.Dismissed);
        engine = new CompletionEngine { IsEngaged = true };
        OptionalArgumentCompletion.OnSubmit_Prefix(input, engine);
        Assert.False(engine.Dismissed);
    }

    [Fact]
    public void PartialAndUnrelatedCommandsAreNotTreatedAsComplete()
    {
        RegisterCommands();
        Assert.NotNull(CommandRegistry.Complete("/sprint 0."));
        Assert.NotNull(CommandRegistry.Complete("/other 2"));
    }
}
