// SPDX-License-Identifier: AGPL-3.0-only
using System.CommandLine.IO;
using System.CommandLine;

using BepInEx.Configuration;
using BepInEx.Logging;

using MetaMystia.Extensions.AddonKit;

using Xunit;

namespace MetaMystia.Extensions.AddonKit.Tests;

public sealed class ToggleCommandTests
{
    [Fact]
    public void ToggleAndExplicitStateReportAndNotifyOnlyAfterSuccessfulSave()
    {
        bool enabled = false;
        bool saveSucceeds = true;
        var results = new List<ToggleResult>();
        var changes = new List<bool>();
        var root = new RootCommand();
        void Register() => ToggleCommand.Register(root, "toggle", "description", "argument", "on", "off",
            () => enabled, value => { if (!saveSucceeds) return false; enabled = value; return true; },
            (_, result) => results.Add(result), changes.Add);
        Register();
        Register();

        root.Invoke("toggle", new TestConsole());
        root.Invoke("toggle OFF", new TestConsole());
        root.Invoke("toggle invalid", new TestConsole());
        saveSucceeds = false;
        root.Invoke("toggle on", new TestConsole());

        Assert.Single(root.Children, command => command.Name == "toggle");
        Assert.Equal(new[] { ToggleResult.Enabled, ToggleResult.Disabled, ToggleResult.InvalidArgument, ToggleResult.SaveFailed }, results);
        Assert.Equal(new[] { true, false }, changes);
        Assert.False(enabled);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ConfigSaveFailureRestoresPreviousValue(bool unauthorized)
    {
        var config = new ConfigFile { SaveAction = () => throw (unauthorized ? (Exception)new UnauthorizedAccessException("denied") : new IOException("failed")) };
        var entry = new ConfigEntry<bool> { Value = false };
        var log = new ManualLogSource();

        Assert.False(ConfigPersistence.TrySet(config, entry, true, log, "Test"));
        Assert.False(entry.Value);
        Assert.Contains("Failed to save Test configuration", log.Error);
    }

    [Fact]
    public void ConfigSaveSuccessKeepsNewValue()
    {
        var config = new ConfigFile();
        var entry = new ConfigEntry<bool> { Value = false };
        var log = new ManualLogSource();

        Assert.True(ConfigPersistence.TrySet(config, entry, true, log, "Test"));
        Assert.True(entry.Value);
        Assert.Null(log.Error);
    }
}
