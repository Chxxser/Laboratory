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

        public void Register<TViewModel, TView>(Func<TView> factory)
            where TView : View
        {
            _viewFactories[typeof(TViewModel)] = factory;
        }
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

