using AnimeFigures.Shared;
using System;
using System.Collections.Generic;

namespace AnimeFigures.ConsoleApp
{
    /// <summary>
    /// Консольное представление (View) для паттерна MVP.
    /// Реализует IMainView и транслирует ввод пользователя в события.
    /// </summary>
    public class ConsoleView : IMainView
    {
        // События View - Presenter

        /// <summary>Пользователь запросил добавление фигурки</summary>
        public event Action<FigureDto> CreateRequested;

        /// <summary>Пользователь запросил обновление фигурки</summary>
        public event Action<int, FigureDto> UpdateRequested;

        /// <summary>Пользователь запросил удаление фигурки</summary>
        public event Action<int> DeleteRequested;

        /// <summary>Пользователь запросил показ всех фигурок</summary>
        public event Action ShowAllRequested;

        /// <summary>Пользователь запросил группировку по производителям</summary>
        public event Action GroupByManufacturerRequested;

        /// <summary>Пользователь запросил фильтрацию по масштабу</summary>
        public event Action<string> FilterByScaleRequested;

        /// <summary>Пользователь выбрал фигурку (в консоли не используется, но требуется для интерфейса)</summary>
        public event Action<int?> SelectionChanged;

        /// <summary>
        /// Запускает главный цикл консольного приложения.
        /// </summary>
        public void Start()
        {
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var createDto = ReadFigureFromFields();
                        if (createDto != null)
                        {
                            CreateRequested?.Invoke(createDto);
                            WaitForUser();
                        }
                        break;
                    case "2":
                        Console.Write("\nВведите ID фигурки для обновления (или 0 для отмены): ");
                        if (int.TryParse(Console.ReadLine(), out int updateId) && updateId > 0)
                        {
                            var updateDto = ReadFigureFromFields();
                            if (updateDto != null)
                            {
                                UpdateRequested?.Invoke(updateId, updateDto);
                                WaitForUser();
                            }
                        }
                        break;
                    case "3":
                        Console.Write("\nВведите ID фигурки для удаления (или 0 для отмены): ");
                        if (int.TryParse(Console.ReadLine(), out int deleteId) && deleteId > 0)
                        {
                            DeleteRequested?.Invoke(deleteId);
                            WaitForUser();
                        }
                        break;
                    case "4":
                        ShowAllRequested?.Invoke();
                        WaitForUser();
                        break;
                    case "5":
                        GroupByManufacturerRequested?.Invoke();
                        WaitForUser();
                        break;
                    case "6":
                        Console.Write("\nВведите масштаб для фильтрации: ");
                        string scale = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(scale))
                        {
                            FilterByScaleRequested?.Invoke(scale);
                            WaitForUser();
                        }
                        break;
                    case "7":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        WaitForUser();
                        break;
                }
            }
        }

        /// <summary>
        /// Отображает главное меню
        /// </summary>
        private void ShowMenu()
        {
            Console.WriteLine("=== МАГАЗИН АНИМЕ-ФИГУРОК (КОНСОЛЬ) ===");
            Console.WriteLine("1. Добавить фигурку");
            Console.WriteLine("2. Обновить фигурку по ID");
            Console.WriteLine("3. Удалить фигурку по ID");
            Console.WriteLine("4. Показать все фигурки");
            Console.WriteLine("5. Группировка по производителю");
            Console.WriteLine("6. Фильтрация по масштабу");
            Console.WriteLine("7. Выход");
            Console.Write("Выбор: ");
        }

        /// <summary>
        /// Ожидает нажатия Enter
        /// </summary>
        private void WaitForUser()
        {
            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadLine();
        }

        /// <summary>
        /// Считывает данные фигурки из консоли. Возвращает null при ошибке ввода.
        /// </summary>
        /// <returns>Объект FigureDto или null</returns>
        private FigureDto ReadFigureFromFields()
        {
            try
            {
                Console.WriteLine("\n--- Ввод данных фигурки ---");
                Console.Write("Название: "); string name = Console.ReadLine();
                Console.Write("Персонаж: "); string character = Console.ReadLine();
                Console.Write("Аниме: "); string anime = Console.ReadLine();
                Console.Write("Производитель: "); string manufacturer = Console.ReadLine();

                Console.Write("Цена: ");
                decimal price = decimal.Parse(Console.ReadLine());

                Console.Write("Масштаб: "); string scale = Console.ReadLine();

                Console.Write("Высота (см): ");
                double height = double.Parse(Console.ReadLine());

                Console.Write("Дата выхода (ДД.ММ.ГГГГ): ");
                DateTime releaseDate = DateTime.Parse(Console.ReadLine());

                Console.Write("Количество: ");
                int inStock = int.Parse(Console.ReadLine());

                return new FigureDto
                {
                    Name = name.Trim(),
                    Character = character.Trim(),
                    Anime = anime.Trim(),
                    Manufacturer = manufacturer.Trim(),
                    Price = price,
                    Scale = scale.Trim(),
                    Height = height,
                    ReleaseDate = releaseDate,
                    InStock = inStock
                };
            }
            catch
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка формата ввода! Попробуйте снова.");
                Console.ResetColor();
                return null;
            }
        }

        // Реализация IMainView (Presenter - View)

        /// <summary>
        /// Отображает список фигурок в консоли
        /// </summary>
        /// <param name="figures">Список DTO-объектов</param>
        public void ShowFigures(List<FigureDto> figures)
        {
            Console.WriteLine("\n=== СПИСОК ФИГУРОК ===");
            if (figures.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            foreach (var f in figures)
            {
                Console.WriteLine($"[{f.Id}] {f.Name} ({f.Character} из {f.Anime}) — {f.Manufacturer}, {f.Scale}, {f.Price} р., в наличии: {f.InStock} шт.");
            }
        }

        /// <summary>
        /// Отображает сообщение пользователю
        /// </summary>
        /// <param name="message">Текст сообщения</param>
        /// <param name="title">Заголовок</param>
        /// <param name="isError">Флаг ошибки (влияет на цвет)</param>
        public void ShowMessage(string message, string title, bool isError = false)
        {
            Console.ForegroundColor = isError ? ConsoleColor.Red : ConsoleColor.Green;
            Console.WriteLine($"\n[{title}] {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Отображает результат группировки по производителям
        /// </summary>
        /// <param name="groups">Словарь: ключ — производитель, значение — список фигурок</param>
        public void ShowGroups(Dictionary<string, List<FigureDto>> groups)
        {
            Console.WriteLine("\n=== ГРУППИРОВКА ПО ПРОИЗВОДИТЕЛЯМ ===");
            if (groups.Count == 0)
            {
                Console.WriteLine("Нет данных.");
                return;
            }

            foreach (var group in groups)
            {
                Console.WriteLine($"{group.Key} ({group.Value.Count} шт.):");
                foreach (var f in group.Value)
                {
                    Console.WriteLine($"   • {f.Name} — {f.Price} р.");
                }
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Заполняет поля (в консоли не используется, но требуется интерфейсом)
        /// </summary>
        /// <param name="figure">DTO фигурки</param>
        public void FillFields(FigureDto figure)
        {
 
        }

        /// <summary>
        /// Очищает поля (в консоли не используется, но требуется интерфейсом)
        /// </summary>
        public void ClearFields()
        {
            // В консоли нет постоянных полей, очищать нечего.
        }
    }
}