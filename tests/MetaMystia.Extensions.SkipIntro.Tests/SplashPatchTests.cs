// SPDX-License-Identifier: AGPL-3.0-only
using Il2CppInterop.Runtime.InteropTypes.Arrays;

using MetaMystia.Extensions.SkipIntro;

using TMPro;

using Xunit;

namespace MetaMystia.Extensions.SkipIntro.Tests;

public sealed class SplashPatchTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OnlyEnabledModuleSkipsScreensAndHidesHint(bool enabled)
    {
        Plugin.Instance.Enabled = enabled;
        var hint = new TMP_Text();
        var scene = new SplashScene.SceneManager
        {
            splashVisuals = new Il2CppReferenceArray<SplashScene.SceneManager.SplashVisualPair>(5),
            syncWithSteamVisual = new() { transform = new() { parent = new() { Child = new() { Text = hint } } } }
        };

        SplashPatch.Start_Prefix(scene);

        Assert.Equal(enabled ? 0 : 5, scene.splashVisuals.Length);
        Assert.Equal(!enabled, hint.enabled);
    }

    [Fact]
    public void MissingHintDoesNotPreventSkipping()
    {
        Plugin.Instance.Enabled = true;
        var scene = new SplashScene.SceneManager
        {
            splashVisuals = new Il2CppReferenceArray<SplashScene.SceneManager.SplashVisualPair>(5),
            syncWithSteamVisual = new() { transform = new() { parent = new() } }
        };

        SplashPatch.Start_Prefix(scene);

        Assert.Equal(0, scene.splashVisuals.Length);
    }
}
