
using System;
using System.Linq;
using Shared;
using Logic;
using Model;

namespace Presenter
{
    /// <summary>
    /// Единственный MVP-презентер для Console и WinForms.
    /// </summary>
    public class PhonePresenter
    {
        private readonly IView _view;
        private readonly ILogic _logic;

        public PhonePresenter(IView view, ILogic logic)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _logic = logic ?? throw new ArgumentNullException(nameof(logic));

            _view.AddPhoneClicked += OnAddPhone;
            _view.AddPhoneRequested += OnAddPhoneRequested;

            _view.DeletePhoneClicked += OnDeletePhone;
            _view.RefreshClicked += OnRefresh;
            _view.FindPhoneClicked += OnFindPhone;

            _view.EditPhoneClicked += OnEditPhone;
            _view.EditPhoneRequested += OnEditPhoneRequested;

            _view.GroupMemoryClicked += OnGroupMemory;
            _view.TopExpensiveClicked += OnTopExpensive;
        }

        /// <summary>
        /// Преобразование Model в DTO.
        /// </summary>
        private static PhoneDto ToDto(Phone phone)
        {
            return new PhoneDto
            {
                Id = phone.Id,
                Brand = phone.Brand,
                Model = phone.Model,
                Year = phone.Year,
                Color = phone.Color,
                Memory = phone.Memory,
                Price = phone.Price,
                Availability = phone.Availability
            };
        }

        /// <summary>
        /// Запрос данных для добавления у представления.
        /// </summary>
        private void OnAddPhone()
        {
            try
            {
                _view.RequestAddPhone();
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка ввода данных: {ex.Message}");
            }
        }

        /// <summary>
        /// Добавление полученных от представления данных.
        /// </summary>
        private void OnAddPhoneRequested(PhoneDto phone)
        {
            if (phone == null)
            {
                _view.ShowMessage("Данные телефона отсутствуют.");
                return;
            }

            try
            {
                _logic.AddPhone(
                    phone.Brand,
                    phone.Model,
                    phone.Year,
                    phone.Color,
                    phone.Price,
                    phone.Memory,
                    phone.Availability);

                _view.ShowMessage("Телефон успешно добавлен!");
                OnRefresh();
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка добавления: {ex.Message}");
            }
        }

        /// <summary>
        /// Удаление телефона.
        /// </summary>
        private void OnDeletePhone(int id)
        {
            if (id <= 0)
            {
                _view.ShowMessage("ID должен быть положительным числом.");
                return;
            }

            try
            {
                bool result = _logic.DeletePhone(id);

                if (!result)
                {
                    _view.ShowMessage("Телефон не найден или не удалён.");
                    return;
                }

                _view.ShowMessage("Телефон успешно удалён!");
                OnRefresh();
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка удаления: {ex.Message}");
            }
        }

        /// <summary>
        /// Получение и отображение списка телефонов.
        /// </summary>
        private void OnRefresh()
        {
            try
            {
                var phones = _logic.AllPhone();

                if (phones == null)
                {
                    _view.ShowMessage("Не удалось получить список телефонов.");
                    return;
                }

                _view.ShowPhones(phones.Select(ToDto).ToList());
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка загрузки списка: {ex.Message}");
            }
        }

        /// <summary>
        /// Поиск телефона по ID.
        /// </summary>
        private void OnFindPhone(int id)
        {
            if (id <= 0)
            {
                _view.ShowMessage("ID должен быть положительным числом.");
                return;
            }

            try
            {
                var phone = _logic.PhoneId(id);

                if (phone == null)
                {
                    _view.ShowMessage("Телефон не найден.");
                    return;
                }

                _view.ShowPhones(new[] { ToDto(phone) });
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка поиска: {ex.Message}");
            }
        }

        /// <summary>
        /// Получение телефона и запрос новых данных у представления.
        /// </summary>
        private void OnEditPhone(int id)
        {
            if (id <= 0)
            {
                _view.ShowMessage("ID должен быть положительным числом.");
                return;
            }

            try
            {
                var phone = _logic.PhoneId(id);

                if (phone == null)
                {
                    _view.ShowMessage("Телефон не найден.");
                    return;
                }

                _view.RequestEditPhone(ToDto(phone));
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка получения телефона: {ex.Message}");
            }
        }

        /// <summary>
        /// Сохранение полученных от представления изменений.
        /// </summary>
        private void OnEditPhoneRequested(PhoneDto phone)
        {
            if (phone == null || phone.Id <= 0)
            {
                _view.ShowMessage("Некорректные данные телефона.");
                return;
            }

            try
            {
                bool result = _logic.UpdatePhone(
                    phone.Id,
                    phone.Brand,
                    phone.Model,
                    phone.Year,
                    phone.Color,
                    phone.Price,
                    phone.Memory,
                    phone.Availability);

                if (!result)
                {
                    _view.ShowMessage("Не удалось обновить телефон.");
                    return;
                }

                _view.ShowMessage("Телефон успешно обновлён!");
                OnRefresh();
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка редактирования: {ex.Message}");
            }
        }

        /// <summary>
        /// Группировка телефонов по памяти.
        /// </summary>
        private void OnGroupMemory()
        {
            try
            {
                var groups = _logic.GroupMemory();

                if (groups == null || groups.Count == 0)
                {
                    _view.ShowMessage("Нет телефонов для группировки.");
                    return;
                }

                string message = "Группировка по памяти:\n";

                foreach (var group in groups.OrderBy(g => g.Key))
                {
                    message += $"\n{group.Key} ГБ:\n";

                    foreach (var phone in group.Value)
                    {
                        message += $"  - {phone.Brand} {phone.Model}\n";
                    }
                }

                _view.ShowMessage(message);
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка группировки: {ex.Message}");
            }
        }

        /// <summary>
        /// Топ самых дорогих телефонов.
        /// </summary>
        private void OnTopExpensive(int count)
        {
            if (count <= 0)
            {
                _view.ShowMessage("Количество должно быть больше нуля.");
                return;
            }

            try
            {
                var phones = _logic.ExpensivePhones(count);

                if (phones == null || phones.Count == 0)
                {
                    _view.ShowMessage("Телефоны не найдены.");
                    return;
                }

                string message = $"Топ-{count} дорогих телефонов:\n";

                for (int i = 0; i < phones.Count; i++)
                {
                    message +=
                        $"{i + 1}. {phones[i].Brand} {phones[i].Model} " +
                        $"- {phones[i].Price} руб.\n";
                }

                _view.ShowMessage(message);
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка получения топа: {ex.Message}");
            }
        }
    }
}
