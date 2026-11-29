using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Presenter
{
    /// <summary>
    /// Базовый ViewModel. Реализует INotifyPropertyChanged.
    /// </summary>
    public abstract class ViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Событие, возникающее при изменении значения любого свойства ViewModel
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>
        /// Вызывает событие PropertyChangedEventArgs для указанного свойства
        /// </summary>
        /// <param name="propertyName">Название изменившегося свойства</param>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        /// <summary>
        /// Присваивает значение полю и вызывает PropertyChanged, если значение изменилось
        /// </summary>
        /// <typeparam name="T">Тип значения свойства</typeparam>
        /// <param name="field">Поле, хранящее значение свойства</param>
        /// <param name="value">Новое значение</param>
        /// <param name="propertyName">Название свойства</param>
        protected void SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return;
            field = value;
            OnPropertyChanged(propertyName);
        }
    }
}
