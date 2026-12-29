// SPDX-License-Identifier: AGPL-3.0-only
using MetaMystia.ConsoleSystem;

using Xunit;

namespace MetaMystia.Extensions.Give.Tests;

public sealed class GiveCompletionTests
{
    [Fact]
    public void ListCategoriesIncludeDescriptionsAndDoNotAppendSpace()
    {
        var result = Complete("/give list ");
        Assert.NotNull(result);
        Assert.Equal(new[] { "ingredient", "beverage", "food" }, result.Items.Select(item => item.Label));
        Assert.All(result.Items, item => { Assert.False(string.IsNullOrEmpty(item.Detail)); Assert.False(item.AppendSpace); });
    }

    [Theory]
    [InlineData("/give list food")]
    [InlineData("/give list food ")]
    [InlineData("/give add ingredient Pork")]
    [InlineData("/give add ingredient Pork 10")]
    [InlineData("/give set ingredient Pork 10")]
    [InlineData("/give set ingredient Pork 10 ")]
    public void CompletedCommandsDoNotLeaveThePanelOpen(string text) => Assert.Null(Complete(text));

    [Theory]
    [InlineData("add", false)]
    [InlineData("set", true)]
    public void ItemCandidatesShowOneRowWithTheIdAsDetail(string action, bool appendSpace)
    {
        var result = Complete($"/give {action} ingredient ");
        Assert.NotNull(result);
        Assert.Equal(3, result.Items.Count);
        Assert.Contains("ingredient", result.Usage);
        Assert.DoesNotContain("<arguments>", result.Usage);
        var pork = Assert.Single(result.Items, item => item.Label == "Pork");
        Assert.Equal("ingredient 101", pork.Detail);
        Assert.Equal(appendSpace, pork.AppendSpace);
    }

    [Fact]
    public void NumericSearchCompletesIdsWithoutDuplicateNames()
    {
        var result = Complete("/give add ingredient 10");
        Assert.NotNull(result);
        Assert.Equal(new[] { "Pork", "Egg" }, result.Items.Select(item => item.Label));
        Assert.Equal(new[] { "101", "102" }, result.Items.Select(item => item.InsertText));
        Assert.All(result.Items, item => Assert.False(item.AppendSpace));
    }

    [Fact]
    public void DuplicateNamesRemainDistinctAndInsertTheirOwnIds()
    {
        var result = Complete("/give add Por");
        Assert.NotNull(result);
        Assert.Equal(3, result.Items.Count);
        Assert.All(result.Items, item => Assert.Equal("Pork", item.Label));
        Assert.Equal(new[] { "ingredient 101", "food 900", "food 901" }, result.Items.Select(item => item.Detail));
        Assert.Equal(new[] { "ingredient 101", "food 900", "food 901" }, result.Items.Select(item => item.InsertText));
    }

    [Theory]
    [InlineData("add")]
    [InlineData("set")]
    public void ExactDuplicateNamesRemainSelectable(string action)
    {
        var result = Complete($"/give {action} Pork");
        Assert.NotNull(result);
        Assert.Equal(new[] { "ingredient 101", "food 900", "food 901" },
            result.Items.Select(item => item.InsertText));
    }

    [Theory]
    [InlineData("/give add ingredient 0", " 1")]
    [InlineData("/give add ingredient 0 ", "1")]
    public void OptionalQuantityIsSuggestedWithoutBlockingDefaultSubmit(string text, string firstCandidate)
    {
        var result = Complete(text);
        Assert.NotNull(result);
        Assert.Equal(firstCandidate, result.Items[0].Label);
        Assert.NotNull(result.Usage);
        Assert.True(result.SubmitWhenUnengaged);
    }

    [Fact]
    public void SetSuggestsQuantityImmediatelyAfterId()
    {
        var result = Complete("/give set ingredient 0");
        Assert.NotNull(result);
        Assert.Equal(new[] { " 0", " 1", " 10", " 100" }, result.Items.Select(item => item.Label));
        Assert.False(result.SubmitWhenUnengaged);
    }

    [Fact]
    public void SetOffersQuantitiesWithoutAppendingASpace()
    {
        var result = Complete("/give set ingredient Pork ");
        Assert.NotNull(result);
        Assert.Equal(new[] { "0", "1", "10", "100" }, result.Items.Select(item => item.Label));
        Assert.All(result.Items, item => Assert.False(item.AppendSpace));
    }

    private static CompletionResult? Complete(string text)
    {
        CompletionResult? result = new(0, [], "usage");
        GiveCompletion.Complete_Postfix(text, ref result);
        return result;
    }
}
