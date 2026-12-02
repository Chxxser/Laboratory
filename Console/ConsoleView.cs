using Presenter;
using Shared;
using System;
using System.Globalization;

namespace ConsoleApp
{
    /// <summary>
    /// Консольное представление (View), работающее с PhoneViewModel (MVVM).
    /// </summary>
    public class ConsoleView
    {
        private readonly PhoneViewModel _viewModel;

        public ConsoleView(PhoneViewModel viewModel)
        {
            _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        }

        public void ShowPhones()
        {
            Console.WriteLine("\n--- Список телефонов ---");

            if (_viewModel.Phones == null || _viewModel.Phones.Count == 0)
            {
                Console.WriteLine("Телефонов пока нет.");
                return;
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
                        Console.WriteLine("\nНеверный пункт меню.");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        private void HandleAddPhone()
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

        private void HandleEditPhone()
        {
            Console.Clear();
            // Пункт 4: Сначала показываем список телефонов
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
                Console.WriteLine($"\n{_viewModel.Message}");
                return;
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

        private void HandleDeletePhone()
        {
            Console.Clear();
            _viewModel.LoadPhones();
            ShowPhones();

            if (_viewModel.Phones.Count == 0) return;

            // Пункт 5: При вводе пробела возвращаемся в меню
            int? id = ReadIntOrSpace("\nВведите ID телефона для удаления (или Пробел для возврата в меню): ", 1);
            if (id == null)
            {
                Console.WriteLine("\nВозврат в меню...");
                return;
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

        private int? ReadIntOrSpace(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                // Если введён пробел (или строка из пробелов) — возврат в меню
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

        private int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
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

        private decimal ReadDecimal(string prompt, decimal min = 1)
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

        private string ReadString(string prompt)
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

        private bool ReadYesNo(string prompt)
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
        private string ReadOptionalString(string name, string oldValue)
        {
            Console.Write($"{name} ({oldValue}): ");
            string input = Console.ReadLine();
            return string.IsNullOrWhiteSpace(input) ? oldValue : input.Trim();
        }
        private int ReadOptionalInt(string name, int oldValue, int min, int max)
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
        private decimal ReadOptionalDecimal(string name, decimal oldValue, decimal min)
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
        private bool ReadOptionalBool(string name, bool oldValue)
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