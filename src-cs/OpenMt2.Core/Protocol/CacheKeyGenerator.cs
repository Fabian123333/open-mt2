namespace OpenMt2.Core.Protocol;

public static class CacheKeyGenerator
{
    public static string CreateTokenKey(string key) => $"token:{key}";

    public static string CreateEmpireKey(uint accountId) => $"game:empire:{accountId}";

    public static string CreateItemUpdateKey(uint ownerId, uint itemId) => $"player:{ownerId}:update:item:{itemId}";

    public static string CreateItemDeleteKey(uint ownerId, uint itemId) => $"player:{ownerId}:delete:item:{itemId}";
}
