using System.Collections.Concurrent;

namespace Rosalina.stuff
{
    public static class UserCache
    {
        private static readonly ConcurrentDictionary<string, string> _cache = new ConcurrentDictionary<string, string>();

        public static void CacheUser(string userId, string userName)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(userName))
                return;
            _cache[userId] = userName;
        }

        public static bool TryGetUserName(string userId, out string userName)
        {
            userName = null;
            if (string.IsNullOrWhiteSpace(userId))
                return false;
            return _cache.TryGetValue(userId, out userName);
        }

        public static string GetUserName(string userId)
        {
            return TryGetUserName(userId, out var name) ? name : null;
        }

        public static bool HasUser(string userId)
        {
            return !string.IsNullOrWhiteSpace(userId) && _cache.ContainsKey(userId);
        }

        public static bool RemoveUser(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return false;
            return _cache.TryRemove(userId, out _);
        }

        public static void ClearAll()
        {
            _cache.Clear();
        }

        public static int Count => _cache.Count;
    }
}
