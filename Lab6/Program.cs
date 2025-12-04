using System.Text;

namespace Lab6
{
    public interface IApartment
    {
        void DisplayInfo();
        double CalculateElectricityCost();
    }
    
    public class Apartment : IApartment, IComparable<Apartment>
    {
        public int Number { get; set; }
        public double Area { get; set; }
        public int Rooms { get; set; }
        public double ElectricityConsumption { get; set; }
        public string Owner { get; set; }

        public Apartment(int number, double area, int rooms, double electricityConsumption, string owner)
        {
            Number = number;
            Area = area;
            Rooms = rooms;
            ElectricityConsumption = electricityConsumption;
            Owner = owner;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Квартира №{Number}, Площа: {Area} м², Кімнат: {Rooms}, Споживання: {ElectricityConsumption} кВт·год, Власник: {Owner}");
        }

        public double CalculateElectricityCost()
        {
            double rate = 2.5;
            return ElectricityConsumption * rate;
        }
        
        public int CompareTo(Apartment? other)
        {
            if (other == null) return 1;
            return Area.CompareTo(other.Area);
        }
    }
    
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            
            List<Apartment> apartments = new List<Apartment>();
            
            apartments.Add(new Apartment(10, 45.5, 2, 120.7, "Іван Іванов"));
            apartments.Add(new Apartment(27, 72.3, 3, 210.4, "Марія Петрівна"));
            apartments.Add(new Apartment(5, 38.0, 1, 90.0, "Олег Коваль"));
            apartments.Add(new Apartment(12, 60.2, 3, 180.5, "Світлана Петрівна"));
            
            apartments.Insert(2, new Apartment(18, 50.0, 2, 130.0, "Анна Левченко"));
            
            Console.WriteLine("=== Вивід циклом for ===");
            for (int i = 0; i < apartments.Count; i++)
            {
                apartments[i].DisplayInfo();
            }
            
            Console.WriteLine("\n=== Вивід циклом foreach ===");
            foreach (var apt in apartments)
            {
                apt.DisplayInfo();
            }
            
            apartments.Sort();
            Console.WriteLine("\n=== Після сортування за площею ===");
            foreach (var apt in apartments)
            {
                apt.DisplayInfo();
            }
        }
    }
}