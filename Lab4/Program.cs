using System.Text;

namespace Lab4
{
    class Apartment
    {
        private int number;
        private double area;
        private int rooms;
        private double electricityConsumption;
        
        public int Number
        {
            get { return number; }
            set
            {
                if (value > 0) number = value;
            }
        }

        public double Area
        {
            get { return area; }
            set
            {
                if (value > 0) area = value;
            }
        }
        
        public string Owner { get; set; }
        public string HeatingType { get; set; }
        
        public double ElectricityCost
        {
            get { return electricityConsumption * 2.5; }
        }
        
        public Apartment()
        {
            Number = 1;
            Area = 30;
            rooms = 1;
            electricityConsumption = 50;
            Owner = "Невідомо";
            HeatingType = "Електричне";
        }
        
        public Apartment(int number, double area)
        {
            Number = number;
            Area = area;
            rooms = 2;
            electricityConsumption = 100;
            Owner = "Невідомо";
            HeatingType = "Газове";
        }
        
        public Apartment(int number, double area, int rooms, double electricityConsumption, string owner, string heating)
        {
            Number = number;
            Area = area;
            this.rooms = rooms;
            this.electricityConsumption = electricityConsumption;
            Owner = owner;
            HeatingType = heating;
        }
        
        public void IncreaseElectricity(double amount)
        {
            electricityConsumption += amount;
        }
        
        public void UpdateRooms(ref int newRooms)
        {
            if (newRooms > 0)
                rooms = newRooms;
        }

        public override string ToString()
        {
            return $"Квартира №{Number}\n" +
                   $"Площа: {Area} м²\n" +
                   $"Кімнат: {rooms}\n" +
                   $"Споживання електроенергії: {electricityConsumption} кВт·год\n" +
                   $"Оплата за електроенергію: {ElectricityCost} грн\n" +
                   $"Власник: {Owner}\n" +
                   $"Тип опалення: {HeatingType}\n";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Apartment flat = new Apartment(12, 50.5, 3, 120, "Орендар", "Газове");

            Console.WriteLine("=== Початкові дані ===");
            Console.WriteLine(flat);
            
            flat.Owner = "Віктор Грошев";
            flat.HeatingType = "Електричне";

            flat.IncreaseElectricity(30);

            int newRoomCount = 4;
            flat.UpdateRooms(ref newRoomCount);

            Console.WriteLine("\n=== Після змін ===");
            Console.WriteLine(flat);

            Console.ReadLine();
        }
    }
}