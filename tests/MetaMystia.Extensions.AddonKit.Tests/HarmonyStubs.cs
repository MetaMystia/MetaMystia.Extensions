// SPDX-License-Identifier: AGPL-3.0-only
using System.Reflection;

namespace HarmonyLib
{
    public sealed class HarmonyMethod { public HarmonyMethod(MethodInfo? method) => _ = method; }
    public sealed class Harmony
    {
        internal int PatchCount { get; private set; }
        public void Patch(MethodInfo? target, HarmonyMethod? prefix = null, HarmonyMethod? postfix = null) => PatchCount++;
    }
    internal static class AccessTools
    {
        public static FieldInfo? Field(Type type, string name) =>
            type.GetField(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);
        public static MethodInfo? Method(Type type, string name, Type[]? parameters = null) =>
            parameters == null
                ? type.GetMethod(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance)
                : type.GetMethod(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance,
                    null, parameters, null);
    }
}
