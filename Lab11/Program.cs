using System;

namespace Lab11
{
    public interface ITimeProvider
    {
        DateTimeOffset UtcNow { get; }
    }

    public sealed class SystemTimeProvider : ITimeProvider
    {
        private static readonly Lazy<SystemTimeProvider> _instance =
            new Lazy<SystemTimeProvider>(() => new SystemTimeProvider());

        public static SystemTimeProvider Instance => _instance.Value;

        private DateTimeOffset? _fixedTime;

        private SystemTimeProvider()
        {
        }

        public DateTimeOffset UtcNow
        {
            get
            {
                return _fixedTime ?? DateTimeOffset.UtcNow;
            }
        }
        
        public DateTimeOffset LocalNow
        {
            get
            {
                return UtcNow.ToLocalTime();
            }
        }

        public void SetFixedTime(DateTimeOffset fixedTime)
        {
            _fixedTime = fixedTime;
        }

        public void Reset()
        {
            _fixedTime = null;
        }
    }

    public class ModuleA
    {
        public SystemTimeProvider GetTimeProvider()
        {
            return SystemTimeProvider.Instance;
        }

        public void ShowTime()
        {
            Console.WriteLine($"ModuleA time: {SystemTimeProvider.Instance.UtcNow}");
        }
    }

    public class ModuleB
    {
        public SystemTimeProvider GetTimeProvider()
        {
            return SystemTimeProvider.Instance;
        }

        public void ShowTime()
        {
            Console.WriteLine($"ModuleB time: {SystemTimeProvider.Instance.UtcNow}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            ModuleA moduleA = new ModuleA();
            ModuleB moduleB = new ModuleB();

            SystemTimeProvider providerFromA = moduleA.GetTimeProvider();
            SystemTimeProvider providerFromB = moduleB.GetTimeProvider();

            Console.WriteLine("Перевірка єдиного екземпляра Singleton:");
            Console.WriteLine($"ReferenceEquals: {ReferenceEquals(providerFromA, providerFromB)}");
            Console.WriteLine($"HashCode A: {providerFromA.GetHashCode()}");
            Console.WriteLine($"HashCode B: {providerFromB.GetHashCode()}");

            Console.WriteLine();

            Console.WriteLine("Поточний системний UTC-час:");
            moduleA.ShowTime();
            moduleB.ShowTime();

            Console.WriteLine();
            
            Console.WriteLine("Поточний локальний час:");
            Console.WriteLine(SystemTimeProvider.Instance.LocalNow);
            
            Console.WriteLine();

            Console.WriteLine("Фіксуємо час для тестування:");
            providerFromA.SetFixedTime(new DateTimeOffset(2026, 6, 6, 12, 0, 0, TimeSpan.Zero));

            moduleA.ShowTime();
            moduleB.ShowTime();

            Console.WriteLine();

            Console.WriteLine("Скидаємо фіксований час:");
            providerFromB.Reset();

            moduleA.ShowTime();
            moduleB.ShowTime();
        }
    }
}