// SPDX-License-Identifier: AGPL-3.0-only
using MetaMystia.UI;

using Xunit;

namespace MetaMystia.Extensions.Give.Tests;

public sealed class GivePagerTests
{
    [Fact]
    public void ListProvidesPagesToTheConsole()
    {
        var first = new List<string>();
        GivePager.Open("food", first.Add);
        Assert.Contains("Food0", Assert.Single(first));
        Assert.Equal(2, InGameConsole.Pages);
        InGameConsole.Messages.Clear();
        InGameConsole.ShowPage!(1);
        Assert.Contains("Food8", Assert.Single(InGameConsole.Messages));
        InGameConsole.Messages.Clear();
        InGameConsole.ShowBoundary!();
        Assert.Single(InGameConsole.Messages);
    }
}
