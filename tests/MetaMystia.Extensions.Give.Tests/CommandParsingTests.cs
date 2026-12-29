// SPDX-License-Identifier: AGPL-3.0-only
using System.CommandLine.Parsing;
using System.CommandLine;

using Xunit;

namespace MetaMystia.Extensions.Give.Tests;

public sealed class CommandParsingTests
{
    [Theory]
    [InlineData("give add food -1 10", new[] { "food", "-1", "10" })]
    [InlineData("give add \"Green Tea\" 10", new[] { "Green Tea", "10" })]
    [InlineData("give set beverage \"Green Tea\" 0", new[] { "beverage", "Green Tea", "0" })]
    public void CommandLinePreservesQuotedNames(string input, string[] expected)
    {
        var arguments = new Argument<string[]>("arguments") { Arity = ArgumentArity.OneOrMore };
        var root = new RootCommand { new Command("give") { new Command(input.Contains(" set ") ? "set" : "add") { arguments } } };
        var result = root.Parse(input);
        Assert.Empty(result.Errors);
        Assert.Equal(expected, result.GetValueForArgument(arguments));
    }
}
