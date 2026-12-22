// SPDX-License-Identifier: AGPL-3.0-only
namespace MetaMystia.Extensions.AddonKit;

internal static class AddonSharedState
{
    private const string Key = "MetaMystia.Extensions.AddonKit.SharedState";

    internal static Dictionary<string, object> Data
    {
        get
        {
            lock (AppDomain.CurrentDomain)
            {
                if (AppDomain.CurrentDomain.GetData(Key) is Dictionary<string, object> state)
                    return state;
                var created = new Dictionary<string, object>();
                AppDomain.CurrentDomain.SetData(Key, created);
                return created;
            }
        }
    }
}
