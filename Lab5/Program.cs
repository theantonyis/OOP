using System.Text;

namespace Lab5
{
    public interface IApartment
    {
        void DisplayInfo();
        double CalculateElectricityCost();
    }
    
    public class Apartment : IApartment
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
    }
    
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            
            Apartment flat1 = new Apartment(10, 45.5, 2, 120.7, "Віктор Грошев");
            Apartment flat2 = new Apartment(27, 72.3, 3, 210.4, "Дарина Левченко");
            
            flat1.DisplayInfo();
            Console.WriteLine($"Вартість електроенергії: {flat1.CalculateElectricityCost()} грн\n");

            flat2.DisplayInfo();
            Console.WriteLine($"Вартість електроенергії: {flat2.CalculateElectricityCost()} грн");
        }
    }
}