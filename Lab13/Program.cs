using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Lab13
{
    public class EnergyReading
    {
        public string DeviceName { get; set; }
        public double PreviousValue { get; set; }
        public double CurrentValue { get; set; }

        public EnergyReading(string deviceName, double previousValue, double currentValue)
        {
            DeviceName = deviceName;
            PreviousValue = previousValue;
            CurrentValue = currentValue;
        }

        public double Consumption => CurrentValue - PreviousValue;
    }

    public abstract class EnergyReportProcessor
    {
        public void CreateReport(string path)
        {
            List<EnergyReading> readings = ReadReadings();
            List<EnergyReading> normalizedReadings = ApplyNorms(readings);
            string report = BuildReport(normalizedReadings);
            SaveReport(path, report);
            AfterReportCreated(path);
        }

        protected abstract List<EnergyReading> ReadReadings();

        protected abstract List<EnergyReading> ApplyNorms(List<EnergyReading> readings);

        protected virtual string BuildReport(List<EnergyReading> readings)
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine("Звіт з обліку енергоспоживання");
            builder.AppendLine("--------------------------------");
            builder.AppendLine($"Дата формування: {DateTime.Now}");
            builder.AppendLine();

            foreach (EnergyReading reading in readings)
            {
                builder.AppendLine($"Пристрій: {reading.DeviceName}");
                builder.AppendLine($"Попередній показник: {reading.PreviousValue}");
                builder.AppendLine($"Поточний показник: {reading.CurrentValue}");
                builder.AppendLine($"Споживання: {reading.Consumption:F2} кВт·год");
                builder.AppendLine();
            }

            double total = readings.Sum(r => r.Consumption);

            builder.AppendLine("--------------------------------");
            builder.AppendLine($"Загальне споживання: {total:F2} кВт·год");

            return builder.ToString();
        }

        protected virtual void SaveReport(string path, string report)
        {
            File.WriteAllText(path, report, Encoding.UTF8);
        }

        protected virtual void AfterReportCreated(string path)
        {
            Console.WriteLine($"Звіт створено та збережено у файл: {path}");
        }
    }

    public class HomeEnergyReportProcessor : EnergyReportProcessor
    {
        protected override List<EnergyReading> ReadReadings()
        {
            return new List<EnergyReading>
            {
                new EnergyReading("Холодильник", 1200, 1245),
                new EnergyReading("Пральна машина", 800, 818),
                new EnergyReading("Бойлер", 1500, 1590)
            };
        }

        protected override List<EnergyReading> ApplyNorms(List<EnergyReading> readings)
        {
            double maxAllowedConsumption = 80;

            foreach (EnergyReading reading in readings)
            {
                if (reading.Consumption > maxAllowedConsumption)
                {
                    Console.WriteLine(
                        $"Попередження: пристрій \"{reading.DeviceName}\" перевищив норму споживання."
                    );
                }
            }

            return readings;
        }
    }

    public class OfficeEnergyReportProcessor : EnergyReportProcessor
    {
        protected override List<EnergyReading> ReadReadings()
        {
            return new List<EnergyReading>
            {
                new EnergyReading("Комп'ютерний клас", 3000, 3095),
                new EnergyReading("Освітлення офісу", 2000, 2040),
                new EnergyReading("Кондиціонер", 5000, 5130)
            };
        }

        protected override List<EnergyReading> ApplyNorms(List<EnergyReading> readings)
        {
            double coefficient = 1.05;

            List<EnergyReading> result = new List<EnergyReading>();

            foreach (EnergyReading reading in readings)
            {
                double correctedCurrentValue =
                    reading.PreviousValue + reading.Consumption * coefficient;

                result.Add(new EnergyReading(
                    reading.DeviceName,
                    reading.PreviousValue,
                    correctedCurrentValue
                ));
            }

            return result;
        }

        protected override string BuildReport(List<EnergyReading> readings)
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine("Офісний звіт з енергоспоживання");
            builder.AppendLine("--------------------------------");
            builder.AppendLine($"Дата формування: {DateTime.Now}");
            builder.AppendLine("До показників застосовано коефіцієнт навантаження 1.05");
            builder.AppendLine();

            foreach (EnergyReading reading in readings)
            {
                builder.AppendLine($"{reading.DeviceName}: {reading.Consumption:F2} кВт·год");
            }

            builder.AppendLine();
            builder.AppendLine($"Разом: {readings.Sum(r => r.Consumption):F2} кВт·год");

            return builder.ToString();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            EnergyReportProcessor homeReport = new HomeEnergyReportProcessor();
            EnergyReportProcessor officeReport = new OfficeEnergyReportProcessor();

            Console.WriteLine("=== Домашній звіт ===");
            homeReport.CreateReport("home_energy_report.txt");

            Console.WriteLine();

            Console.WriteLine("=== Офісний звіт ===");
            officeReport.CreateReport("office_energy_report.txt");

            Console.WriteLine();

            Console.WriteLine("Роботу програми завершено.");
        }
    }
}