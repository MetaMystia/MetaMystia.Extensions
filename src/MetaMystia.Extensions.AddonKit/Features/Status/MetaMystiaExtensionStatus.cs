// SPDX-License-Identifier: AGPL-3.0-only
using System.Reflection;

using HarmonyLib;

using MetaMystiaPluginManager = MetaMystia.PluginManager;

namespace MetaMystia.Extensions.AddonKit;

public static class MetaMystiaExtensionStatus
{
    private const string NamesKey = "Status.Names";
    private const string PatchKey = "Status.Patched";

    public static void Register(Harmony harmony, string extensionName)
    {
        ArgumentNullException.ThrowIfNull(harmony);
        if (string.IsNullOrWhiteSpace(extensionName))
            throw new ArgumentException("Extension name is required.", nameof(extensionName));
        var state = AddonSharedState.Data;
        lock (state)
        {
            if (!state.ContainsKey(PatchKey))
            {
                MethodInfo getter = AccessTools.PropertyGetter(typeof(MetaMystiaPluginManager), nameof(MetaMystiaPluginManager.Label))
                    ?? throw new MissingMethodException(typeof(MetaMystiaPluginManager).FullName, $"get_{nameof(MetaMystiaPluginManager.Label)}");
                MethodInfo postfix = AccessTools.Method(typeof(MetaMystiaExtensionStatus), nameof(Label_Postfix))
                    ?? throw new MissingMethodException(typeof(MetaMystiaExtensionStatus).FullName, nameof(Label_Postfix));
                harmony.Patch(getter, postfix: new HarmonyMethod(postfix));
                state[PatchKey] = true;
            }
            if (!state.TryGetValue(NamesKey, out var value))
                state[NamesKey] = value = new HashSet<string>(StringComparer.Ordinal);
            ((HashSet<string>)value).Add(extensionName);
        }
    }

    private static void Label_Postfix(ref string __result)
    {
        var state = AddonSharedState.Data;
        int count;
        lock (state)
            count = state.TryGetValue(NamesKey, out var value) ? ((HashSet<string>)value).Count : 0;
        __result = ExtensionStatusFormatting.Append(__result, count);
    }
}
