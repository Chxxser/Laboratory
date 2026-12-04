using Logic;

namespace Presenter
{
    /// <summary>
    /// Менеджер представлений (ViewModel)
    /// Отвечает только за создание и инициализацию экземляров ViewModel
    /// </summary>
    public class ViewModelManager
    {
        private readonly ILogic _logic;

        /// <summary>
        /// Инициализирует новый экземпляр менеджера моделей представлений.
        /// </summary>
        /// <param name="logic">Экземпляр бизнес-логики приложения.</param>
        public ViewModelManager(ILogic logic)
        {
            _logic = logic;
        }

        /// <summary>
        /// Создаёт и возвращает новый экземпляр модели представления для работы с телефонами.
        /// </summary>
        /// <returns>Инициализированный объект <see cref="PhoneViewModel"/>.</returns>
        public PhoneViewModel CreatePhoneViewModel()
        {
            return new PhoneViewModel(_logic);
        }
    }
}
