// SPDX-License-Identifier: AGPL-3.0-only
using System.Reflection;

namespace MetaMystia.Extensions.AddonKit;

public static class AddonTelemetry
{
    private static readonly Func<string, string, Task>? ReportRunEvent =
        typeof(IzakayaReporter)
            .GetMethod("ReportExtensionRunEventAsync", BindingFlags.Public | BindingFlags.Static,
                null, [typeof(string), typeof(string)], null)?
            .CreateDelegate<Func<string, string, Task>>();

    public static void ReportRun(string module, string version)
    {
        if (ReportRunEvent != null)
            _ = ReportRunEvent($"Extensions.{module}", version);
    }
}
