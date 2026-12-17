using System;
using Logic;
using Shared;

namespace Presenter
{
    /// <summary>
    /// Модель представления для окна добавления и редактирования телефона.
    /// </summary>
    public class AddEditPhoneViewModel : ViewModel
    {
        private readonly ILogic _logic;
        private readonly bool _isEditMode;

        /// <summary>
        /// Данные создаваемого или редактируемого телефона.
        /// </summary>
        public PhoneDto CurrentPhone { get; }

        /// <summary>
        /// Заголовок окна.
        /// </summary>
        public string WindowTitle => _isEditMode ? "Редактирование телефона" : "Добавление телефона";

        private string _errorMessage = string.Empty;

        /// <summary>
        /// Сообщение об ошибке валидации.
        /// </summary>
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        private bool _saveAction;

        /// <summary>
        /// Флаг сохранения данных телефона.
        /// </summary>
        public bool SaveAction
        {
            get => _saveAction;
            set
            {
                if (!value) return;
                Save();
                _saveAction = false;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Событие закрытия окна после успешного сохранения.
        /// </summary>
        public event Action RequestClose;

        /// <summary>
        /// Инициализирует модель представления для добавления или редактирования телефона.
        /// </summary>
        /// <param name="logic">Экземпляр бизнес-логики.</param>
        /// <param name="phoneToEdit">Редактируемый телефон или null при добавлении нового.</param>
        public AddEditPhoneViewModel(ILogic logic, PhoneDto phoneToEdit = null)
        {
            _logic = logic ?? throw new ArgumentNullException(nameof(logic));
            if (phoneToEdit != null)
            {
                _isEditMode = true;
                CurrentPhone = new PhoneDto
                {
                    Id = phoneToEdit.Id,
                    Brand = phoneToEdit.Brand,
                    Model = phoneToEdit.Model,
                    Year = phoneToEdit.Year,
                    Color = phoneToEdit.Color,
                    Memory = phoneToEdit.Memory,
                    Price = phoneToEdit.Price,
                    Availability = phoneToEdit.Availability
                };
            }
            else
            {
                _isEditMode = false;
                CurrentPhone = new PhoneDto
                {
                    Year = DateTime.Now.Year,
                    Memory = 128,
                    Availability = true
                };
            }
        }

        /// <summary>
        /// Проверяет данные и сохраняет телефон через бизнес-логику.
        /// </summary>
        public void Save()
        {
            if (string.IsNullOrWhiteSpace(CurrentPhone.Brand)) { ErrorMessage = "Ошибка: укажите бренд телефона!"; return; }
            if (string.IsNullOrWhiteSpace(CurrentPhone.Model)) { ErrorMessage = "Ошибка: укажите модель телефона!"; return; }
            int maxYear = DateTime.Now.Year + 1;
            if (CurrentPhone.Year < 2000 || CurrentPhone.Year > maxYear) { ErrorMessage = $"Ошибка: год от 2000 до {maxYear}!"; return; }
            if (string.IsNullOrWhiteSpace(CurrentPhone.Color)) { ErrorMessage = "Ошибка: укажите цвет телефона!"; return; }
            if (CurrentPhone.Memory <= 0 || CurrentPhone.Memory > 2048) { ErrorMessage = "Ошибка: память от 1 до 2048 ГБ!"; return; }
            if (CurrentPhone.Price <= 0) { ErrorMessage = "Ошибка: цена должна быть больше нуля!"; return; }

            if (_isEditMode)
            {
                _logic.UpdatePhone(
                    CurrentPhone.Id,
                    CurrentPhone.Brand.Trim(),
                    CurrentPhone.Model.Trim(),
                    CurrentPhone.Year,
                    CurrentPhone.Color.Trim(),
                    CurrentPhone.Price,
                    CurrentPhone.Memory,
                    CurrentPhone.Availability);
            }
            else
            {
                _logic.AddPhone(
                    CurrentPhone.Brand.Trim(),
                    CurrentPhone.Model.Trim(),
                    CurrentPhone.Year,
                    CurrentPhone.Color.Trim(),
                    CurrentPhone.Price,
                    CurrentPhone.Memory,
                    CurrentPhone.Availability);
            }

            RequestClose?.Invoke();
        }
    }
}