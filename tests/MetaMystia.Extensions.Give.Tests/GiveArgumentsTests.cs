// SPDX-License-Identifier: AGPL-3.0-only
using Xunit;

namespace MetaMystia.Extensions.Give.Tests;

public sealed class GiveArgumentsTests
{
    [Theory]
    [InlineData("add", new[] { "猪肉" }, null, "猪肉", 1)]
    [InlineData("add", new[] { "ingredient", "1001", "10" }, "ingredient", "1001", 10)]
    [InlineData("set", new[] { "beverage", "Green Tea", "0" }, "beverage", "Green Tea", 0)]
    [InlineData("set", new[] { "猪肉", "99999" }, null, "猪肉", 99999)]
    public void ParsesSupportedForms(string action, string[] args, string? category, string name, int count)
    {
        var parsed = GiveArguments.Parse(action, args, 99999);
        Assert.Equal(GiveArgumentError.None, parsed.Error);
        Assert.Equal(category, parsed.Category);
        Assert.Equal(name, parsed.Name);
        Assert.Equal(count, parsed.Count);
    }

    [Theory]
    [InlineData("add", "100000")]
    [InlineData("set", "2147483648")]
    [InlineData("set", "999999999999999999999999999999999999999999999999999999999999")]
    public void CapsLargeCountsAtTheInventoryLimit(string action, string count)
    {
        var parsed = GiveArguments.Parse(action, ["猪肉", count], 99999);
        Assert.Equal(GiveArgumentError.None, parsed.Error);
        Assert.Equal(99999, parsed.Count);
        Assert.Equal(99999, GiveArguments.Target(action, 10, parsed.Count, 99999));
    }

    [Theory]
    [InlineData(99990, 100, 99999)]
    [InlineData(99999, 1, 99999)]
    [InlineData(20, 10, 30)]
    public void CapsTheResultAfterAddingExistingStock(int before, int count, int expected)
        => Assert.Equal(expected, GiveArguments.Target("add", before, count, 99999));

    [Theory]
    [InlineData("add", new[] { "123" }, 1)]
    [InlineData("set", new[] { "猪肉" }, 1)]
    [InlineData("add", new[] { "猪肉", "0" }, 2)]
    [InlineData("set", new[] { "猪肉", "-1" }, 2)]
    [InlineData("set", new[] { "猪肉", "abc" }, 2)]
    public void RejectsInvalidArguments(string action, string[] args, int error)
        => Assert.Equal((GiveArgumentError)error, GiveArguments.Parse(action, args, 99999).Error);
}
