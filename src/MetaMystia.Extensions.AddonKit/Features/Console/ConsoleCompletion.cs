// SPDX-License-Identifier: AGPL-3.0-only
using MetaMystia.ConsoleSystem;

namespace MetaMystia.Extensions.AddonKit;

internal static class ConsoleCompletion
{
    internal static readonly Dictionary<Suggestion, string> Replacements = [];
    internal static bool OptionalSubmit { get; set; }

    internal static void Reset()
    {
        Replacements.Clear();
        OptionalSubmit = false;
    }
}
