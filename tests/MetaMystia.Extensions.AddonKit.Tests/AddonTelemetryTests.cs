// SPDX-License-Identifier: AGPL-3.0-only
using MetaMystia.Extensions.AddonKit;

using Xunit;

namespace MetaMystia
{
    public static class IzakayaReporter
    {
        public static (string Category, string Version) LastEvent { get; private set; }

        public static Task ReportExtensionRunEventAsync(string category, string version)
        {
            LastEvent = (category, version);
            return Task.CompletedTask;
        }
    }
}

namespace MetaMystia.Extensions.AddonKit.Tests
{
    public sealed class AddonTelemetryTests
    {
        [Fact]
        public void ReportRun_UsesModuleCategoryAndVersion()
        {
            AddonTelemetry.ReportRun("SkipQTE", "1.0.0");
            Assert.Equal(("Extensions.SkipQTE", "1.0.0"), IzakayaReporter.LastEvent);
        }
    }
}
