using System;
using System.Text;

namespace Lab16
{
    public class Product
    {
        public string Name { get; }
        public decimal Price { get; }
        public double WeightKg { get; }

        public Product(string name, decimal price, double weightKg)
        {
            Name = name;
            Price = price;
            WeightKg = weightKg;
        }
    }

    public interface IWarrantyService
    {
        int GetWarrantyMonths(Product product);
    }

    public interface IShippingEstimator
    {
        decimal EstimateShipping(Product product, string city);
    }

    public class StandardWarrantyService : IWarrantyService
    {
        public int GetWarrantyMonths(Product product)
        {
            return 12;
        }
    }

    public class ExtendedWarrantyService : IWarrantyService
    {
        public int GetWarrantyMonths(Product product)
        {
            return product.Price >= 20000 ? 36 : 24;
        }
    }

    public class FixedShippingEstimator : IShippingEstimator
    {
        public decimal EstimateShipping(Product product, string city)
        {
            return 120m;
        }
    }

    public class WeightBasedShippingEstimator : IShippingEstimator
    {
        public decimal EstimateShipping(Product product, string city)
        {
            decimal basePrice = 80m;
            decimal pricePerKg = 35m;

            return basePrice + (decimal)product.WeightKg * pricePerKg;
        }
    }

    public class ElectronicsOrderService
    {
        private readonly IWarrantyService _warrantyService;
        private readonly IShippingEstimator _shippingEstimator;

        public ElectronicsOrderService(
            IWarrantyService warrantyService,
            IShippingEstimator shippingEstimator)
        {
            _warrantyService = warrantyService;
            _shippingEstimator = shippingEstimator;
        }

        public void CreateOrder(Product product, string city)
        {
            int warrantyMonths = _warrantyService.GetWarrantyMonths(product);
            decimal shippingPrice = _shippingEstimator.EstimateShipping(product, city);
            decimal totalPrice = product.Price + shippingPrice;

            Console.WriteLine("Оформлення замовлення");
            Console.WriteLine("----------------------");
            Console.WriteLine($"Товар: {product.Name}");
            Console.WriteLine($"Ціна товару: {product.Price} грн");
            Console.WriteLine($"Вага: {product.WeightKg} кг");
            Console.WriteLine($"Місто доставки: {city}");
            Console.WriteLine($"Гарантія: {warrantyMonths} міс.");
            Console.WriteLine($"Вартість доставки: {shippingPrice} грн");
            Console.WriteLine($"Загальна сума: {totalPrice} грн");
        }
    }

    public static class CompositionRoot
    {
        public static ElectronicsOrderService BuildStandardOrderService()
        {
            IWarrantyService warrantyService = new StandardWarrantyService();
            IShippingEstimator shippingEstimator = new FixedShippingEstimator();

            return new ElectronicsOrderService(warrantyService, shippingEstimator);
        }

        public static ElectronicsOrderService BuildPremiumOrderService()
        {
            IWarrantyService warrantyService = new ExtendedWarrantyService();
            IShippingEstimator shippingEstimator = new WeightBasedShippingEstimator();

            return new ElectronicsOrderService(warrantyService, shippingEstimator);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Product laptop = new Product("Ноутбук Lenovo IdeaPad", 28500m, 2.4);
            Product headphones = new Product("Навушники JBL", 2400m, 0.3);

            Console.WriteLine("=== Стандартне замовлення ===");
            ElectronicsOrderService standardService =
                CompositionRoot.BuildStandardOrderService();

            standardService.CreateOrder(headphones, "Київ");

            Console.WriteLine();

            Console.WriteLine("=== Преміум замовлення ===");
            ElectronicsOrderService premiumService =
                CompositionRoot.BuildPremiumOrderService();

            premiumService.CreateOrder(laptop, "Львів");
        }
    }
}