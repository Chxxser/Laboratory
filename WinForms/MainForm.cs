using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Presenter;
using Shared;

namespace WinForms
{
    /// <summary>
    /// Главная форма приложения WinForms (MVVM через PhoneViewModel)
    /// </summary>
    public class MainForm : Form
    {
        private readonly PhoneViewModel _viewModel;
        /// <summary>
        /// Таблица для отображения телефонов
        /// </summary>
        public DataGridView gridPhones;

        /// <summary>
        /// Кнопка добавления телефона
        /// </summary>
        public Button btnAdd;

        /// <summary>
        /// Кнопка показать/скрыть список
        /// </summary>
        public Button btnToggleView;

        /// <summary>
        /// Кнопка поиска телефона по ID
        /// </summary>
        public Button btnFindById;

        /// <summary>
        /// Кнопка редактирования телефона
        /// </summary>
        public Button btnEdit;

        /// <summary>
        /// Кнопка удаления телефона
        /// </summary>
        public Button btnDelete;

        /// <summary>
        /// Кнопка группировки по памяти
        /// </summary>
        public Button btnGroupMemory;

        /// <summary>
        /// Кнопка топ дорогих телефонов
        /// </summary>
        public Button btnTopExpensive;

        /// <summary>
        /// Заголовок списка телефонов
        /// </summary>
        public Label lblTitle;

        /// <summary>
        /// Счетчик количества телефонов
        /// </summary>
        public Label lblCount;

        /// <summary>
        /// Подсказка для пользователя
        /// </summary>
        public Label lblHint;
        /// <summary>
        /// Конструктор главной формы
        /// </summary>
        public MainForm(PhoneViewModel viewModel)
        {
            _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
            BuildForm();
            BindViewModel();
        }

