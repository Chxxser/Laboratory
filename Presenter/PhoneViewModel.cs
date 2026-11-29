using System.Collections.Generic;
using System.ComponentModel;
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
            set { if (!value) return; AddPhone(); OnPropertyChanged(); }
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
            set { if (!value) return; EditSelectedPhone(); OnPropertyChanged(); }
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
            set { if (!value) return; SaveEditedPhone(); OnPropertyChanged(); }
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
            set { if (!value) return; DeleteSelectedPhone(); OnPropertyChanged(); }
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
            set { if (!value) return; FindPhone(); OnPropertyChanged(); }
        }
        /// <summary>
        /// Флаг срабатывания кнопки обновления списка
        /// </summary>
        public bool _refreshAction;
        /// <summary>
        /// Флаг кнопки обновления (при установке в true вызывает LoadPhones)
        /// </summary>
        public bool RefreshAction
        {
            get => _refreshAction;
            set { if (!value) return; LoadPhones(); OnPropertyChanged(); }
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
            set { if (!value) return; GroupPhones(); OnPropertyChanged(); }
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
            set { if (!value) return; ShowTopExpensive(); OnPropertyChanged(); }
        }
        /// <summary>
        /// Конструктор: сохраняет логику, подписывается на изменения и загружает список
        /// </summary>
        /// <param name="logic">Бизнес логика</param>
        public PhoneViewModel(ILogic logic)
        {
            _logic = logic;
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
            foreach (Phone phone in phones)
                Phones.Add(ConvertToDto(phone));
        }
        /// <summary>
        /// Запрашивает у логики загрузку всех телефонов
        /// </summary>
        public void LoadPhones() => _logic.AllPhone();
        /// <summary>
        /// Добавляет новый телефон из NewPhone и очищает форму
        /// </summary>
        public void AddPhone()
        {
            _logic.AddPhone(NewPhone.Brand, NewPhone.Model, NewPhone.Year,
                            NewPhone.Color, NewPhone.Price, NewPhone.Memory, NewPhone.Availability);
            NewPhone = new PhoneDto();
            Message = "Телефон добавлен!";
        }
        /// <summary>
        /// Ищет телефон по SelectedId и выводит результат в Message
        /// </summary>
        public void FindPhone()
        {
            Phone phone = _logic.PhoneId(SelectedId);
            Message = phone == null ? "Телефон не найден!" : phone.ToString();
        }
        /// <summary>
        /// Удаляет выбранный телефон
        /// </summary>
        public void DeleteSelectedPhone()
        {
            if (SelectedPhone == null) { Message = "Сначала выберите телефон!"; return; }
            bool result = _logic.DeletePhone(SelectedPhone.Id);
            Message = result ? "Телефон удалён!" : "Телефон не найден!";
        }
        /// <summary>
        /// Загружает выбранный телефон в форму редактирования
        /// </summary>
        public void EditSelectedPhone()
        {
            if (SelectedPhone == null) { Message = "Сначала выберите телефон!"; return; }
            Phone phone = _logic.PhoneId(SelectedPhone.Id);
            if (phone == null) { Message = "Телефон не найден!"; return; }
            EditPhone = ConvertToDto(phone);
            Message = "Данные загружены. Измените их и нажмите «Сохранить».";
        }
        /// <summary>
        /// Сохраняет изменения редактируемого телефона через логику
        /// </summary>
        public void SaveEditedPhone()
        {
            if (EditPhone == null || EditPhone.Id == 0)
            { Message = "Сначала выберите телефон и нажмите «Редактировать»!"; return; }
            bool result = _logic.UpdatePhone(EditPhone.Id, EditPhone.Brand, EditPhone.Model,
                EditPhone.Year, EditPhone.Color, EditPhone.Price, EditPhone.Memory, EditPhone.Availability);
            Message = result ? "Телефон обновлён!" : "Не удалось обновить телефон!";
        }
        /// <summary>
        /// Выполняет группировку телефонов по объёму памяти и выводит результат в Message
        /// </summary>
        public void GroupPhones()
        {
            var groups = _logic.GroupMemory();
            string result = "Группировка по памяти:\n";
            foreach (var group in groups)
            {
                result += $"\n{group.Key} ГБ:\n";
                foreach (Phone phone in group.Value) result += $"  {phone.Brand} {phone.Model}\n";
            }
            Message = result;
        }
        /// <summary>
        /// Выводит топ самых дорогих телефонов в Message
        /// </summary>
        public void ShowTopExpensive()
        {
            var phones = _logic.ExpensivePhones(TopCount);
            string result = $"Топ-{TopCount} дорогих телефонов:\n";
            int place = 1;
            foreach (Phone phone in phones)
            {
                result += $"{place}. {phone.Brand} {phone.Model} — {phone.Price} руб.\n";
                place++;
            }
            Message = result;
        }
    }
}