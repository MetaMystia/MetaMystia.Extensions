// SPDX-License-Identifier: AGPL-3.0-only
using System.Reflection;
using System.Threading;

using BepInEx.Logging;

using HarmonyLib;

namespace MetaMystia.Extensions.AddonKit;

public static class AddonTelemetry
{
    private const string PatchKey = "Telemetry.MainScenePatched";
    private const string PendingKey = "Telemetry.Pending";
    private const string DispatchKey = "Telemetry.Dispatch";
    private static readonly AsyncLocal<string?> Category = new();

    public static void ReportRun(Harmony harmony, string module, string version, ManualLogSource log)
    {
        var state = AddonSharedState.Data;
        Action<string, string, ManualLogSource>? dispatch;
        lock (state)
        {
            if (!state.ContainsKey(PatchKey))
            {
                FieldInfo service = AccessTools.Field(typeof(IzakayaReporter), "izakayaService")
                    ?? throw new MissingFieldException(typeof(IzakayaReporter).FullName, "izakayaService");
                MethodInfo buildUrl = AccessTools.Method(service.FieldType, "BuildTrackingUrl", [typeof(Dictionary<string, string>)])
                    ?? throw new MissingMethodException(service.FieldType.FullName, "BuildTrackingUrl");
                harmony.Patch(buildUrl,
                    prefix: new HarmonyMethod(AccessTools.Method(typeof(AddonTelemetry), nameof(BuildTrackingUrl_Prefix))));
                harmony.Patch(AccessTools.Method(typeof(IzakayaReporter), nameof(IzakayaReporter.OnEnterMainScene)),
                    postfix: new HarmonyMethod(AccessTools.Method(typeof(AddonTelemetry), nameof(OnEnterMainScene_Postfix))));
                state[PatchKey] = true;
            }
            dispatch = state.GetValueOrDefault(DispatchKey) as Action<string, string, ManualLogSource>;
            if (dispatch == null)
            {
                if (!state.TryGetValue(PendingKey, out var value))
                    state[PendingKey] = value = new Dictionary<string, (string Version, ManualLogSource Log)>(StringComparer.Ordinal);
                ((Dictionary<string, (string Version, ManualLogSource Log)>)value)[module] = (version, log);
            }
        }
        dispatch?.Invoke(module, version, log);
    }

    internal static void OnEnterMainScene_Postfix(bool ___isRunEventEnabled, object ___izakayaService)
    {
        var state = AddonSharedState.Data;
        KeyValuePair<string, (string Version, ManualLogSource Log)>[] pending;
        Action<string, string, ManualLogSource> dispatch;
        lock (state)
        {
            if (state.ContainsKey(DispatchKey))
                return;
            if (!___isRunEventEnabled || PluginManager.DEBUG)
                dispatch = (_, _, _) => { };
            else
            {
                Type type = ___izakayaService.GetType();
                MethodInfo report = AccessTools.Method(type, "ReportEventAsync", [typeof(string), typeof(string), typeof(CancellationToken)])
                    ?? throw new MissingMethodException(type.FullName, "ReportEventAsync");
                var send = report.CreateDelegate<Func<string, string, CancellationToken, Task>>(___izakayaService);
                dispatch = (module, version, log) => _ = SendAsync(send, module, version, log);
            }
            state[DispatchKey] = dispatch;
            pending = state.TryGetValue(PendingKey, out var value)
                ? ((Dictionary<string, (string Version, ManualLogSource Log)>)value).ToArray() : [];
            state.Remove(PendingKey);
        }
        foreach (var item in pending)
            dispatch(item.Key, item.Value.Version, item.Value.Log);
    }

    internal static void BuildTrackingUrl_Prefix(Dictionary<string, string> parameters)
    {
        if (Category.Value is { } category && parameters.TryGetValue("e_c", out string? current)
            && current == "Client" && parameters.TryGetValue("e_a", out string? action) && action == "Run")
            parameters["e_c"] = category;
    }

    private static async Task SendAsync(Func<string, string, CancellationToken, Task> send,
        string module, string version, ManualLogSource log)
    {
        string category = $"Extensions.{module}";
        string details = $"category={category} action=Run name={version}";
        try
        {
            Task request;
            string? previous = Category.Value;
            Category.Value = category;
            try { request = send("Run", version, CancellationToken.None); }
            finally { Category.Value = previous; }
            await request.ConfigureAwait(false);
            log.LogInfo($"Event {details} result=success");
        }
        catch (Exception error)
        {
            log.LogWarning($"Event {details} result=failed error={error.Message}");
        }
    }
}
