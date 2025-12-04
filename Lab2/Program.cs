namespace Lab2
{
    using System;
    using System.Text;

    class Apartment
    {
        public int Number { get; set; }
        public int Rooms { get; set; }
        
        private double area;
        private double electricityConsumption;
        
        public Apartment(int number, double area, int rooms, double electricityConsumption)
        {
            Number = number;
            this.area = area;
            Rooms = rooms;
            this.electricityConsumption = electricityConsumption;
        }
        
        public void SetArea(double area)
        {
            if (area > 0)
                this.area = area;
        }

        public double GetArea()
        {
            return area;
        }
        
        public void SetElectricity(double consumption)
        {
            if (consumption >= 0)
                electricityConsumption = consumption;
        }

        public double GetElectricity()
        {
            return electricityConsumption;
        }
        
        public override string ToString()
        {
            return $"Квартира №{Number}\n" +
                   $"Площа: {area} м²\n" +
                   $"Кількість кімнат: {Rooms}\n" +
                   $"Споживання електроенергії: {electricityConsumption} кВт·год\n";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            
            Apartment flat1 = new Apartment(10, 50.2, 2, 140.5);
            Apartment flat2 = new Apartment(25, 73.8, 3, 215.9);
            
            Console.WriteLine(flat1);
            Console.WriteLine(flat2);
            
            flat1.SetArea(55.0);
            flat1.SetElectricity(150.0);

            Console.WriteLine("Після змін:");
            Console.WriteLine(flat1);

            Console.ReadLine();
        }
    }

}