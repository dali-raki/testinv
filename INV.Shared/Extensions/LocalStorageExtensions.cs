using Blazored.LocalStorage;
using System;
namespace INV.Shared.Extensions;

public static class LocalStorageExtensions
{
    public static async Task<int> GetPageSize(this ILocalStorageService storage, LocalStorageKeys keys, int defaultValue = 20)
    {
        if (keys == LocalStorageKeys.ClientPage)
        {
            var value = await storage.GetItemAsync<int>(keys.ToString());
            return (value == 10 || value == 15 || value == 20) ? value : 20;
        }
        else if (keys == LocalStorageKeys.DriverPage)
        {
            var value = await storage.GetItemAsync<int>(keys.ToString());
            return (value == 8 || value == 12) ? value : 8;
        }
        else
        {
            return defaultValue;
        }
    }

    public static async Task SetPageSize(this ILocalStorageService storage, LocalStorageKeys keys, int size)
    {
        if (keys == LocalStorageKeys.ClientPage)
        {
            if (size != 10 && size != 15 && size != 20)
            {
                size = 20;
            }
        }
        else if (keys == LocalStorageKeys.DriverPage)
        {
            if (size != 8 && size != 12)
            {
                size = 8;
            }
        }
        await storage.SetItemAsync(keys.ToString(), size);
    }

}
public enum LocalStorageKeys
{
    ClientPage,
    DriverPage
}
