using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.Json;

namespace Lab7
{
    public class Apartment : IComparable<Apartment>
    {
        public int Number { get; set; }
        public double Area { get; set; }
        public int Rooms { get; set; }
        public double ElectricityUsage { get; set; }

        public Apartment(int number, double area, int rooms, double electricity)
        {
            Number = number;
            Area = area;
            Rooms = rooms;
            ElectricityUsage = electricity;
        }

        public override string ToString()
        {
            return $"Квартира №{Number}, Площа: {Area} м², Кімнат: {Rooms}, Електроенергія: {ElectricityUsage} кВт·год";
        }

        public int CompareTo(Apartment? other)
        {
            if (other is null) return 1;
            return Area.CompareTo(other.Area);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            
            Apartment a1 = new Apartment(10, 48.5, 2, 120);
            
            string textPath = "apartment.txt";
            File.WriteAllText(textPath, a1.ToString());

            Console.WriteLine("Текстова інформація записана у файл: apartment.txt");
            
            Apartment a2 = new Apartment(27, 63.2, 3, 180);
            
            // string binaryFilePath = "apartment_binary.dat";
            //
            // BinaryFormatter formatter = new BinaryFormatter();
            //
            // using (FileStream fs = new FileStream(binaryFilePath, FileMode.Create))
            // {
            //     formatter.Serialize(fs, a2);
            // }
            //
            // Console.WriteLine("Об’єкт серіалізовано у binary файл: apartment_binary.dat");
            
            string jsonPath = "apartment.json";

            string json = JsonSerializer.Serialize(a2, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(jsonPath, json);


            Console.WriteLine("Об’єкт серіалізовано у JSON файл: apartment.json");
        }
    }
}