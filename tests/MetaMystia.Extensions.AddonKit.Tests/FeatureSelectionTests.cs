// SPDX-License-Identifier: AGPL-3.0-only
using System.Diagnostics;
using System.Text.Json;

using Xunit;

namespace MetaMystia.Extensions.AddonKit.Tests;

public sealed class FeatureSelectionTests
{
    [Theory]
    [InlineData("", "")]
    [InlineData("_AddonKitCore", "Dependency,GameLanguage,Localization,Shared,Status,Telemetry")]
    [InlineData("AddonKitCommands", "Commands,Console,Shared")]
    [InlineData("AddonKitProjectLink", "Commands,Console,GameLanguage,Localization,ProjectLink,Shared")]
    [InlineData("AddonKitConsole", "Console")]
    public void OnlySelectedFeaturesAndDependenciesAreCompiled(string flag, string expected)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Directory.Build.targets")))
            directory = directory.Parent;
        Assert.NotNull(directory);
        var start = new ProcessStartInfo("dotnet") { RedirectStandardOutput = true, RedirectStandardError = true };
        start.ArgumentList.Add("msbuild");
        start.ArgumentList.Add(Path.Combine(directory.FullName, "src", "MetaMystia.Extensions.AddonKit", "MetaMystia.Extensions.AddonKit.csproj"));
        start.ArgumentList.Add("-nologo");
        start.ArgumentList.Add("-getItem:Compile");
        if (flag.Length > 0) start.ArgumentList.Add($"-p:{flag}=true");
        using var process = Process.Start(start)!;
        string output = process.StandardOutput.ReadToEnd();
        string errors = process.StandardError.ReadToEnd();
        process.WaitForExit();
        Assert.True(process.ExitCode == 0, errors);
        using JsonDocument json = JsonDocument.Parse(output);
        var actual = json.RootElement.GetProperty("Items").GetProperty("Compile").EnumerateArray()
            .Select(item => Path.GetFileName(Path.GetDirectoryName(item.GetProperty("FullPath").GetString())))
            .Distinct().Order(StringComparer.Ordinal).ToArray();
        var wanted = expected.Length == 0 ? [] : expected.Split(',').Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(wanted, actual);
    }
}
