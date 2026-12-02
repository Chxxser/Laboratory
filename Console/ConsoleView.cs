using Presenter;
using Shared;
using System;
using System.Globalization;

namespace ConsoleApp
{
    /// <summary>
    /// Консольное представление, работающее с PhoneViewModel в MVVM.
    /// </summary>
    public class ConsoleView
    {
        public readonly PhoneViewModel _viewModel;
        /// <summary>
        /// Инициализирует новый экземпляр консольного представления
        /// </summary>
        /// <param name="viewModel">Модель представления для управления данными телефонов</param>
        public ConsoleView(PhoneViewModel viewModel)
        {
            _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        }
        /// <summary>
        /// Выводит в консоль список всех доступных телефонов из модели представления
        /// </summary>
        public void ShowPhones()
        {
            Console.WriteLine("\n--- Список телефонов ---");
            if (_viewModel.Phones == null || _viewModel.Phones.Count == 0)
            {
                Console.WriteLine("Телефонов пока нет."); return;
            }
            foreach (var phone in _viewModel.Phones)
            {
                Console.WriteLine(
                    $"{phone.Id}. {phone.Brand} {phone.Model} " +
                    $"({phone.Year}) - {phone.Color}, {phone.Memory} ГБ, " +
                    $"{phone.Price} руб. - " +
                    $"{(phone.Availability ? "В наличии" : "Нет в наличии")}");
            }
        }
        /// <summary>
        /// Запускает главный цикл консольного меню и обработку действий пользователя
        /// </summary>
        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== На Горбушке у Ашота (Консоль - MVVM) ===");
                Console.WriteLine("1. Добавить телефон");
                Console.WriteLine("2. Показать все телефоны");
                Console.WriteLine("3. Найти телефон по ID");
                Console.WriteLine("4. Редактировать телефон");
                Console.WriteLine("5. Удалить телефон");
                Console.WriteLine("6. Группировка по памяти");
                Console.WriteLine("7. Топ самых дорогих");
                Console.WriteLine("0. Выход");
                Console.Write("Ваш выбор: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        HandleAddPhone();
                        break;
                    case "2":
                        _viewModel.LoadPhones();
                        ShowPhones();
                        break;
                    case "3":
                        {
                            int? id = ReadIntOrSpace("Введите ID (или Пробел для отмены): ", 1);
                            if (id == null) continue;
                            _viewModel.SelectedId = id.Value;
                            _viewModel.FindAction = true;
                            Console.WriteLine($"\n{_viewModel.Message}");
                            break;
                        }
                    case "4":
                        HandleEditPhone();
                        break;
                    case "5":
                        HandleDeletePhone();
                        break;
                    case "6":
                        _viewModel.GroupAction = true;
                        Console.WriteLine($"\n{_viewModel.Message}");
                        break;
                    case "7":
                        {
                            int? count = ReadIntOrSpace("Сколько телефонов показать? (или Пробел для отмены): ", 1);
                            if (count == null) continue;
                            _viewModel.TopCount = count.Value;
                            _viewModel.TopAction = true;
                            Console.WriteLine($"\n{_viewModel.Message}");
                            break;
                        }
                    case "0":
                        return;
                    default:
                        Console.WriteLine("\nНеверный пункт меню."); break;
                }
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }
        /// <summary>
        /// Обрабатывает сценарий добавления нового телефона через ввод данных с консоли
        /// </summary>
        public void HandleAddPhone()
        {
            Console.Clear();
            Console.WriteLine("--- Добавление телефона ---");
            _viewModel.NewPhone = new PhoneDto
            {
                Brand = ReadString("Бренд: "),
                Model = ReadString("Модель: "),
                Year = ReadInt("Год выпуска: ", 2000, DateTime.Now.Year + 1),
                Color = ReadString("Цвет: "),
                Price = ReadDecimal("Цена (руб.): "),
                Memory = ReadInt("Память (ГБ): ", 1, 2048),
                Availability = ReadYesNo("В наличии (да/нет): ")
            };
            _viewModel.AddAction = true;
            Console.WriteLine($"\n{_viewModel.Message}");
        }
        /// <summary>
        /// Обрабатывает сценарий выбора и редактирования существующего телефона
        /// </summary>
        public void HandleEditPhone()
        {
            Console.Clear();
            _viewModel.LoadPhones();
            ShowPhones();
            if (_viewModel.Phones.Count == 0) return;
            int? id = ReadIntOrSpace("\nВведите ID телефона для редактирования (или Пробел для возврата в меню): ", 1);
            if (id == null) return;
            _viewModel.SelectedPhone = null;
            _viewModel.SelectedId = id.Value;
            _viewModel.EditAction = true;
            if (_viewModel.EditPhone == null || _viewModel.EditPhone.Id == 0)
            {
                Console.WriteLine($"\n{_viewModel.Message}"); return;
            }
            var current = _viewModel.EditPhone;
            Console.WriteLine($"\n--- Редактирование телефона ID {current.Id} ---");
            Console.WriteLine("Оставьте поле пустым, чтобы сохранить старое значение.");
            current.Brand = ReadOptionalString("Бренд", current.Brand);
            current.Model = ReadOptionalString("Модель", current.Model);
            current.Year = ReadOptionalInt("Год", current.Year, 2000, DateTime.Now.Year + 1);
            current.Color = ReadOptionalString("Цвет", current.Color);
            current.Price = ReadOptionalDecimal("Цена", current.Price, 1);
            current.Memory = ReadOptionalInt("Память (ГБ)", current.Memory, 1, 2048);
            current.Availability = ReadOptionalBool("В наличии", current.Availability);
            _viewModel.SaveEditAction = true;
            Console.WriteLine($"\n{_viewModel.Message}");
        }
        /// <summary>
        /// Обрабатывает сценарий выбора и удаления телефона с подтверждением пользователя.
        /// </summary>
        public void HandleDeletePhone()
        {
            Console.Clear();
            _viewModel.LoadPhones();
            ShowPhones();
            if (_viewModel.Phones.Count == 0) return;
            int? id = ReadIntOrSpace("\nВведите ID телефона для удаления (или Пробел для возврата в меню): ", 1);
            if (id == null)
            {
                Console.WriteLine("\nВозврат в меню..."); return;
            }
            if (ReadYesNo("Вы действительно хотите удалить телефон? (да/нет): "))
            {
                _viewModel.SelectedPhone = null;
                _viewModel.SelectedId = id.Value;
                _viewModel.DeleteAction = true;
                Console.WriteLine($"\n{_viewModel.Message}");
            }
            else
            {
                Console.WriteLine("\nУдаление отменено.");
            }
        }
        /// <summary>
        /// Считывает целое число в заданном диапазоне либо возвращает null при вводе пробела для отмены
        /// </summary>
        /// <param name="prompt">Текст приглашения для ввода</param>
        /// <param name="min">Минимально допустимое значение</param>
        /// <param name="max">Максимально допустимое значение</param>
        /// <returns>Введённое целое число или null, если пользователь ввёл пробел</returns>
        public int? ReadIntOrSpace(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (input != null && input.Length > 0 && string.IsNullOrWhiteSpace(input))
                {
                    return null;
                }
                if (int.TryParse(input, out int result) && result >= min && result <= max)
                {
                    return result;
                }
                Console.WriteLine($"Введите целое число от {min} до {max} или пробел для отмены.");
            }
        }
        /// <summary>
        /// Считывает целое число с консоли в заданном диапазоне
        /// </summary>
        /// <param name="prompt">Текст приглашения для ввода</param>
        /// <param name="min">Минимально допустимое значение</param>
        /// <param name="max">Максимально допустимое значение</param>
        /// <returns>Корректное целое число, введённое пользователем</returns>
        public int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int result) && result >= min && result <= max)
                    return result;
                Console.WriteLine($"Введите целое число от {min} до {max}.");
            }
        }
        /// <summary>
        /// Считывает десятичное число с консоли, проверяя, что оно не меньше заданного минимума
        /// </summary>
        /// <param name="prompt">Текст приглашения для ввода</param>
        /// <param name="min">Минимально допустимое значение</param>
        /// <returns>Корректное десятичное число, введённое пользователем</returns>
        public decimal ReadDecimal(string prompt, decimal min = 1)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal result) && result >= min)
                    return result;
                if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out result) && result >= min)
                    return result;
                Console.WriteLine($"Введите корректное число не меньше {min}.");
            }
        }
        /// <summary>
        /// Считывает непустую строку с консоли
        /// </summary>
        /// <param name="prompt">Текст приглашения для ввода</param>
        /// <returns>Очищенная от крайних пробелов непустая строка</returns>
        public string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();
                Console.WriteLine("Поле не может быть пустым.");
            }
        }
        /// <summary>
        /// Считывает логический ответ пользователя («да» или «нет») с консоли
        /// </summary>
        /// <param name="prompt">Текст приглашения для ввода</param>
        /// <returns>Значение true для положительного ответа и false для отрицательного</returns>
        public bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim().ToLowerInvariant();
                if (input == "да" || input == "д" || input == "yes" || input == "y") return true;
                if (input == "нет" || input == "н" || input == "no" || input == "n") return false;
                Console.WriteLine("Введите «да» или «нет».");
            }
        }
        /// <summary>
        /// Считывает новое строковое значение или возвращает старое, если ввод пустой
        /// </summary>
        /// <param name="name">Название редактируемого поля</param>
        /// <param name="oldValue">Текущее значение поля</param>
        /// <returns>Новое введённое значение или прежнее значение при пустом вводе</returns>
        public string ReadOptionalString(string name, string oldValue)
        {
            Console.Write($"{name} ({oldValue}): ");
            string input = Console.ReadLine();
            return string.IsNullOrWhiteSpace(input) ? oldValue : input.Trim();
        }
        /// <summary>
        /// Считывает новое целое число в заданном диапазоне или возвращает старое значение при пустом вводе
        /// </summary>
        /// <param name="name">Название редактируемого поля</param>
        /// <param name="oldValue">Текущее значение поля</param>
        /// <param name="min">Минимально допустимое значение</param>
        /// <param name="max">Максимально допустимое значение</param>
        /// <returns>Новое корректное целое число или прежнее значение при пустом вводе</returns>
        public int ReadOptionalInt(string name, int oldValue, int min, int max)
        {
            while (true)
            {
                Console.Write($"{name} ({oldValue}): ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) return oldValue;
                if (int.TryParse(input, out int value) && value >= min && value <= max) return value;
                Console.WriteLine($"Введите целое число от {min} до {max}.");
            }
        }
        /// <summary>
        /// Считывает новое десятичное число не меньше заданного минимума или возвращает старое значение при пустом вводе
        /// </summary>
        /// <param name="name">Название редактируемого поля</param>
        /// <param name="oldValue">Текущее значение поля</param>
        /// <param name="min">Минимально допустимое значение</param>
        /// <returns>Новое корректное десятичное число или прежнее значение при пустом вводе</returns>
        public decimal ReadOptionalDecimal(string name, decimal oldValue, decimal min)
        {
            while (true)
            {
                Console.Write($"{name} ({oldValue}): ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) return oldValue;
                if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal value) && value >= min) return value;
                if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out value) && value >= min) return value;
                Console.WriteLine("Введите корректное положительное число.");
            }
        }
        /// <summary>
        /// Считывает новое логическое значение («да» или «нет») или возвращает старое при пустом вводе
        /// </summary>
        /// <param name="name">Название редактируемого поля</param>
        /// <param name="oldValue">Текущее значение поля</param>
        /// <returns>Новое логическое значение или прежнее значение при пустом вводе</returns>
        public bool ReadOptionalBool(string name, bool oldValue)
        {
            string oldText = oldValue ? "да" : "нет";
            while (true)
            {
                Console.Write($"{name} ({oldText}): ");
                string input = Console.ReadLine()?.Trim().ToLowerInvariant();
                if (string.IsNullOrWhiteSpace(input)) return oldValue;
                if (input == "да" || input == "д" || input == "yes" || input == "y") return true;
                if (input == "нет" || input == "н" || input == "no" || input == "n") return false;
                Console.WriteLine("Введите «да» или «нет».");
            }
        }
    }
}