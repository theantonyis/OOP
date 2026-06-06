using System;
using System.Text;

namespace Lab14
{
    // =========================
    // Абстрактні продукти
    // =========================

    public interface IButton
    {
        void Render();
    }

    public interface ITextBox
    {
        void Render();
    }

    public interface ICheckBox
    {
        void Render();
    }

    // =========================
    // Абстрактна фабрика
    // =========================

    public interface IUiFactory
    {
        IButton CreateButton();
        ITextBox CreateTextBox();
        ICheckBox CreateCheckBox();
    }

    // =========================
    // Продукти світлої теми
    // =========================

    public class LightButton : IButton
    {
        public void Render()
        {
            Console.WriteLine("[Світла тема] Кнопка: білий фон, чорний текст");
        }
    }

    public class LightTextBox : ITextBox
    {
        public void Render()
        {
            Console.WriteLine("[Світла тема] Текстове поле: світлий фон, темна рамка");
        }
    }

    public class LightCheckBox : ICheckBox
    {
        public void Render()
        {
            Console.WriteLine("[Світла тема] Прапорець: світлий стиль");
        }
    }

    // =========================
    // Продукти темної теми
    // =========================

    public class DarkButton : IButton
    {
        public void Render()
        {
            Console.WriteLine("[Темна тема] Кнопка: темний фон, світлий текст");
        }
    }

    public class DarkTextBox : ITextBox
    {
        public void Render()
        {
            Console.WriteLine("[Темна тема] Текстове поле: темний фон, світла рамка");
        }
    }

    public class DarkCheckBox : ICheckBox
    {
        public void Render()
        {
            Console.WriteLine("[Темна тема] Прапорець: темний стиль");
        }
    }

    // =========================
    // Конкретні фабрики
    // =========================

    public class LightThemeFactory : IUiFactory
    {
        public IButton CreateButton()
        {
            return new LightButton();
        }

        public ITextBox CreateTextBox()
        {
            return new LightTextBox();
        }

        public ICheckBox CreateCheckBox()
        {
            return new LightCheckBox();
        }
    }

    public class DarkThemeFactory : IUiFactory
    {
        public IButton CreateButton()
        {
            return new DarkButton();
        }

        public ITextBox CreateTextBox()
        {
            return new DarkTextBox();
        }

        public ICheckBox CreateCheckBox()
        {
            return new DarkCheckBox();
        }
    }

    // =========================
    // Клієнтський код
    // =========================

    public class ApplicationWindow
    {
        private readonly IButton _button;
        private readonly ITextBox _textBox;
        private readonly ICheckBox _checkBox;

        public ApplicationWindow(IUiFactory factory)
        {
            _button = factory.CreateButton();
            _textBox = factory.CreateTextBox();
            _checkBox = factory.CreateCheckBox();
        }

        public void Render()
        {
            Console.WriteLine("Відображення вікна програми:");
            _button.Render();
            _textBox.Render();
            _checkBox.Render();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== СВІТЛА ТЕМА ===");
            IUiFactory lightFactory = new LightThemeFactory();
            ApplicationWindow lightWindow = new ApplicationWindow(lightFactory);
            lightWindow.Render();

            Console.WriteLine();

            Console.WriteLine("=== ТЕМНА ТЕМА ===");
            IUiFactory darkFactory = new DarkThemeFactory();
            ApplicationWindow darkWindow = new ApplicationWindow(darkFactory);
            darkWindow.Render();

            Console.WriteLine();

            Console.WriteLine("Програма завершила роботу.");
        }
    }
}