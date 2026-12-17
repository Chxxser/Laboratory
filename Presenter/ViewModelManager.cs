using System;
using Logic;
using Shared;

namespace Presenter
{
    /// <summary>
    /// Менеджер моделей представлений (VMManager).
    /// Создаёт экземпляры ViewModel и уведомляет подписчиков через события.
    /// </summary>
    public class ViewModelManager
    {
        private readonly ILogic _logic;

        /// <summary>
        /// Событие создания главной модели представления списка телефонов.
        /// </summary>
        public event Action<PhoneViewModel> PhoneViewModelCreated;

        /// <summary>
        /// Событие создания модели представления для окна добавления или редактирования.
        /// </summary>
        public event Action<AddEditPhoneViewModel> AddEditPhoneViewModelCreated;

        /// <summary>
        /// Инициализирует новый экземпляр менеджера моделей представлений.
        /// </summary>
        /// <param name="logic">Экземпляр бизнес-логики приложения.</param>
        public ViewModelManager(ILogic logic)
        {
            _logic = logic ?? throw new ArgumentNullException(nameof(logic));
        }

        /// <summary>
        /// Создаёт главную модель представления телефонов и вызывает событие её отображения.
        /// </summary>
        /// <returns>Созданный экземпляр <see cref="PhoneViewModel"/>.</returns>
        public PhoneViewModel CreatePhoneViewModel()
        {
            PhoneViewModel vm = new PhoneViewModel(_logic);
            PhoneViewModelCreated?.Invoke(vm);
            return vm;
        }

        /// <summary>
        /// Создаёт модель представления добавления/редактирования и вызывает событие её отображения.
        /// </summary>
        /// <param name="phoneToEdit">Редактируемый телефон или null при добавлении нового.</param>
        /// <returns>Созданный экземпляр <see cref="AddEditPhoneViewModel"/>.</returns>
        public AddEditPhoneViewModel CreateAddEditPhoneViewModel(PhoneDto phoneToEdit = null)
        {
            AddEditPhoneViewModel vm = new AddEditPhoneViewModel(_logic, phoneToEdit);
            AddEditPhoneViewModelCreated?.Invoke(vm);
            return vm;
        }
    }
}