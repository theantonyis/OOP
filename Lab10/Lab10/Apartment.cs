using System;

namespace Lab10
{
    [Serializable]
    public class Apartment
    {
        public int Number { get; set; }
        public double Area { get; set; }
        public int Rooms { get; set; }
        public double ElectricityUsage { get; set; }

        public override string ToString()
        {
            return $"Квартира №{Number} | {Rooms} кімн. | {Area} м² | {ElectricityUsage} кВт·год";
        }
    }
}