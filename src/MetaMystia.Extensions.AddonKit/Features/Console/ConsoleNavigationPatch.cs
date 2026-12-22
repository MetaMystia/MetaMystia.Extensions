// SPDX-License-Identifier: AGPL-3.0-only
using System.Collections;
using System.Reflection;

using HarmonyLib;
using TMPro;
using UnityEngine;

using MetaMystia.ConsoleSystem;
using MetaMystia.UI;

namespace MetaMystia.Extensions.AddonKit;

[HarmonyPatch(typeof(InGameConsole))]
internal static class ConsoleNavigationPatch
{
    private static int _generation;
    private static int _pending;
    private static string _text = "";
    private static KeyCode _key;
    private static int _direction;

    [HarmonyPrepare]
    private static bool Prepare(MethodBase? original)
    {
        if (original == null) return true;
        string method = original.Name == "Close" ? nameof(Close_Postfix) : nameof(HandleInput_Postfix);
        var patches = Harmony.GetPatchInfo(original)?.Postfixes;
        return patches == null || !patches.Any(patch => patch.PatchMethod.Name == method
            && patch.PatchMethod.DeclaringType?.FullName == typeof(ConsoleNavigationPatch).FullName);
    }

    [HarmonyPatch("HandleInput")]
    [HarmonyPostfix]
    private static void HandleInput_Postfix(
        CompletionEngine ____completion,
        ConsoleHistory ____history,
        TMP_InputField ____field,
        ref bool ____popupDirty,
        ref int ____caretRestore,
        int ____caretBefore)
    {
        int direction = Input.GetKeyDown(KeyCode.UpArrow) ? -1 : Input.GetKeyDown(KeyCode.DownArrow) ? 1 : 0;
        if (direction != 0)
        {
            _generation++;
            _pending = 0;
            if (Input.compositionString.Length == 0 && ____field != null && ____field.isFocused
                && ____completion.HasItems && !____history.IsBrowsing)
            {
                _key = direction < 0 ? KeyCode.UpArrow : KeyCode.DownArrow;
                _direction = direction;
                _text = ____field.text;
                PluginHost.Instance.StartManagedCoroutine(Repeat(_generation, _key));
            }
        }
        if (_pending == 0) return;
        int pending = _pending;
        _pending = 0;
        if (pending != _generation || !InGameConsole.IsOpen || ____field == null || !____field.isFocused
            || ____field.text != _text || !Input.GetKey(_key) || Input.compositionString.Length != 0
            || !(____completion.HasItems && !____history.IsBrowsing))
        {
            _generation++;
            return;
        }
        ____completion.Move(_direction);
        ____caretRestore = ____caretBefore;
        ____popupDirty = true;
    }

    private static IEnumerator Repeat(int generation, KeyCode key)
    {
        yield return new WaitForSecondsRealtime(0.35f);
        var interval = new WaitForSecondsRealtime(0.08f);
        while (generation == _generation && InGameConsole.IsOpen && Input.GetKey(key))
        {
            _pending = generation;
            yield return interval;
        }
    }

    [HarmonyPatch("Close")]
    [HarmonyPostfix]
    private static void Close_Postfix()
    {
        _generation++;
        _pending = 0;
    }
}
