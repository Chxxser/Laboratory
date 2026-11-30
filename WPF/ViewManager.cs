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
        public void Show<TView, TViewModel>(TViewModel viewModel)
            where TView : global::WPF.View, new()
        {
            TView view = new TView();
            view.DataContext = viewModel;
            view.Show();
        }
    }
}

