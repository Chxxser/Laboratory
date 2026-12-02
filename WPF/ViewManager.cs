using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace WPF
{
    /// <summary>
    /// Менеджер представлений для ViewModelFirst.
    /// </summary>
    public class ViewManager
    {
        private readonly Dictionary<Type, Func<View>> _viewFactories = new Dictionary<Type, Func<View>>();
        /// <summary>
        /// Регистрирует создания представления для указанного типа модели представления
        /// </summary>
        /// <typeparam name="TViewModel">Тип модели представления</typeparam>
        /// <typeparam name="TView">Тип представления</typeparam>
        /// <param name="factory">Новый экземпляр представления</param>
        public void Register<TViewModel, TView>(Func<TView> factory)
            where TView : View
        {
            _viewFactories[typeof(TViewModel)] = factory;
        }
        /// <summary>
        /// Создаёт представление для переданной модели представления
        /// </summary>
        /// <typeparam name="TViewModel">Тип передаваемой модели представления.</typeparam>
        /// <param name="viewModel">Экземпляр модели представления для привязки к окну.</param>
        public void Show<TViewModel>(TViewModel viewModel)
        {
            if (_viewFactories.TryGetValue(typeof(TViewModel), out Func<View> factory))
            {
                View view = factory();
                view.DataContext = viewModel;
                view.Show();
            }
            else
            {
                throw new InvalidOperationException($"Не зарегистрировано представление для {typeof(TViewModel).Name}");
            }
        }
    }
}

