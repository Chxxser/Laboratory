using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Windows.Input;
using Logic;
using Model;
using Shared;

namespace Presenter
{
    public class PhoneViewModel : ViewModel
    {
        private readonly ILogic _logic;
        private BindingList<PhoneDto> _phones = new();
        private PhoneDto? _selectedPhone;

        public PhoneViewModel(ILogic logic)
        {
            _logic = logic;
            LoadPhones();
        }

        /// <summary>
        /// Список телефонов для Binding в WPF.
        /// </summary>
        public BindingList<PhoneDto> Phones
        {
            get => _phones;
            set => SetProperty(ref _phones, value);
        }

        /// <summary>
        /// Выбранный телефон.
        /// </summary>
        public PhoneDto? SelectedPhone
        {
            get => _selectedPhone;
            set => SetProperty(ref _selectedPhone, value);
        }

        /// <summary>
        /// Загружает данные из Logic в DTO.
        /// </summary>
        public void LoadPhones()
        {
            var phones = _logic.AllPhone();
            Phones = new BindingList<PhoneDto>(phones.Select(ToDto).ToList());
        }

        /// <summary>
        /// Синхронизирует DTO с доменной моделью (пункт 6).
        /// </summary>
        public void SavePhone(PhoneDto dto)
        {
            var phone = _logic.PhoneId(dto.Id);
            if (phone == null)
            {
                _logic.AddPhone(dto.Brand, dto.Model, dto.Year, dto.Color, dto.Price, dto.Memory, dto.Availability);
            }
            else
            {
                _logic.UpdatePhone(dto.Id, dto.Brand, dto.Model, dto.Year, dto.Color, dto.Price, dto.Memory, dto.Availability);
            }
            LoadPhones();
        }

        /// <summary>
        /// Удаляет телефон.
        /// </summary>
        public void DeletePhone(int id)
        {
            _logic.DeletePhone(id);
            LoadPhones();
        }

        /// <summary>
        /// Конвертация Phone в PhoneDto.
        /// </summary>
        private static PhoneDto ToDto(Phone phone)
        {
            return new PhoneDto
            {
                Id = phone.Id,
                Brand = phone.Brand,
                Model = phone.Model,
                Year = phone.Year,
                Color = phone.Color,
                Memory = phone.Memory,
                Price = phone.Price,
                Availability = phone.Availability
            };
        }
    }
}
