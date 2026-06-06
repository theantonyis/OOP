using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Lab15
{
    public class TimedCache<TKey, TValue> where TKey : notnull
    {
        private class CacheItem
        {
            public TValue Value { get; }
            public DateTime ExpirationTime { get; }

            public CacheItem(TValue value, TimeSpan ttl)
            {
                Value = value;
                ExpirationTime = DateTime.Now.Add(ttl);
            }

            public bool IsExpired()
            {
                return DateTime.Now > ExpirationTime;
            }
        }

        private readonly Dictionary<TKey, CacheItem> _items = new();

        public void Add(TKey key, TValue value, TimeSpan ttl)
        {
            _items[key] = new CacheItem(value, ttl);
        }

        public bool TryGet(TKey key, out TValue? value)
        {
            if (_items.TryGetValue(key, out CacheItem? item))
            {
                if (!item.IsExpired())
                {
                    value = item.Value;
                    return true;
                }

                _items.Remove(key);
            }

            value = default;
            return false;
        }

        public bool Remove(TKey key)
        {
            return _items.Remove(key);
        }

        public void ClearExpired()
        {
            List<TKey> expiredKeys = new();

            foreach (KeyValuePair<TKey, CacheItem> pair in _items)
            {
                if (pair.Value.IsExpired())
                {
                    expiredKeys.Add(pair.Key);
                }
            }

            foreach (TKey key in expiredKeys)
            {
                _items.Remove(key);
            }
        }

        public int Count
        {
            get
            {
                ClearExpired();
                return _items.Count;
            }
        }

        public void PrintAll()
        {
            ClearExpired();

            Console.WriteLine("Поточні записи кешу:");

            if (_items.Count == 0)
            {
                Console.WriteLine("Кеш порожній.");
                return;
            }

            foreach (KeyValuePair<TKey, CacheItem> pair in _items)
            {
                Console.WriteLine($"Ключ: {pair.Key}, Значення: {pair.Value.Value}");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            TimedCache<string, string> userCache = new TimedCache<string, string>();

            userCache.Add("user_1", "Антон", TimeSpan.FromSeconds(3));
            userCache.Add("user_2", "Марія", TimeSpan.FromSeconds(6));

            Console.WriteLine("=== Після додавання записів ===");
            userCache.PrintAll();

            Console.WriteLine();

            if (userCache.TryGet("user_1", out string? userName))
            {
                Console.WriteLine($"Знайдено user_1: {userName}");
            }
            else
            {
                Console.WriteLine("user_1 не знайдено або запис застарів.");
            }

            Console.WriteLine();
            Console.WriteLine("Очікуємо 4 секунди...");
            Thread.Sleep(4000);

            Console.WriteLine();

            Console.WriteLine("=== Після очікування 4 секунд ===");

            if (userCache.TryGet("user_1", out string? expiredUser))
            {
                Console.WriteLine($"Знайдено user_1: {expiredUser}");
            }
            else
            {
                Console.WriteLine("user_1 не знайдено або запис застарів.");
            }

            if (userCache.TryGet("user_2", out string? activeUser))
            {
                Console.WriteLine($"Знайдено user_2: {activeUser}");
            }
            else
            {
                Console.WriteLine("user_2 не знайдено або запис застарів.");
            }

            Console.WriteLine();
            userCache.PrintAll();

            Console.WriteLine();
            Console.WriteLine($"Кількість актуальних записів: {userCache.Count}");

            Console.WriteLine();

            TimedCache<int, double> temperatureCache = new TimedCache<int, double>();

            temperatureCache.Add(1, 23.5, TimeSpan.FromSeconds(5));
            temperatureCache.Add(2, 25.1, TimeSpan.FromSeconds(5));

            Console.WriteLine("=== Кеш температур ===");
            temperatureCache.PrintAll();
        }
    }
}