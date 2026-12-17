using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Logic;
using Model;
using Shared;

namespace Presenter
{
    /// <summary>
    /// ViewModel для работы с телефонами. Использует DTO и BindingList.
    /// </summary>
    public class PhoneViewModel : ViewModel
    {
        /// <summary>
        /// Бизнес-логика
        /// </summary>
        public readonly ILogic _logic;
        /// <summary>
        /// Список телефонов для привязки к DataGrid
        /// </summary>
        public BindingList<PhoneDto> Phones { get; }
        /// <summary>
        /// Текст сообщения о результате операции
        /// </summary>
        public string _message = string.Empty;
        /// <summary>
        /// Текст сообщения о результате операции (для Binding)
        /// </summary>
        public string Message { get => _message; set => SetProperty(ref _message, value); }
        /// <summary>
        /// ID выбранного телефона для поиска
        /// </summary>
        public int _selectedId;
        /// <summary>
        /// ID выбранного телефона для поиска (для Binding)
        /// </summary>
        public int SelectedId { get => _selectedId; set => SetProperty(ref _selectedId, value); }
        /// <summary>
        /// Выбранный в списке телефон
        /// </summary>
        public PhoneDto _selectedPhone;
        /// <summary>
        /// Выбранный в списке телефон (для Binding)
        /// </summary>
        public PhoneDto SelectedPhone
        {
            get => _selectedPhone;
            set
            {
                SetProperty(ref _selectedPhone, value);
                if (value != null) SelectedId = value.Id;
            }
        }
        /// <summary>
        /// Количество телефонов для вывода в топе
        /// </summary>
        public int _topCount = 3;
        /// <summary>
        /// Количество телефонов для вывода в топе (для Binding)
        /// </summary>
        public int TopCount { get => _topCount; set => SetProperty(ref _topCount, value); }
        /// <summary>
        /// Данные для добавления нового телефона
        /// </summary>
        public PhoneDto _newPhone = new PhoneDto();
        /// <summary>
        /// Данные для добавления нового телефона (для Binding)
        /// </summary>
        public PhoneDto NewPhone { get => _newPhone; set => SetProperty(ref _newPhone, value); }
        /// <summary>
        /// Данные редактируемого телефона
        /// </summary>
        public PhoneDto _editPhone = new PhoneDto();
        /// <summary>
        /// Данные редактируемого телефона (для Binding)
        /// </summary>
        public PhoneDto EditPhone { get => _editPhone; set => SetProperty(ref _editPhone, value); }
        /// <summary>
        /// Флаг срабатывания кнопки добавления
        /// </summary>
        public bool _addAction;
        /// <summary>
        /// Флаг кнопки добавления (при установке в true вызывает AddPhone)
        /// </summary>
        public bool AddAction
        {
            get => _addAction;
            set { if (!value) return; AddPhone(); _addAction = false; OnPropertyChanged(); }
        }
        /// <summary>
        /// Флаг срабатывания кнопки редактирования
        /// </summary>
        public bool _editAction;
        /// <summary>
        /// Флаг кнопки редактирования (при установке в true вызывает EditSelectedPhone)
        /// </summary>
        public bool EditAction
        {
            get => _editAction;
            set { if (!value) return; EditSelectedPhone(); _editAction = false; OnPropertyChanged(); }
        }
        /// <summary>
        /// Флаг срабатывания кнопки сохранения изменений
        /// </summary>
        public bool _saveEditAction;
        /// <summary>
        /// Флаг кнопки сохранения (при установке в true вызывает SaveEditedPhone)
        /// </summary>
        public bool SaveEditAction
        {
            get => _saveEditAction;
            set { if (!value) return; SaveEditedPhone(); _saveEditAction = false; OnPropertyChanged(); }
        }
        /// <summary>
        /// Флаг срабатывания кнопки удаления
        /// </summary>
        public bool _deleteAction;
        /// <summary>
        /// Флаг кнопки удаления (при установке в true вызывает DeleteSelectedPhone)
        /// </summary>
        public bool DeleteAction
        {
            get => _deleteAction;
            set { if (!value) return; DeleteSelectedPhone(); _deleteAction = false; OnPropertyChanged(); }
        }
        /// <summary>
        /// Флаг срабатывания кнопки поиска
        /// </summary>
        public bool _findAction;
        /// <summary>
        /// Флаг кнопки поиска (при установке в true вызывает FindPhone)
        /// </summary>
        public bool FindAction
        {
            get => _findAction;
            set { if (!value) return; FindPhone(); _findAction = false; OnPropertyChanged(); }
        }
        /// <summary>
        /// Флаг срабатывания кнопки группировки
        /// </summary>
        public bool _groupAction;
        /// <summary>
        /// Флаг кнопки группировки (при установке в true вызывает GroupPhones)
        /// </summary>
        public bool GroupAction
        {
            get => _groupAction;
            set { if (!value) return; GroupPhones(); _groupAction = false; OnPropertyChanged(); }
        }
        /// <summary>
        /// Флаг срабатывания кнопки топа дорогих
        /// </summary>
        public bool _topAction;
        /// <summary>
        /// Флаг кнопки топа (при установке в true вызывает ShowTopExpensive)
        /// </summary>
        public bool TopAction
        {
            get => _topAction;
            set { if (!value) return; ShowTopExpensive(); _topAction = false; OnPropertyChanged(); }
        }
        /// <summary>
        /// Конструктор: сохраняет логику, подписывается на изменения и загружает список
        /// </summary>
        /// <param name="logic">Бизнес логика</param>
        public PhoneViewModel(ILogic logic)
        {
            _logic = logic ?? throw new ArgumentNullException(nameof(logic));
            Phones = new BindingList<PhoneDto>();
            _logic.DataChanged += OnDataChanged;
            LoadPhones();
        }
        /// <summary>
        /// Конвертирует доменную модель Phone в PhoneDto
        /// </summary>
        /// <param name="phone">Доменная модель телефона</param>
        /// <returns>DTO телефона (основные характеристики)</returns>
        public PhoneDto ConvertToDto(Phone phone)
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
        /// Обработчик изменения данных: перезаполняет список DTO
        /// </summary>
        /// <param name="phones">Актуальный список телефонов из логики</param>
        public void OnDataChanged(List<Phone> phones)
        {
            Phones.Clear();
            if (phones == null) return;

            foreach (Phone phone in phones)
            {
                Phones.Add(ConvertToDto(phone));
            }
        }
        /// <summary>
        /// Запрашивает у логики загрузку всех телефонов
        /// </summary>
        public void LoadPhones() => _logic.AllPhone();
        /// <summary>
        /// Проверяет корректность заполнения полей объекта телефона перед сохранением
        /// </summary>
        /// <param name="phone">DTO-объект телефона, данные которого необходимо проверить</param>
        /// <param name="error">Выходной параметр с текстом ошибки или пустой строкой при успешной проверке</param>
        /// <returns>Значение true, если все поля телефона заполнены корректно; иначе false</returns>
        public bool ValidatePhone(PhoneDto phone, out string error)
        {
            if (phone == null)
            {
                error = "Данные телефона не заполнены.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(phone.Brand))
            {
                error = "Ошибка: укажите бренд телефона!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(phone.Model))
            {
                error = "Ошибка: укажите модель телефона!";
                return false;
            }
            int maxYear = DateTime.Now.Year + 1;
            if (phone.Year < 2000 || phone.Year > maxYear)
            {
                error = $"Ошибка: год выпуска должен быть от 2000 до {maxYear}!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(phone.Color))
            {
                error = "Ошибка: укажите цвет телефона!";
                return false;
            }
            if (phone.Memory <= 0 || phone.Memory > 2048)
            {
                error = "Ошибка: объем памяти должен быть от 1 до 2048 ГБ!";
                return false;
            }
            if (phone.Price <= 0)
            {
                error = "Ошибка: цена должна быть больше нуля!";
                return false;
            }

            error = string.Empty;
            return true;
        }
        /// <summary>
        /// Добавляет новый телефон из NewPhone и очищает форму
        /// </summary>
        public bool AddPhone()
        {
            if (!ValidatePhone(NewPhone, out string error))
            {
                Message = error;
                return false;
            }

            _logic.AddPhone(
                NewPhone.Brand.Trim(),
                NewPhone.Model.Trim(),
                NewPhone.Year,
                NewPhone.Color.Trim(),
                NewPhone.Price,
                NewPhone.Memory,
                NewPhone.Availability);

            NewPhone = new PhoneDto();
            Message = "Телефон успешно добавлен!";
            return true;
        }
        /// <summary>
        /// Ищет телефон по SelectedId и выводит результат в Message
        /// </summary>
        public void FindPhone()
        {
            if (SelectedId <= 0)
            {
                Message = "Введите корректный ID (больше 0)!";
                return;
            }

            Phone phone = _logic.PhoneId(SelectedId);
            Message = phone == null ? $"Телефон с ID {SelectedId} не найден!" : phone.ToString();
        }
        /// <summary>
        /// Удаляет выбранный телефон
        /// </summary>
        public bool DeleteSelectedPhone()
        {
            int idToDelete = SelectedPhone != null ? SelectedPhone.Id : SelectedId;
            if (idToDelete <= 0)
            {
                Message = "Сначала выберите телефон!";
                return false;
            }

            bool result = _logic.DeletePhone(idToDelete);
            if (result)
            {
                SelectedPhone = null;
                Message = "Телефон успешно удалён!";
                return true;
            }

            Message = "Телефон не найден!";
            return false;
        }
        /// <summary>
        /// Загружает выбранный телефон в форму редактирования
        /// </summary>
        public bool EditSelectedPhone()
        {
            int idToEdit = SelectedPhone != null ? SelectedPhone.Id : SelectedId;
            if (idToEdit <= 0)
            {
                Message = "Сначала выберите телефон!";
                return false;
            }

            Phone phone = _logic.PhoneId(idToEdit);
            if (phone == null)
            {
                Message = "Телефон не найден!";
                return false;
            }

            EditPhone = ConvertToDto(phone);
            Message = "Данные загружены. Измените их и нажмите «Сохранить изменения».";
            return true;
        }
        /// <summary>
        /// Сохраняет изменения редактируемого телефона через логику
        /// </summary>
        public bool SaveEditedPhone()
        {
            if (EditPhone == null || EditPhone.Id <= 0)
            {
                Message = "Сначала выберите телефон и загрузите его для редактирования!";
                return false;
            }

            if (!ValidatePhone(EditPhone, out string error))
            {
                Message = error;
                return false;
            }

            bool result = _logic.UpdatePhone(
                EditPhone.Id,
                EditPhone.Brand.Trim(),
                EditPhone.Model.Trim(),
                EditPhone.Year,
                EditPhone.Color.Trim(),
                EditPhone.Price,
                EditPhone.Memory,
                EditPhone.Availability);

            if (result)
            {
                EditPhone = new PhoneDto();
                Message = "Телефон успешно обновлён!";
                return true;
            }

            Message = "Не удалось обновить телефон!";
            return false;
        }
        /// <summary>
        /// Выполняет группировку телефонов по объёму памяти и выводит результат в Message
        /// </summary>
        public void GroupPhones()
        {
            var groups = _logic.GroupMemory();
            if (groups == null || groups.Count == 0)
            {
                Message = "Нет телефонов для группировки.";
                return;
            }
            string result = "Группировка по памяти:\n";
            foreach (var group in groups.OrderBy(g => g.Key))
            {
                result += $"\n{group.Key} ГБ:\n";
                foreach (Phone phone in group.Value)
                {
                    result += $"  - {phone.Brand} {phone.Model}\n";
                }
            }
            Message = result;
        }
        /// <summary>
        /// Выводит топ самых дорогих телефонов в Message
        /// </summary>
        public void ShowTopExpensive()
        {
            if (TopCount <= 0)
            {
                Message = "Количество телефонов для топа должно быть больше 0!";
                return;
            }
            var phones = _logic.ExpensivePhones(TopCount);
            if (phones == null || phones.Count == 0)
            {
                Message = "Телефоны не найдены.";
                return;
            }
            string result = $"Топ-{TopCount} дорогих телефонов:\n";
            int place = 1;
            foreach (Phone phone in phones)
            {
                result += $"{place}. {phone.Brand} {phone.Model} — {phone.Price} руб.\n";
                place++;
            }
            Message = result;
        }
        /// <summary>
        /// Событие запроса на открытие окна добавления или редактирования телефона (передаёт PhoneDto или null).
        /// </summary>
        public event Action<PhoneDto> OpenAddEditRequested;

        public bool _openAddWindowAction;
        /// <summary>
        /// Флаг открытия окна добавления нового телефона
        /// </summary>
        public bool OpenAddWindowAction
        {
            get => _openAddWindowAction;
            set
            {
                if (!value) return;
                OpenAddEditRequested?.Invoke(null);
                _openAddWindowAction = false;
                OnPropertyChanged();
            }
        }

        public bool _openEditWindowAction;
        /// <summary>
        /// Флаг открытия окна редактирования выбранного телефона
        /// </summary>
        public bool OpenEditWindowAction
        {
            get => _openEditWindowAction;
            set
            {
                if (!value) return;
                if (SelectedPhone == null)
                {
                    Message = "Сначала выберите телефон в таблице!";
                }
                else
                {
                    OpenAddEditRequested?.Invoke(SelectedPhone);
                }
                _openEditWindowAction = false;
                OnPropertyChanged();
            }
        }
    }
}