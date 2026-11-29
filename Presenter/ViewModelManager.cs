using Logic;
using View.Managers;

namespace Presenter
{
    /// <summary>
    /// Менеджер ViewModel. Запускает WPF через ViewModel First.
    /// </summary>
    public class ViewModelManager
    {
        /// <summary>
        /// Бизнес-логика
        /// </summary>
        public readonly ILogic _logic;
        /// <summary>
        /// Менеджер View для создания и показа окон
        /// </summary>
        public readonly ViewManager _viewManager;
        /// <summary>
        /// Конструктор: сохраняет логику и создаёт ViewManager
        /// </summary>
        /// <param name="logic">Бизнес-логика</param>
        public ViewModelManager(ILogic logic)
        {
            _logic = logic;
            _viewManager = new ViewManager();
        }
        /// <summary>
        /// Создаёт PhoneViewModel и открывает PhoneWindow (ViewModel First)
        /// </summary>
        public void ShowPhones()
        {
            PhoneViewModel viewModel = new PhoneViewModel(_logic);
            _viewManager.Show<View.PhoneWindow, PhoneViewModel>(viewModel);
        }
    }
}