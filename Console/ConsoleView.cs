using Humanizer;
using Shared;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace ConsoleApp
{
    /// <summary>
    /// Консольное представление (View)
    /// </summary>
    public class ConsoleView : Shared.IView
    {
        /// <summary>
        /// Событие: нажата кнопка "Добавить"
        /// </summary>
        public event Action AddPhoneClicked;

        /// <summary>
        /// Событие: нажата кнопка "Удалить" (передает ID)
        /// </summary>
        public event Action<int> DeletePhoneClicked;

        /// <summary>
        /// Событие: нажата кнопка "Обновить"
        /// </summary>
        public event Action RefreshClicked;

        /// <summary>
        /// Событие: нажата кнопка "Найти по ID" (передает ID)
        /// </summary>
        public event Action<int> FindPhoneClicked;

        /// <summary>
        /// Событие: нажата кнопка "Редактировать" (передает ID)
        /// </summary>
        public event Action<int> EditPhoneClicked;

        /// <summary>
        /// Событие: нажата кнопка "Группировка по памяти"
        /// </summary>
        public event Action GroupMemoryClicked;

        /// <summary>
        /// Событие: нажата кнопка "Топ дорогих" (передает количество)
        /// </summary>
        public event Action<int> TopExpensiveClicked;

        /// <summary>
        /// Событие: данные для добавления телефона
        /// </summary>
        public event Action<PhoneDto> AddPhoneRequested;

        /// <summary>
        /// Событие: данные для редактирования телефона
        /// </summary>
        public event Action<PhoneDto> EditPhoneRequested;

        /// <summary>
        /// Вывод списка телефонов в консол
        /// </summary>
        /// <param name="phones">Список телефонов</param>
        public void ShowPhones(IEnumerable<PhoneDto> phones)
        {
            Console.WriteLine("\n--- Список телефонов ---");

            if (phones == null)
            {
                Console.WriteLine("Не удалось получить список.");
                return;
            }
            bool hasPhones = false;
            foreach (var phone in phones)
            {
                hasPhones = true;
                Console.WriteLine(
                    $"{phone.Id}. {phone.Brand} {phone.Model} " +
                    $"({phone.Year}) - {phone.Color}, {phone.Memory} ГБ, " +
                    $"{phone.Price} руб. - " +
                    $"{(phone.Availability ? "В наличии" : "Нет в наличии")}");
            }
            if (!hasPhones)
                Console.WriteLine("Телефонов пока нет.");
        }

        /// <summary>
        /// Вывод сообщения в консоль
        /// </summary>
        /// <param name="message">Текст сообщения</param>
        public void ShowMessage(string message)
        {
            Console.WriteLine($"\n{message}");
        }

        /// <summary>
        /// Запуск консольного меню
        /// </summary>
        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== На Горбушке у Ашота (Консоль) ===");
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
                        AddPhoneClicked?.Invoke();
                        break;
                    case "2":
                        RefreshClicked?.Invoke();
                        break;
                    case "3":
                        {
                            int id = ReadInt("Введите ID: ", 1);
                            FindPhoneClicked?.Invoke(id);
                            break;
                        }
                    case "4":
                        {
                            int id = ReadInt("Введите ID телефона: ", 1);
                            EditPhoneClicked?.Invoke(id);
                            break;
                        }
                    case "5":
                        {
                            RefreshClicked?.Invoke();
                            int id = ReadInt(
                                "\nВведите ID телефона для удаления: ", 1);
                            if (ReadYesNo("Вы действительно хотите удалить телефон?"))
                                DeletePhoneClicked?.Invoke(id);
                            else
                                ShowMessage("Удаление отменено.");

                            break;
                        }
                    case "6":
                        GroupMemoryClicked?.Invoke();
                        break;
                    case "7":
                        {
                            int count = ReadInt(
                                "Сколько телефонов показать? ", 1);
                            TopExpensiveClicked?.Invoke(count);
                            break;
                        }
                    case "0":
                        return;
                    default:
                        ShowMessage("Неверный пункт меню.");
                        break;
                }
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        /// <summary>
        /// Безопасный ввод целого числа
        /// </summary>
        /// <param name="prompt">Приглашение к вводу</param>
        /// <param name="min">Минимальное значение</param>
        /// <param name="max">Максимальное значение</param>
        /// <returns>Введенное число</returns>
        private int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int result) &&
                    result >= min && result <= max)
                {
                    return result;
                }
                Console.WriteLine(
                    $"Введите целое число от {min} до {max}.");
            }
        }

        /// <summary>
        /// Безопасный ввод дробного числа
        /// </summary>
        /// <param name="prompt">Приглашение к вводу</param>
        /// <param name="min">Минимальное значение</param>
        /// <param name="max">Максимальное значение</param>
        /// <returns>Введенное число</returns>
        private decimal ReadDecimal(string prompt, decimal min = 1)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (decimal.TryParse(
                        input,
                        NumberStyles.Number,
                        CultureInfo.CurrentCulture,
                        out decimal result) &&
                    result >= min)
                {
                    return result;
                }

                // Дополнительно поддерживаем ввод через точку.
                if (decimal.TryParse(
                        input,
                        NumberStyles.Number,
                        CultureInfo.InvariantCulture,
                        out result) &&
                    result >= min)
                {
                    return result;
                }

                Console.WriteLine(
                    $"Введите корректное число не меньше {min}.");
            }
        }

        /// <summary>
        /// Безопасный ввод строки
        /// </summary>
        /// <param name="prompt">Приглашение к вводу</param>
        /// <returns>Введенная строка</returns>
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

        /// <summary>
        /// Безопасный ввод "да/нет"
        /// </summary>
        /// <param name="prompt">Приглашение к вводу</param>
        /// <returns>True если "да", иначе False</returns>
        private bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim().ToLowerInvariant();

                if (input == "да" || input == "д" ||
                    input == "yes" || input == "y")
                    return true;

                if (input == "нет" || input == "н" ||
                    input == "no" || input == "n")
                    return false;

                Console.WriteLine("Введите «да» или «нет».");
            }
        }

        /// <summary>
        /// Запрос данных для добавления нового телефона
        /// </summary>
        public void RequestAddPhone()
        {
            Console.Clear();
            Console.WriteLine("--- Добавление телефона ---");

            var phone = new PhoneDto
            {
                Brand = ReadString("Бренд: "),
                Model = ReadString("Модель: "),
                Year = ReadInt(
                    "Год выпуска: ", 2000, DateTime.Now.Year + 1),
                Color = ReadString("Цвет: "),
                Price = ReadDecimal("Цена (руб.): "),
                Memory = ReadInt("Память (ГБ): ", 1, 2048),
                Availability = ReadYesNo("В наличии (да/нет): ")
            };

            AddPhoneRequested?.Invoke(phone);
        }

        /// <summary>
        /// Запрос данных для редактирования телефона
        /// </summary>
        /// <param name="phone">Телефон для редактирования</param>
        public void RequestEditPhone(PhoneDto phone)
        {
            if (phone == null)
            {
                ShowMessage("Телефон не найден.");
                return;
            }

            Console.Clear();
            Console.WriteLine(
                $"--- Редактирование телефона ID {phone.Id} ---");

            Console.WriteLine("Оставьте поле пустым, чтобы сохранить старое значение.");

            string brand = ReadOptionalString("Бренд", phone.Brand);
            string model = ReadOptionalString("Модель", phone.Model);

            int year = ReadOptionalInt(
                "Год", phone.Year, 2000, DateTime.Now.Year + 1);

            string color = ReadOptionalString("Цвет", phone.Color);

            decimal price = ReadOptionalDecimal(
                "Цена", phone.Price, 1);

            int memory = ReadOptionalInt(
                "Память (ГБ)", phone.Memory, 1, 2048);

            bool availability = ReadOptionalBool(
                "В наличии", phone.Availability);

            var editedPhone = new PhoneDto
            {
                Id = phone.Id,
                Brand = brand,
                Model = model,
                Year = year,
                Color = color,
                Price = price,
                Memory = memory,
                Availability = availability
            };

            EditPhoneRequested?.Invoke(editedPhone);
        }

        private string ReadOptionalString(string name, string oldValue)
        {
            Console.Write($"{name} ({oldValue}): ");
            string input = Console.ReadLine();

            return string.IsNullOrWhiteSpace(input)
                ? oldValue
                : input.Trim();
        }

        private int ReadOptionalInt(
            string name, int oldValue, int min, int max)
        {
            while (true)
            {
                Console.Write($"{name} ({oldValue}): ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    return oldValue;

                if (int.TryParse(input, out int value) &&
                    value >= min && value <= max)
                    return value;

                Console.WriteLine(
                    $"Введите целое число от {min} до {max}.");
            }
        }

        private decimal ReadOptionalDecimal(
            string name, decimal oldValue, decimal min)
        {
            while (true)
            {
                Console.Write($"{name} ({oldValue}): ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    return oldValue;

                if (decimal.TryParse(
                        input, NumberStyles.Number,
                        CultureInfo.CurrentCulture, out decimal value) &&
                    value >= min)
                    return value;

                if (decimal.TryParse(
                        input, NumberStyles.Number,
                        CultureInfo.InvariantCulture, out value) &&
                    value >= min)
                    return value;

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

                if (string.IsNullOrWhiteSpace(input))
                    return oldValue;

                if (input == "да" || input == "д" ||
                    input == "yes" || input == "y")
                    return true;

                if (input == "нет" || input == "н" ||
                    input == "no" || input == "n")
                    return false;

                Console.WriteLine("Введите «да» или «нет».");
            }
        }
    }
}