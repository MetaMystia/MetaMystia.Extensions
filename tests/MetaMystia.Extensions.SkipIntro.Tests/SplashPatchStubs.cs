// SPDX-License-Identifier: AGPL-3.0-only
namespace HarmonyLib
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    internal sealed class HarmonyPatch : Attribute
    {
        public HarmonyPatch(Type type) { }
        public HarmonyPatch(string method) { }
    }
    [AttributeUsage(AttributeTargets.Method)]
    internal sealed class HarmonyPrefix : Attribute { }
}

namespace Il2CppInterop.Runtime.InteropTypes.Arrays
{
    internal sealed class Il2CppReferenceArray<T>(int length)
    {
        internal int Length { get; } = length;
    }
}

namespace TMPro
{
    internal sealed class TMP_Text { internal bool enabled = true; }
}

namespace MetaMystia.Extensions.SkipIntro
{
    internal sealed class Plugin
    {
        internal static Plugin Instance { get; } = new();
        internal bool Enabled { get; set; }
    }
}

namespace SplashScene
{
    internal sealed class SceneManager
    {
        internal sealed class SplashVisualPair;
        internal Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<SplashVisualPair> splashVisuals = new(0);
        internal CanvasGroup syncWithSteamVisual = new();
        public void Start() { }
    }
    internal sealed class CanvasGroup { internal Transform transform = new(); }
    internal sealed class Transform
    {
        internal Transform parent = null!;
        internal Transform? Child;
        internal TMPro.TMP_Text? Text;
        internal Transform? Find(string name) => name == "Text (TMP)" ? Child : null;
        internal T? GetComponent<T>() where T : class => Text as T;
    }
}
