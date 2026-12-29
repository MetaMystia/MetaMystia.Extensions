// SPDX-License-Identifier: AGPL-3.0-only
using HarmonyLib;

using MetaMystia.Multiplayer;

namespace MetaMystia.Extensions.SkipQTE;

[HarmonyPatch(typeof(MetaMystia.Multiplayer.GameSession))]
internal static class GameSessionPatch
{
    [HarmonyPatch(nameof(GameSession.StartHost))]
    [HarmonyPostfix]
    private static void StartHost_Postfix()
    {
        QTEState.IsOnline();
    }

    [HarmonyPatch(nameof(GameSession.Connect))]
    [HarmonyPostfix]
    private static void Connect_Postfix()
    {
        QTEState.IsOnline();
    }

    [HarmonyPatch(nameof(GameSession.ConnectOfficial))]
    [HarmonyPostfix]
    private static void ConnectOfficial_Postfix()
    {
        QTEState.IsOnline();
    }

    [HarmonyPatch(nameof(GameSession.Stop))]
    [HarmonyPostfix]
    private static void Stop_Postfix()
    {
        QTEState.IsOnline();
    }
}
