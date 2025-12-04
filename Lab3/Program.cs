using System.Text;

namespace Lab3
{
    class Apartment
    {
        private int number;
        private double area;
        private int rooms;
        private double electricityConsumption;
        
        public Apartment()
        {
            number = 1;
            area = 30.0;
            rooms = 1;
            electricityConsumption = 50.0;
        }
        
        public Apartment(int number, double area)
        {
            this.number = number;
            this.area = area;
            rooms = 2;
            electricityConsumption = 100;
        }
        
        public Apartment(int number, double area, int rooms, double electricityConsumption)
        {
            this.number = number;
            this.area = area;
            this.rooms = rooms;
            this.electricityConsumption = electricityConsumption;
        }

        public void SetNumber(int number) => this.number = number;
        public int GetNumber() => number;

        public void SetArea(double area)
        {
            if (area > 0) this.area = area;
        }
        public double GetArea() => area;

        public void SetRooms(int rooms)
        {
            if (rooms > 0) this.rooms = rooms;
        }
        public int GetRooms() => rooms;

        public void SetElectricity(double consumption)
        {
            if (consumption >= 0) electricityConsumption = consumption;
        }
        public double GetElectricity() => electricityConsumption;
        
        public override string ToString()
        {
            return $"Квартира №{number}\n" +
                   $"Площа: {area} м²\n" +
                   $"Кількість кімнат: {rooms}\n" +
                   $"Споживання електроенергії: {electricityConsumption} кВт·год\n";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            
            Apartment flat1 = new Apartment();
            Apartment flat2 = new Apartment(12, 48.5); 
            Apartment flat3 = new Apartment(21, 73.2, 3, 210.5);
            
            Console.WriteLine("=== Об'єкт 1 (без параметрів) ===");
            Console.WriteLine(flat1);

            Console.WriteLine("=== Об'єкт 2 (часткові параметри) ===");
            Console.WriteLine(flat2);

            Console.WriteLine("=== Об'єкт 3 (усі параметри) ===");
            Console.WriteLine(flat3);

            Console.ReadLine();
        }
    }
}