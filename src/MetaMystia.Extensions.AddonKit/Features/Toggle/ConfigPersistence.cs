// SPDX-License-Identifier: AGPL-3.0-only
using BepInEx.Configuration;
using BepInEx.Logging;

namespace MetaMystia.Extensions.AddonKit;

internal static class ConfigPersistence
{
    internal static bool TrySet<T>(ConfigFile config, ConfigEntry<T> entry, T value, ManualLogSource log, string name)
    {
        T previous = entry.Value;
        entry.Value = value;
        try
        {
            config.Save();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            entry.Value = previous;
            log.LogError($"Failed to save {name} configuration: {exception.Message}");
            return false;
        }

        return true;
    }
}
