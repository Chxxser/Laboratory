using Logic;
using WPF;
using WPF.Windows;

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
            _viewManager.Register<PhoneViewModel, PhoneWindow>(() => new PhoneWindow());
        }

        public PhoneViewModel CreatePhoneViewModel()
        {
            return new PhoneViewModel(_logic);
        }

        public void ShowPhones()
        {
            PhoneViewModel viewModel = CreatePhoneViewModel();
            _viewManager.Show(viewModel);
        }
    }
}
