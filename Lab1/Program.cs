using System.Text;

namespace  Lab1
{
    class Apartment
    {
        public int Number { get; set; }
        public double Area { get; set; }
        public int Rooms { get; set; }
        public double ElectricityConsumption { get; set; }

        public Apartment(int number, double area, int rooms, double electricityConsumption)
        {
            Number = number;
            Area = area;
            Rooms = rooms;
            ElectricityConsumption = electricityConsumption;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Квартира №{Number}");
            Console.WriteLine($"Площа: {Area} м²");
            Console.WriteLine($"Кількість кімнат: {Rooms}");
            Console.WriteLine($"Споживання електроенергії: {ElectricityConsumption} кВт·год\n");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            
            Apartment flat1 = new Apartment(12, 45.5, 2, 120.7);
            Apartment flat2 = new Apartment(27, 72.3, 3, 210.4);
            
            flat1.DisplayInfo();
            flat2.DisplayInfo();

            Console.ReadLine();
        }
    }
}
