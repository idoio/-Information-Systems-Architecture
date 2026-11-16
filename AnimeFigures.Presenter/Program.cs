using System;
using System.Windows.Forms;
using AnimeFigures.Shared;

namespace AnimeFigures.Presenter
{
    /// <summary>
    /// Главная точка входа приложения (Composition Root).
    /// Запускает либо WinForms, либо Console интерфейс.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Запуск приложения с выбором интерфейса.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Console.WriteLine("=== МАГАЗИН АНИМЕ-ФИГУРОК ===");
            Console.WriteLine("Выберите интерфейс для запуска:");
            Console.WriteLine("1. Windows Forms");
            Console.WriteLine("2. Консоль");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    StartWinForms();
                    break;
                case "2":
                    StartConsole();
                    break;
                default:
                    Console.WriteLine("Неверный выбор. Завершение работы.");
                    break;
            }
        }

        /// <summary>
        /// Запускает приложение с оконным интерфейсом
        /// </summary>
        private static void StartWinForms()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Создаем View (форма)
            var mainForm = new AnimeFigures.WinForms.MainForm();

            // Создаем Presenter и внедряем View
            var presenter = CompositionRoot.CreateMainPresenter(mainForm);

            // Запускаем цикл сообщений Windows
            Application.Run(mainForm);

            // Очистка
            presenter.Dispose();
            CompositionRoot.Shutdown();
        }

        /// <summary>
        /// Запускает приложение с консольным интерфейсом
        /// </summary>
        private static void StartConsole()
        {
            // Создаем View
            var consoleView = new AnimeFigures.ConsoleApp.ConsoleView();

            // Создаем Presenter и внедряем View
            var presenter = CompositionRoot.CreateMainPresenter(consoleView);

            consoleView.Start();

            presenter.Dispose();
            CompositionRoot.Shutdown();
        }
    }
}