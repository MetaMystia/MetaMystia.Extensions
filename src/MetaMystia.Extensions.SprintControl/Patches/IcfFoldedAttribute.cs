// SPDX-License-Identifier: AGPL-3.0-only

namespace MetaMystia.Extensions.SprintControl.Patches;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class IcfFoldedAttribute(string reason) : Attribute
{
    public string Reason { get; } = reason;
}
