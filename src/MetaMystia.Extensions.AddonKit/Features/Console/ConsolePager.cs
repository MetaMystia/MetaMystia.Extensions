// SPDX-License-Identifier: AGPL-3.0-only
using HarmonyLib;
using TMPro;
using UnityEngine;

using MetaMystia.UI;

namespace MetaMystia.Extensions.AddonKit;

[HarmonyPatch]
internal static class ConsolePager
{
    private const string ActivePagerKey = "MetaMystia.Extensions.AddonKit.ConsolePager.Active";
    private static readonly Action Cancel = Reset;
    private static Action<int>? _showPage;
    private static Action? _showBoundary;
    private static int _pages;
    private static int _page;

    internal static void Open(int pages, Action<int> showPage, Action showBoundary)
    {
        (AppDomain.CurrentDomain.GetData(ActivePagerKey) as Action)?.Invoke();
        _pages = pages;
        _page = 0;
        _showPage = showPage;
        _showBoundary = showBoundary;
        AppDomain.CurrentDomain.SetData(ActivePagerKey, Cancel);
    }

    private static void Reset()
    {
        _showPage = null;
        _showBoundary = null;
        if (ReferenceEquals(AppDomain.CurrentDomain.GetData(ActivePagerKey), Cancel))
            AppDomain.CurrentDomain.SetData(ActivePagerKey, null);
    }

    [HarmonyPatch(typeof(InGameConsole), "HandleInput")]
    [HarmonyPrefix]
    internal static void HandleInput_Prefix(TMP_InputField ____field)
    {
        if (_showPage == null) return;
        if (____field == null || !string.IsNullOrEmpty(____field.text)) { Reset(); return; }
        if (Input.compositionString.Length != 0) return;
        int delta = Input.GetKeyDown(KeyCode.LeftArrow) ? -1 : Input.GetKeyDown(KeyCode.RightArrow) ? 1 : 0;
        if (delta == 0) return;
        if (_page + delta < 0 || _page + delta >= _pages) { _showBoundary?.Invoke(); return; }
        _page += delta;
        _showPage(_page);
    }

    [HarmonyPatch(typeof(InGameConsole), "Close")]
    [HarmonyPostfix]
    internal static void Close_Postfix() => Reset();
}
