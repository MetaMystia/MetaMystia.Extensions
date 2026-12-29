// SPDX-License-Identifier: AGPL-3.0-only
using System.Reflection;
using System.Runtime.Loader;

using MetaMystia.Extensions.AddonKit;

using Xunit;

namespace MetaMystia.Extensions.AddonKit.Tests;

public sealed class AddonSharedStateTests
{
    [Fact]
    public void ModuleCopiesShareOneState()
    {
        var context = new AssemblyLoadContext("AddonKit state test", isCollectible: true);
        Assembly copy = context.LoadFromAssemblyPath(typeof(AddonSharedStateTests).Assembly.Location);
        Type type = copy.GetType(typeof(AddonSharedState).FullName!)!;
        var property = type.GetProperty("Data", BindingFlags.Static | BindingFlags.NonPublic)!;
        Assert.Same(AddonSharedState.Data, property.GetValue(null));
        context.Unload();
    }
}
