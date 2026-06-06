using System;

namespace Lab12
{
    // =========================
    // НЕПРАВИЛЬНИЙ ВАРІАНТ
    // Порушення ISP
    // =========================

    public interface IDeviceBad
    {
        void Print(string document);
        void Scan(string document);
        void Fax(string document);
    }

    public class OldPrinterBad : IDeviceBad
    {
        public void Print(string document)
        {
            Console.WriteLine($"Старий принтер друкує документ: {document}");
        }

        public void Scan(string document)
        {
            throw new NotSupportedException("Старий принтер не підтримує сканування.");
        }

        public void Fax(string document)
        {
            throw new NotSupportedException("Старий принтер не підтримує факс.");
        }
    }

    public class MultiFunctionDeviceBad : IDeviceBad
    {
        public void Print(string document)
        {
            Console.WriteLine($"БФП друкує документ: {document}");
        }

        public void Scan(string document)
        {
            Console.WriteLine($"БФП сканує документ: {document}");
        }

        public void Fax(string document)
        {
            Console.WriteLine($"БФП відправляє факс: {document}");
        }
    }

    // =========================
    // ПРАВИЛЬНИЙ ВАРІАНТ
    // Виправлення за ISP
    // =========================

    public interface IPrinter
    {
        void Print(string document);
    }

    public interface IScanner
    {
        void Scan(string document);
    }

    public interface IFax
    {
        void Fax(string document);
    }

    public class SimplePrinter : IPrinter
    {
        public void Print(string document)
        {
            Console.WriteLine($"Принтер друкує документ: {document}");
        }
    }

    public class SimpleScanner : IScanner
    {
        public void Scan(string document)
        {
            Console.WriteLine($"Сканер сканує документ: {document}");
        }
    }

    public class FaxMachine : IFax
    {
        public void Fax(string document)
        {
            Console.WriteLine($"Факс відправляє документ: {document}");
        }
    }

    public class MultiFunctionDevice : IPrinter, IScanner, IFax
    {
        public void Print(string document)
        {
            Console.WriteLine($"БФП друкує документ: {document}");
        }

        public void Scan(string document)
        {
            Console.WriteLine($"БФП сканує документ: {document}");
        }

        public void Fax(string document)
        {
            Console.WriteLine($"БФП відправляє факс: {document}");
        }
    }

    // =========================
    // КЛІЄНТСЬКИЙ КОД
    // =========================

    public class PrintService
    {
        public void PrintDocument(IPrinter printer, string document)
        {
            printer.Print(document);
        }
    }

    public class ScanService
    {
        public void ScanDocument(IScanner scanner, string document)
        {
            scanner.Scan(document);
        }
    }

    public class FaxService
    {
        public void SendFax(IFax fax, string document)
        {
            fax.Fax(document);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== НЕПРАВИЛЬНИЙ ВАРІАНТ ===");

            IDeviceBad oldPrinter = new OldPrinterBad();
            oldPrinter.Print("Звіт.docx");

            try
            {
                oldPrinter.Scan("Звіт.docx");
            }
            catch (NotSupportedException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Console.WriteLine();

            Console.WriteLine("=== ПРАВИЛЬНИЙ ВАРІАНТ ПІСЛЯ РЕФАКТОРИНГУ ===");

            IPrinter printer = new SimplePrinter();
            IScanner scanner = new SimpleScanner();
            IFax fax = new FaxMachine();

            PrintService printService = new PrintService();
            ScanService scanService = new ScanService();
            FaxService faxService = new FaxService();

            printService.PrintDocument(printer, "Курсова робота.docx");
            scanService.ScanDocument(scanner, "Паспорт.pdf");
            faxService.SendFax(fax, "Заява.pdf");

            Console.WriteLine();

            Console.WriteLine("=== БАГАТОФУНКЦІОНАЛЬНИЙ ПРИСТРІЙ ===");

            MultiFunctionDevice mfp = new MultiFunctionDevice();

            printService.PrintDocument(mfp, "Диплом.docx");
            scanService.ScanDocument(mfp, "Диплом.docx");
            faxService.SendFax(mfp, "Диплом.docx");
        }
    }
}