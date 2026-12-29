// SPDX-License-Identifier: AGPL-3.0-only
namespace BepInEx.Configuration
{
    public sealed class ConfigEntry<T>
    {
        public T Value { get; set; } = default!;
    }

    public sealed class ConfigFile
    {
        public Action? SaveAction { get; set; }
        public void Save() => SaveAction?.Invoke();
    }
}
