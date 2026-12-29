// SPDX-License-Identifier: AGPL-3.0-only
using BepInEx.Logging;

using HarmonyLib;

using MetaMystia.Extensions.AddonKit;

using Xunit;

namespace BepInEx.Logging
{
    public sealed class ManualLogSource
    {
        public string? Error { get; private set; }
        public void LogError(object message) => Error = message.ToString();
        internal readonly List<string> Info = [];
        internal readonly List<string> Warnings = [];
        public void LogInfo(object message) => Info.Add(message.ToString()!);
        public void LogWarning(object message) => Warnings.Add(message.ToString()!);
    }
}

namespace MetaMystia
{
    internal static class IzakayaReporter
    {
        private static readonly Extensions.AddonKit.Tests.TelemetryService izakayaService = new();
        public static void OnEnterMainScene() => _ = izakayaService;
    }
    internal static class PluginManager { public static bool DEBUG { get; set; } }
}

namespace MetaMystia.Extensions.AddonKit.Tests
{
    internal sealed class TelemetryService
    {
        internal readonly List<Dictionary<string, string>> Requests = [];
        internal bool Fail;

        public Task ReportEventAsync(string action, string name, CancellationToken cancellationToken)
        {
            var parameters = new Dictionary<string, string> { ["e_c"] = "Client", ["e_a"] = action, ["e_n"] = name };
            AddonTelemetry.BuildTrackingUrl_Prefix(parameters);
            BuildTrackingUrl(parameters);
            return Fail ? Task.FromException(new HttpRequestException("offline")) : Task.CompletedTask;
        }

        private Uri BuildTrackingUrl(Dictionary<string, string> parameters)
        {
            Requests.Add(new Dictionary<string, string>(parameters));
            return new Uri("https://example.invalid/");
        }
    }

    public sealed class AddonTelemetryTests
    {
        private static void ResetState()
        {
            var state = AddonSharedState.Data;
            lock (state)
                foreach (string key in new[] { "Telemetry.MainScenePatched", "Telemetry.Pending", "Telemetry.Dispatch" })
                    state.Remove(key);
            PluginManager.DEBUG = false;
        }

        [Fact]
        public void ModulesShareTheClientAndReportSeparateRunCategories()
        {
            ResetState();
            var harmony = new Harmony();
            var first = new ManualLogSource();
            var second = new ManualLogSource();
            AddonTelemetry.ReportRun(harmony, "SkipQTE", "1.1.0", first);
            AddonTelemetry.ReportRun(harmony, "Give", "1.0.0", second);
            Assert.Equal(2, harmony.PatchCount);
            var service = new TelemetryService();
            AddonTelemetry.OnEnterMainScene_Postfix(true, service);
            Assert.Equal(2, harmony.PatchCount);
            Assert.Equal(2, service.Requests.Count);
            Assert.Equal("Extensions.SkipQTE", service.Requests[0]["e_c"]);
            Assert.Equal("Run", service.Requests[0]["e_a"]);
            Assert.Equal("1.1.0", service.Requests[0]["e_n"]);
            Assert.Equal("Extensions.Give", service.Requests[1]["e_c"]);
            Assert.Contains("result=success", Assert.Single(first.Info));
            Assert.Contains("result=success", Assert.Single(second.Info));
            var normal = new Dictionary<string, string> { ["e_c"] = "Client", ["e_a"] = "Run" };
            AddonTelemetry.BuildTrackingUrl_Prefix(normal);
            Assert.Equal("Client", normal["e_c"]);
            AddonTelemetry.OnEnterMainScene_Postfix(true, service);
            Assert.Equal(2, service.Requests.Count);
        }

        [Theory]
        [InlineData(false, false)]
        [InlineData(true, true)]
        public void DisabledOrDebugModeDoesNotReport(bool enabled, bool debug)
        {
            ResetState();
            PluginManager.DEBUG = debug;
            var harmony = new Harmony();
            AddonTelemetry.ReportRun(harmony, "Give", "1.0.0", new ManualLogSource());
            var service = new TelemetryService();
            AddonTelemetry.OnEnterMainScene_Postfix(enabled, service);
            Assert.Empty(service.Requests);
            Assert.Equal(2, harmony.PatchCount);
            PluginManager.DEBUG = false;
        }

        [Fact]
        public void FailedRequestsAreLogged()
        {
            ResetState();
            var harmony = new Harmony();
            var log = new ManualLogSource();
            AddonTelemetry.ReportRun(harmony, "Give", "1.0.0", log);
            AddonTelemetry.OnEnterMainScene_Postfix(true, new TelemetryService { Fail = true });
            Assert.Contains("result=failed", Assert.Single(log.Warnings));
            Assert.Empty(log.Info);
        }
    }
}
