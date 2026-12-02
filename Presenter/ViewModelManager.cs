using Logic;
using WPF;
using WPF.Windows;

namespace Presenter
{
    /// <summary>
    /// Создаёт экземпляры ViewModel и передаёт их в ViewManager для отображения
    /// </summary>
    public class ViewModelManager
    {
        private readonly ILogic _logic;
        private readonly ViewManager _viewManager;
        /// <summary>
        /// Инициализирует новый экземпляр менеджера ViewModel
        /// </summary>
        /// <param name="logic">Экземпляр бизнес-логики</param>
        public ViewModelManager(ILogic logic)
        {
            _logic = logic;
            _viewManager = new ViewManager();
            _viewManager.Register<PhoneViewModel, PhoneWindow>(() => new PhoneWindow());
        }
        /// <summary>
        /// Создаёт и возвращает новый экземпляр модели представления для работы с телефонами
        /// </summary>
        /// <returns>Инициализированный объект</returns>
        public PhoneViewModel CreatePhoneViewModel()
        {
            return new PhoneViewModel(_logic);
        }
        /// <summary>
        /// Создаёт модель представления телефонов и открывает соответствующее ей окно через менеджер представлений
        /// </summary>
        public void ShowPhones()
        {
            PhoneViewModel viewModel = CreatePhoneViewModel();
            _viewManager.Show(viewModel);
        }
    }
}
