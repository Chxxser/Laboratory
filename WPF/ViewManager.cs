using System;
using Presenter;
using WPF.Windows;

namespace WPF
{
    /// <summary>
    /// Менеджер представлений для подхода ViewModelFirst.
    /// </summary>
    public class ViewManager
    {
        private readonly ViewModelManager _viewModelManager;

        /// <summary>
        /// Инициализирует менеджер представлений, создаёт модель представления и открывает главное окно.
        /// </summary>
        /// <param name="viewModelManager">Менеджер моделей представлений.</param>
        public ViewManager(ViewModelManager viewModelManager)
        {
            _viewModelManager = viewModelManager ?? throw new ArgumentNullException(nameof(viewModelManager));

            
            PhoneViewModel vm = _viewModelManager.CreatePhoneViewModel();

            
            PhoneWindow window = new PhoneWindow();
            window.DataContext = vm;
            window.Show();
        }
    }
}
