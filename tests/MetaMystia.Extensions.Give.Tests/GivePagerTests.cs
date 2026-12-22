// SPDX-License-Identifier: AGPL-3.0-only
using HarmonyLib;
using MetaMystia.Extensions.AddonKit;
using MetaMystia.UI;
using TMPro;
using UnityEngine;
using Xunit;

namespace MetaMystia.Extensions.Give.Tests;

public sealed class GivePagerTests
{
    [Fact]
    public void PagerIsRegisteredAsAHarmonyPatch()
        => Assert.NotEmpty(typeof(ConsolePager).GetCustomAttributes(typeof(HarmonyPatch), false));

    [Fact]
    public void ArrowKeysTurnPagesAndTypingEndsNavigation()
    {
        var first = new List<string>();
        GivePager.Open("food", first.Add);
        Assert.Contains("Food0", Assert.Single(first));
        InGameConsole.Messages.Clear();
        var field = new TMP_InputField();
        Input.Pressed = KeyCode.RightArrow;
        ConsolePager.HandleInput_Prefix(field);
        Assert.Contains("Food8", Assert.Single(InGameConsole.Messages));
        InGameConsole.Messages.Clear();
        Input.Pressed = KeyCode.LeftArrow;
        ConsolePager.HandleInput_Prefix(field);
        Assert.Contains("Food0", Assert.Single(InGameConsole.Messages));
        InGameConsole.Messages.Clear();
        field.text = "/give";
        ConsolePager.HandleInput_Prefix(field);
        field.text = "";
        Input.Pressed = KeyCode.RightArrow;
        ConsolePager.HandleInput_Prefix(field);
        Assert.Empty(InGameConsole.Messages);
        ConsolePager.Close_Postfix();
        Input.Pressed = null;
    }
}
