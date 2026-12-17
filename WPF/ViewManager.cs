using System;
using System.Collections.Generic;
using Presenter;
using WPF.Windows;

namespace WPF
{
    /// <summary>
    /// Менеджер представлений для подхода ViewModel First (согласно схеме лекции).
    /// Управляет несколькими окнами и связывает их с ViewModel по событиям от ViewModelManager.
    /// </summary>
    public class ViewManager
    {
        private readonly ViewModelManager _vmManager;

        /// <summary>
        /// Словарь сопоставления активных моделей представлений и их окон (V_VM_Comparator из лекции).
        /// </summary>
        private readonly Dictionary<ViewModel, View> _vVmComparator = new Dictionary<ViewModel, View>();

        /// <summary>
        /// Инициализирует менеджер представлений и подписывается на события создания ViewModel.
        /// </summary>
        /// <param name="vmManager">Менеджер моделей представлений.</param>
        public ViewManager(ViewModelManager vmManager)
        {
            _vmManager = vmManager ?? throw new ArgumentNullException(nameof(vmManager));

            _vmManager.PhoneViewModelCreated += OnPhoneViewModelCreated;
            _vmManager.AddEditPhoneViewModelCreated += OnAddEditPhoneViewModelCreated;
        }

        /// <summary>
        /// Создаёт и отображает главное окно списка телефонов.
        /// </summary>
        /// <param name="viewModel">Созданная модель представления телефонов.</param>
        private void OnPhoneViewModelCreated(PhoneViewModel viewModel)
        {
            viewModel.OpenAddEditRequested += phoneDto => _vmManager.CreateAddEditPhoneViewModel(phoneDto);

            PhoneWindow view = new PhoneWindow();
            RegisterAndShow(viewModel, view);
        }

        /// <summary>
        /// Создаёт и отображает окно добавления или редактирования телефона.
        /// </summary>
        /// <param name="viewModel">Созданная модель представления окна добавления/редактирования.</param>
        private void OnAddEditPhoneViewModelCreated(AddEditPhoneViewModel viewModel)
        {
            AddEditPhoneWindow view = new AddEditPhoneWindow();
            viewModel.RequestClose += () => view.Close();
            RegisterAndShow(viewModel, view);
        }

        /// <summary>
        /// Назначает DataContext, сохраняет пару ViewModel-View в словарь и открывает окно.
        /// </summary>
        /// <param name="viewModel">Экземпляр модели представления.</param>
        /// <param name="view">Экземпляр окна.</param>
        private void RegisterAndShow(ViewModel viewModel, View view)
        {
            view.DataContext = viewModel;
            _vVmComparator[viewModel] = view;
            view.Closed += (s, e) => _vVmComparator.Remove(viewModel);
            view.Show();
        }
    }
}
