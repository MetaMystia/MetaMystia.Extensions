// SPDX-License-Identifier: AGPL-3.0-only
using System.Numerics;

namespace MetaMystia.Extensions.Give;

internal enum GiveArgumentError
{
    None,
    Syntax,
    Count
}
internal readonly record struct GiveArguments(string? Category, string Name, int Count, GiveArgumentError Error)
{
    internal static readonly string[] Categories = ["ingredient", "beverage", "food"];

    internal static GiveArguments Parse(string action, string[] args, int maximum)
    {
        bool hasCategory = args.Length > 0 && Categories.Contains(args[0], StringComparer.OrdinalIgnoreCase);
        int minimum = hasCategory ? 2 : 1;
        if (args.Length < minimum || args.Length > minimum + 1 || (action == "set" && args.Length != minimum + 1))
            return new(null, "", 0, GiveArgumentError.Syntax);
        string name = args[minimum - 1];
        if (string.IsNullOrWhiteSpace(name) || (!hasCategory && int.TryParse(name, out _)))
            return new(null, "", 0, GiveArgumentError.Syntax);
        int count = 1;
        if (args.Length > minimum)
        {
            if (!BigInteger.TryParse(args[minimum], out var requested) || requested < (action == "add" ? 1 : 0))
                return new(null, "", 0, GiveArgumentError.Count);
            count = requested > maximum ? maximum : (int)requested;
        }
        return new(hasCategory ? args[0].ToLowerInvariant() : null, name, count, GiveArgumentError.None);
    }

    internal static int Target(string action, int before, int count, int maximum) =>
        action == "add" ? (int)Math.Min((long)before + count, maximum) : Math.Min(count, maximum);
}
