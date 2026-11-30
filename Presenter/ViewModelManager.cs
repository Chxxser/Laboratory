
using Logic;
using WPF;

namespace Presenter
{
    /// <summary>
    /// Менеджер ViewModel.
    /// Создаёт ViewModel и передаёт её в ViewManager.
    /// </summary>
    public class ViewModelManager
    {
        private readonly ILogic _logic;
        private readonly ViewManager _viewManager;

        public ViewModelManager(ILogic logic)
        {
            _logic = logic;
            _viewManager = new ViewManager();
        }

        public void ShowPhones()
        {
            PhoneViewModel viewModel = new PhoneViewModel(_logic);

            _viewManager.Show<WPF.Windows.PhoneWindow, PhoneViewModel>(
                viewModel);
        }
    }
}