        /// <summary>
        /// Построение интерфейса формы
        /// </summary>
        public void BuildForm()
        {
            this.Text = "Магазин телефонов 'У АШОТА НА ГОРБУШКЕ' (MVVM)";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            lblTitle = new Label
            {
                Text = "Список телефонов",
                Font = new Font("Arial", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true,
                ForeColor = Color.Black,
                Visible = false
            };

            gridPhones = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(780, 520),
                Font = new Font("Arial", 10),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Visible = false
            };

            lblHint = new Label
            {
                Text = "Нажмите «Показать все», чтобы увидеть список телефонов",
                Font = new Font("Arial", 14, FontStyle.Italic),
                Location = new Point(160, 280),
                Size = new Size(500, 80),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gray
            };

            btnAdd = CreateButton("Добавить", 820, 60);
            btnAdd.Click += BtnAdd_Click;

            btnToggleView = CreateButton("Показать все", 820, 105);
            btnToggleView.Click += BtnToggleView_Click;

            btnFindById = CreateButton("Найти по ID", 820, 150);
            btnFindById.Click += BtnFindById_Click;

            btnEdit = CreateButton("Редактировать", 820, 195);
            btnEdit.Click += BtnEdit_Click;

            btnDelete = CreateButton("Удалить", 820, 240);
            btnDelete.Click += BtnDelete_Click;

            btnGroupMemory = CreateButton("Группировка по памяти", 820, 310);
            btnGroupMemory.Click += BtnGroupMemory_Click;

            btnTopExpensive = CreateButton("Топ дорогих", 820, 355);
            btnTopExpensive.Click += BtnTopExpensive_Click;

            lblCount = new Label
            {
                Text = "",
                Font = new Font("Arial", 10, FontStyle.Italic),
                Location = new Point(20, 590),
                AutoSize = true,
                ForeColor = Color.Gray
            };

            Controls.Add(lblHint);
            Controls.Add(lblTitle);
            Controls.Add(gridPhones);
            Controls.Add(btnAdd);
            Controls.Add(btnToggleView);
            Controls.Add(btnFindById);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnGroupMemory);
            Controls.Add(btnTopExpensive);
            Controls.Add(lblCount);
        }
        /// <summary>
        /// Привязывает таблицу формы к списку телефонов из модели представления и настраивает заголовки столбцов
        /// </summary>
        public void BindViewModel()
        {
            gridPhones.DataSource = _viewModel.Phones;
            gridPhones.DataBindingComplete += (s, e) =>
            {
                if (gridPhones.Columns["Id"] != null) gridPhones.Columns["Id"].HeaderText = "ID";
                if (gridPhones.Columns["Brand"] != null) gridPhones.Columns["Brand"].HeaderText = "Бренд";
                if (gridPhones.Columns["Model"] != null) gridPhones.Columns["Model"].HeaderText = "Модель";
                if (gridPhones.Columns["Year"] != null) gridPhones.Columns["Year"].HeaderText = "Год";
                if (gridPhones.Columns["Color"] != null) gridPhones.Columns["Color"].HeaderText = "Цвет";
                if (gridPhones.Columns["Memory"] != null) gridPhones.Columns["Memory"].HeaderText = "Память (ГБ)";
                if (gridPhones.Columns["Price"] != null) gridPhones.Columns["Price"].HeaderText = "Цена (руб)";
                if (gridPhones.Columns["Availability"] != null) gridPhones.Columns["Availability"].HeaderText = "В наличии";
                UpdateCountLabel();
            };
            _viewModel.Phones.ListChanged += (s, e) => UpdateCountLabel();
        }
        /// <summary>
        /// Обновляет текст метки с общим количеством отображаемых телефонов
        /// </summary>
        public void UpdateCountLabel()
        {
            if (gridPhones.Visible)
                lblCount.Text = $"Всего: {_viewModel.Phones.Count} телефонов";
            else
                lblCount.Text = "";
        }
        /// <summary>
        /// Создаёт и настраивает кнопку меню с единым визуальным оформлением
        /// </summary>
        /// <param name="text">Текст, отображаемый на кнопке</param>
        /// <param name="x">Координата кнопки по горизонтали</param>
        /// <param name="y">Координата кнопки по вертикали</param>
        /// <returns>Настроенный экземпляр элемента управления</returns>
        public Button CreateButton(string text, int x, int y)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(240, 38),
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.Black;
            return btn;
        }
        /// <summary>
        /// Возвращает DTO-объект телефона, выбранного в данный момент в таблице
        /// </summary>
        /// <returns>Выбранный объект или null, если строка не выбрана</returns>
        public PhoneDto GetSelectedDto()
        {
            if (gridPhones.SelectedRows.Count == 0) return null;
            return gridPhones.SelectedRows[0].DataBoundItem as PhoneDto;
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки добавления нового телефона
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события нажатия</param>
        public void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new AddEditForm())
            {
                if (form.ShowDialog() != DialogResult.OK) return;
                _viewModel.NewPhone = new PhoneDto
                {
                    Brand = form.Brand,
                    Model = form.Model,
                    Year = form.Year,
                    Color = form.PhoneColor,
                    Price = form.Price,
                    Memory = form.Memory,
                    Availability = form.Availability
                };
                _viewModel.AddAction = true;
                MessageBox.Show(_viewModel.Message);
            }
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки удаления выбранного телефона с запросом подтверждения
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события нажатия</param>
        public void BtnDelete_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedDto();
            if (selected == null)
            {
                MessageBox.Show("Сначала выберите телефон.");
                return;
            }
            if (MessageBox.Show(
                "Вы действительно хотите удалить телефон?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _viewModel.SelectedPhone = selected;
                _viewModel.DeleteAction = true;
                MessageBox.Show(_viewModel.Message);
            }
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки поиска телефона по введённому идентификатору
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события нажатия</param>
        public void BtnFindById_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox("Введите ID телефона:", "Поиск по ID", "");
            if (int.TryParse(input, out int id))
            {
                _viewModel.SelectedId = id;
                _viewModel.FindAction = true;
                MessageBox.Show(_viewModel.Message);
            }
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки редактирования выбранного в таблице телефона
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события нажатия</param>
        public void BtnEdit_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedDto();
            if (selected == null)
            {
                MessageBox.Show("Сначала выберите телефон.");
                return;
            }
            _viewModel.SelectedPhone = selected;
            _viewModel.EditAction = true;
            using (var form = new AddEditForm(_viewModel.EditPhone))
            {
                if (form.ShowDialog() != DialogResult.OK) return;
                _viewModel.EditPhone.Brand = form.Brand;
                _viewModel.EditPhone.Model = form.Model;
                _viewModel.EditPhone.Year = form.Year;
                _viewModel.EditPhone.Color = form.PhoneColor;
                _viewModel.EditPhone.Price = form.Price;
                _viewModel.EditPhone.Memory = form.Memory;
                _viewModel.EditPhone.Availability = form.Availability;
                _viewModel.SaveEditAction = true;
                MessageBox.Show(_viewModel.Message);
            }
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки группировки телефонов по объёму памяти
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события нажатия</param>
        public void BtnGroupMemory_Click(object sender, EventArgs e)
        {
            _viewModel.GroupAction = true;
            MessageBox.Show(_viewModel.Message);
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки вывода списка самых дорогих телефонов
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события нажатия</param>
        public void BtnTopExpensive_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox("Сколько показать?", "Топ дорогих", "3");
            if (int.TryParse(input, out int count))
            {
                _viewModel.TopCount = count;
                _viewModel.TopAction = true;
                MessageBox.Show(_viewModel.Message);
            }
        }
        /// <summary>
        /// Переключает видимость таблицы со списком телефонов на главной форме
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события нажатия</param>
        public void BtnToggleView_Click(object sender, EventArgs e)
        {
            if (!gridPhones.Visible)
            {
                _viewModel.LoadPhones();
                gridPhones.Visible = true;
                lblTitle.Visible = true;
                lblHint.Visible = false;
                btnToggleView.Text = "Скрыть";
                UpdateCountLabel();
            }
            else
            {
                gridPhones.Visible = false;
                lblTitle.Visible = false;
                lblHint.Visible = true;
                btnToggleView.Text = "Показать все";
                lblCount.Text = "";
            }
        }
    }
}