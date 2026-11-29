using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared
{
    /// <summary>
    /// DTO для передачи данных о телефоне между слоями. Реализует INotifyPropertyChanged.
    /// </summary>
    public class PhoneDto : INotifyPropertyChanged
    {
        /// <summary>
        /// Уникальный идентификатор телефона
        /// </summary>
        public int _id;
        /// <summary>
        /// Бренд телефона
        /// </summary>
        public string _brand = string.Empty;
        /// <summary>
        /// Модель телефона
        /// </summary>
        public string _model = string.Empty;
        /// <summary>
        /// Год выпуска телефона
        /// </summary>
        public int _year;
        /// <summary>
        /// Цвет телефона
        /// </summary>
        public string _color = string.Empty;
        /// <summary>
        /// Объем памяти
        /// </summary>
        public int _memory;
        /// <summary>
        /// Цена телефона
        /// </summary>
        public decimal _price;
        /// <summary>
        /// В наличии ли
        /// </summary>
        public bool _availability;
        /// <summary>
        /// Уникальный идентификатор телефона
        /// </summary>
        public int Id
        {
            get => _id;
            set { if (_id == value) return; _id = value; OnPropertyChanged(); }
        }
        /// <summary>
        /// Бренд телефона
        /// </summary>
        public string Brand
        {
            get => _brand;
            set { if (_brand == value) return; _brand = value; OnPropertyChanged(); }
        }
        /// <summary>
        /// Модель телефона
        /// </summary>
        public string Model
        {
            get => _model;
            set { if (_model == value) return; _model = value; OnPropertyChanged(); }
        }
        /// <summary>
        /// Год выпуска телефона
        /// </summary>
        public int Year
        {
            get => _year;
            set { if (_year == value) return; _year = value; OnPropertyChanged(); }
        }
        /// <summary>
        /// Цвет телефона
        /// </summary>
        public string Color
        {
            get => _color;
            set { if (_color == value) return; _color = value; OnPropertyChanged(); }
        }
        /// <summary>
        /// Объем памяти
        /// </summary>
        public int Memory
        {
            get => _memory;
            set { if (_memory == value) return; _memory = value; OnPropertyChanged(); }
        }
        /// <summary>
        /// Цена телефона
        /// </summary>
        public decimal Price
        {
            get => _price;
            set { if (_price == value) return; _price = value; OnPropertyChanged(); }
        }
        /// <summary>
        /// В наличии ли
        /// </summary>
        public bool Availability
        {
            get => _availability;
            set { if (_availability == value) return; _availability = value; OnPropertyChanged(); }
        }
        /// <summary>
        /// Событие, возникающее при изменении значение любого из свойств
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>
        /// Вызывает событие PropertyChangedEventArgs для указанного свойства
        /// </summary>
        /// <param name="propertyName">Название свойства, которое изменилось</param>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
