
//using StoManager.Forms;
//using StoManager.Models;
//using StoManager.Services;

//namespace StoManager
//{
//    public partial class Form1 : Form
//    {
//        private readonly StorageService _storage = new();
//        private AppData _data = new();

//        private readonly string[] _statuses =
//        {
//            "Принята",
//            "В работе",
//            "Ожидает запчасти",
//            "Готова",
//            "Выдана"
//        };

//        public Form1()
//        {
//            InitializeComponent();

//            ApplyDesign();

//            cmbStatus.Items.AddRange(_statuses);
//            cmbStatus.SelectedIndex = 0;

//            btnAddClientCar.Click += BtnAddClientCar_Click;
//            btnNewOrder.Click += BtnNewOrder_Click;
//            btnChangeStatus.Click += BtnChangeStatus_Click;
//            btnOrderDetails.Click += BtnOrderDetails_Click;
//            btnHistory.Click += BtnHistory_Click;

//            dgvOrders.CellFormatting += DgvOrders_CellFormatting;

//            LoadData();
//        }

//        // Оформление главной формы
//        private void ApplyDesign()
//        {
//            Font = new Font("Segoe UI", 9.5F);
//            BackColor = Color.FromArgb(245, 247, 250);

//            lblTitle.ForeColor = Color.White;
//            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);

//            lblSubtitle.ForeColor = Color.FromArgb(190, 205, 220);
//            lblSubtitle.Font = new Font("Segoe UI", 9F);

//            label1.ForeColor = Color.White;
//            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

//            StyleButton(btnAddClientCar, Color.FromArgb(55, 130, 210));
//            StyleButton(btnNewOrder, Color.FromArgb(55, 130, 210));
//            StyleButton(btnHistory, Color.FromArgb(65, 80, 100));

//            StyleButton(btnChangeStatus, Color.FromArgb(55, 130, 210));
//            StyleButton(btnOrderDetails, Color.FromArgb(65, 80, 100));

//            cmbStatus.Font = new Font("Segoe UI", 10F);
//            cmbStatus.BackColor = Color.White;
//            cmbStatus.ForeColor = Color.FromArgb(40, 50, 65);

//            // Оформление таблицы
//            dgvOrders.EnableHeadersVisualStyles = false;

//            dgvOrders.BackgroundColor = Color.White;
//            dgvOrders.BorderStyle = BorderStyle.None;
//            dgvOrders.GridColor = Color.FromArgb(230, 233, 238);

//            dgvOrders.ColumnHeadersDefaultCellStyle.BackColor =
//                Color.FromArgb(235, 240, 246);

//            dgvOrders.ColumnHeadersDefaultCellStyle.ForeColor =
//                Color.FromArgb(45, 55, 70);

//            dgvOrders.ColumnHeadersDefaultCellStyle.Font =
//                new Font("Segoe UI", 9.5F, FontStyle.Bold);

//            dgvOrders.ColumnHeadersDefaultCellStyle.SelectionBackColor =
//                Color.FromArgb(235, 240, 246);

//            dgvOrders.ColumnHeadersDefaultCellStyle.SelectionForeColor =
//                Color.FromArgb(45, 55, 70);

//            dgvOrders.DefaultCellStyle.BackColor = Color.White;
//            dgvOrders.DefaultCellStyle.ForeColor =
//                Color.FromArgb(45, 55, 70);

//            dgvOrders.DefaultCellStyle.Font =
//                new Font("Segoe UI", 9.5F);

//            dgvOrders.DefaultCellStyle.SelectionBackColor =
//                Color.FromArgb(220, 235, 250);

//            dgvOrders.DefaultCellStyle.SelectionForeColor =
//                Color.FromArgb(30, 45, 65);

//            dgvOrders.AlternatingRowsDefaultCellStyle.BackColor =
//                Color.FromArgb(248, 250, 252);

//            dgvOrders.RowTemplate.Height = 38;
//            dgvOrders.ColumnHeadersHeight = 42;

//            dgvOrders.ColumnHeadersBorderStyle =
//                DataGridViewHeaderBorderStyle.Single;

//            dgvOrders.CellBorderStyle =
//                DataGridViewCellBorderStyle.SingleHorizontal;
//        }

//        private void StyleButton(Button button, Color backColor)
//        {
//            button.FlatStyle = FlatStyle.Flat;
//            button.FlatAppearance.BorderSize = 0;
//            button.BackColor = backColor;
//            button.ForeColor = Color.White;
//            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
//            button.Cursor = Cursors.Hand;
//            button.UseVisualStyleBackColor = false;
//        }

//        private void LoadData()
//        {
//            try
//            {
//                _data = _storage.Load();
//                RefreshGrid();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    ex.Message,
//                    "Ошибка загрузки данных",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);

//                _data = new AppData();
//                RefreshGrid();
//            }
//        }

//        private bool SaveData()
//        {
//            try
//            {
//                _storage.Save(_data);
//                return true;
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    ex.Message,
//                    "Ошибка сохранения",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);

//                return false;
//            }
//        }

//        private void RefreshGrid()
//        {
//            var viewList = _data.Orders
//                .OrderByDescending(o => o.CreatedDate)
//                .Select(o =>
//                {
//                    var car = _data.Cars.FirstOrDefault(c => c.Id == o.CarId);

//                    var client = car != null
//                        ? _data.Clients.FirstOrDefault(cl => cl.Id == car.ClientId)
//                        : null;

//                    return new
//                    {
//                        OrderId = o.Id,
//                        Дата = o.CreatedDate.ToString("dd.MM.yyyy HH:mm"),
//                        Клиент = client?.FullName ?? "Неизвестно",
//                        Телефон = client?.Phone ?? "Неизвестно",
//                        Автомобиль = car?.ToString() ?? "Неизвестно",
//                        Проблема = o.ProblemDescription,
//                        Статус = o.Status,
//                        Итого = o.TotalPrice
//                    };
//                }).ToList();

//            dgvOrders.DataSource = null;
//            dgvOrders.DataSource = viewList;

//            if (dgvOrders.Columns["OrderId"] != null)
//                dgvOrders.Columns["OrderId"].Visible = false;

//            if (dgvOrders.Columns["Дата"] != null)
//                dgvOrders.Columns["Дата"].FillWeight = 90;

//            if (dgvOrders.Columns["Клиент"] != null)
//                dgvOrders.Columns["Клиент"].FillWeight = 105;

//            if (dgvOrders.Columns["Телефон"] != null)
//                dgvOrders.Columns["Телефон"].FillWeight = 95;

//            if (dgvOrders.Columns["Автомобиль"] != null)
//                dgvOrders.Columns["Автомобиль"].FillWeight = 125;

//            if (dgvOrders.Columns["Проблема"] != null)
//                dgvOrders.Columns["Проблема"].FillWeight = 125;

//            if (dgvOrders.Columns["Статус"] != null)
//                dgvOrders.Columns["Статус"].FillWeight = 100;

//            if (dgvOrders.Columns["Итого"] != null)
//            {
//                dgvOrders.Columns["Итого"].FillWeight = 95;
//                dgvOrders.Columns["Итого"].DefaultCellStyle.Format = "N2";
//                dgvOrders.Columns["Итого"].DefaultCellStyle.Alignment =
//                    DataGridViewContentAlignment.MiddleRight;
//            }

//            dgvOrders.ClearSelection();
//        }

//        // Цветовая индикация статусов
//        private void DgvOrders_CellFormatting(
//            object? sender,
//            DataGridViewCellFormattingEventArgs e)
//        {
//            if (dgvOrders.Columns[e.ColumnIndex].Name != "Статус")
//                return;

//            if (e.Value == null)
//                return;

//            string status = e.Value.ToString()!;

//            switch (status)
//            {
//                case "Принята":
//                    e.CellStyle.ForeColor = Color.FromArgb(45, 105, 175);
//                    break;

//                case "В работе":
//                    e.CellStyle.ForeColor = Color.FromArgb(190, 125, 25);
//                    break;

//                case "Ожидает запчасти":
//                    e.CellStyle.ForeColor = Color.FromArgb(190, 100, 35);
//                    break;

//                case "Готова":
//                    e.CellStyle.ForeColor = Color.FromArgb(35, 145, 90);
//                    break;

//                case "Выдана":
//                    e.CellStyle.ForeColor = Color.FromArgb(90, 100, 115);
//                    break;
//            }

//            e.CellStyle.Font = new Font(
//                "Segoe UI",
//                9.5F,
//                FontStyle.Bold);
//        }

//        private RepairOrder? GetSelectedOrder()
//        {
//            if (dgvOrders.CurrentRow == null ||
//                dgvOrders.CurrentRow.Cells["OrderId"].Value == null)
//            {
//                return null;
//            }

//            if (dgvOrders.CurrentRow.Cells["OrderId"].Value is not Guid id)
//                return null;

//            return _data.Orders.FirstOrDefault(o => o.Id == id);
//        }

//        private void BtnAddClientCar_Click(object? sender, EventArgs e)
//        {
//            using var form = new AddClientCarForm(_data);

//            if (form.ShowDialog() == DialogResult.OK)
//            {
//                if (SaveData())
//                    RefreshGrid();
//            }
//        }

//        private void BtnNewOrder_Click(object? sender, EventArgs e)
//        {
//            if (_data.Cars.Count == 0)
//            {
//                MessageBox.Show(
//                    "Сначала добавьте хотя бы одного клиента и автомобиль!",
//                    "Внимание",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);

//                return;
//            }

//            using var form = new CreateOrderForm(_data);

//            if (form.ShowDialog() == DialogResult.OK)
//            {
//                if (SaveData())
//                    RefreshGrid();
//            }
//        }

//        private void BtnChangeStatus_Click(object? sender, EventArgs e)
//        {
//            var order = GetSelectedOrder();

//            if (order == null)
//            {
//                MessageBox.Show(
//                    "Выберите заявку в таблице!",
//                    "Внимание",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);

//                return;
//            }

//            if (cmbStatus.SelectedItem == null)
//                return;

//            string newStatus = cmbStatus.SelectedItem.ToString()!;

//            if (order.Status == newStatus)
//            {
//                MessageBox.Show("У заявки уже установлен этот статус.");
//                return;
//            }

//            string oldStatus = order.Status;
//            order.Status = newStatus;

//            if (SaveData())
//            {
//                RefreshGrid();

//                MessageBox.Show(
//                    $"Статус заявки изменён:\n{oldStatus} → {newStatus}",
//                    "Статус обновлён",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Information);
//            }
//            else
//            {
//                order.Status = oldStatus;
//            }
//        }

//        private void BtnOrderDetails_Click(object? sender, EventArgs e)
//        {
//            var order = GetSelectedOrder();

//            if (order == null)
//            {
//                MessageBox.Show(
//                    "Выберите заявку в таблице!",
//                    "Внимание",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);

//                return;
//            }

//            using var form = new OrderDetailsForm(order);

//            if (form.ShowDialog() == DialogResult.OK)
//            {
//                if (SaveData())
//                    RefreshGrid();
//            }
//        }

//        private void BtnHistory_Click(object? sender, EventArgs e)
//        {
//            var order = GetSelectedOrder();

//            if (order == null)
//            {
//                MessageBox.Show(
//                    "Выберите заявку, чтобы посмотреть историю автомобиля.",
//                    "История обслуживания",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Information);

//                return;
//            }

//            var car = _data.Cars.FirstOrDefault(c => c.Id == order.CarId);

//            if (car == null)
//            {
//                MessageBox.Show("Автомобиль не найден.");
//                return;
//            }

//            var history = _data.Orders
//                .Where(o => o.CarId == car.Id)
//                .OrderByDescending(o => o.CreatedDate)
//                .ToList();

//            string report =
//                $"История обслуживания\n" +
//                $"Автомобиль: {car}\n" +
//                $"Всего обращений: {history.Count}\n\n";

//            foreach (var item in history)
//            {
//                report +=
//                    $"Дата: {item.CreatedDate:dd.MM.yyyy HH:mm}\n" +
//                    $"Статус: {item.Status}\n" +
//                    $"Проблема: {item.ProblemDescription}\n" +
//                    $"Стоимость: {item.TotalPrice:N2} руб.\n" +
//                    "--------------------------------\n";
//            }

//            MessageBox.Show(
//                report,
//                "История автомобиля",
//                MessageBoxButtons.OK,
//                MessageBoxIcon.Information);
//        }
//    }
//}






using StoManager.Forms;
using StoManager.Models;
using StoManager.Services;

namespace StoManager
{
    public partial class Form1 : Form
    {
        private readonly StorageService _storage = new();
        private AppData _data = new();

        private readonly string[] _statuses =
        {
            "Принята",
            "В работе",
            "Ожидает запчасти",
            "Готова",
            "Выдана"
        };

        // Новые элементы поиска и фильтрации
        private TextBox txtSearch = null!;
        private ComboBox cmbFilterStatus = null!;

        public Form1()
        {
            InitializeComponent();

            ApplyDesign();
            CreateSearchControls();

            cmbStatus.Items.AddRange(_statuses);
            cmbStatus.SelectedIndex = 0;

            btnAddClientCar.Click += BtnAddClientCar_Click;
            btnNewOrder.Click += BtnNewOrder_Click;
            btnChangeStatus.Click += BtnChangeStatus_Click;
            btnOrderDetails.Click += BtnOrderDetails_Click;
            btnHistory.Click += BtnHistory_Click;

            dgvOrders.CellFormatting += DgvOrders_CellFormatting;

            LoadData();
        }

        private void ApplyDesign()
        {
            Font = new Font("Segoe UI", 9.5F);
            BackColor = Color.FromArgb(245, 247, 250);

            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);

            lblSubtitle.ForeColor = Color.FromArgb(190, 205, 220);

            label1.ForeColor = Color.White;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            StyleButton(btnAddClientCar, Color.FromArgb(55, 130, 210));
            StyleButton(btnNewOrder, Color.FromArgb(55, 130, 210));
            StyleButton(btnHistory, Color.FromArgb(65, 80, 100));
            StyleButton(btnChangeStatus, Color.FromArgb(55, 130, 210));
            StyleButton(btnOrderDetails, Color.FromArgb(65, 80, 100));

            cmbStatus.Font = new Font("Segoe UI", 10F);

            dgvOrders.EnableHeadersVisualStyles = false;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.BorderStyle = BorderStyle.None;
            dgvOrders.GridColor = Color.FromArgb(230, 233, 238);

            dgvOrders.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(235, 240, 246);

            dgvOrders.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(45, 55, 70);

            dgvOrders.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);

            dgvOrders.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(235, 240, 246);

            dgvOrders.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.FromArgb(45, 55, 70);

            dgvOrders.DefaultCellStyle.BackColor = Color.White;
            dgvOrders.DefaultCellStyle.ForeColor =
                Color.FromArgb(45, 55, 70);

            dgvOrders.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F);

            dgvOrders.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(220, 235, 250);

            dgvOrders.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 45, 65);

            dgvOrders.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvOrders.RowTemplate.Height = 38;
            dgvOrders.ColumnHeadersHeight = 42;

            dgvOrders.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

            dgvOrders.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
        }

        private void StyleButton(Button button, Color backColor)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        // Создаём строку поиска и фильтр
        private void CreateSearchControls()
        {
            panel1.Height = 155;

            var lblSearch = new Label
            {
                Text = "Поиск:",
                Location = new Point(25, 105),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            txtSearch = new TextBox
            {
                Location = new Point(90, 100),
                Size = new Size(420, 27),
                Font = new Font("Segoe UI", 10F),
                PlaceholderText = "ФИО, телефон, госномер, марка, проблема..."
            };

            var lblFilter = new Label
            {
                Text = "Статус:",
                Location = new Point(550, 105),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            cmbFilterStatus = new ComboBox
            {
                Location = new Point(615, 100),
                Size = new Size(220, 27),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F)
            };

            cmbFilterStatus.Items.Add("Все статусы");
            cmbFilterStatus.Items.AddRange(_statuses);
            cmbFilterStatus.SelectedIndex = 0;

            var btnResetSearch = new Button
            {
                Text = "Сбросить",
                Location = new Point(855, 98),
                Size = new Size(120, 32)
            };

            StyleButton(btnResetSearch, Color.FromArgb(65, 80, 100));

            txtSearch.TextChanged += (s, e) => RefreshGrid();
            cmbFilterStatus.SelectedIndexChanged += (s, e) => RefreshGrid();

            btnResetSearch.Click += (s, e) =>
            {
                txtSearch.Clear();
                cmbFilterStatus.SelectedIndex = 0;
            };

            panel1.Controls.Add(lblSearch);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(lblFilter);
            panel1.Controls.Add(cmbFilterStatus);
            panel1.Controls.Add(btnResetSearch);
        }

        private void LoadData()
        {
            try
            {
                _data = _storage.Load();
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка загрузки данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                _data = new AppData();
                RefreshGrid();
            }
        }

        private bool SaveData()
        {
            try
            {
                _storage.Save(_data);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка сохранения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        // Обновление таблицы с учётом поиска и фильтра
        private void RefreshGrid()
        {
            string search = txtSearch?.Text.Trim() ?? "";

            string selectedStatus =
                cmbFilterStatus?.SelectedItem?.ToString() ?? "Все статусы";

            var viewList = _data.Orders
                .OrderByDescending(o => o.CreatedDate)
                .Select(o =>
                {
                    var car = _data.Cars.FirstOrDefault(c => c.Id == o.CarId);

                    var client = car != null
                        ? _data.Clients.FirstOrDefault(
                            cl => cl.Id == car.ClientId)
                        : null;

                    return new
                    {
                        OrderId = o.Id,
                        Дата = o.CreatedDate.ToString("dd.MM.yyyy HH:mm"),
                        Клиент = client?.FullName ?? "Неизвестно",
                        Телефон = client?.Phone ?? "Неизвестно",
                        Автомобиль = car?.ToString() ?? "Неизвестно",
                        Проблема = o.ProblemDescription,
                        Статус = o.Status,
                        Итого = o.TotalPrice
                    };
                })
                .Where(o =>
                    (selectedStatus == "Все статусы" ||
                     o.Статус == selectedStatus) &&
                    (string.IsNullOrWhiteSpace(search) ||
                     o.Клиент.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                     o.Телефон.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                     o.Автомобиль.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                     o.Проблема.Contains(search, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            dgvOrders.DataSource = null;
            dgvOrders.DataSource = viewList;

            if (dgvOrders.Columns["OrderId"] != null)
                dgvOrders.Columns["OrderId"].Visible = false;

            if (dgvOrders.Columns["Дата"] != null)
                dgvOrders.Columns["Дата"].FillWeight = 90;

            if (dgvOrders.Columns["Клиент"] != null)
                dgvOrders.Columns["Клиент"].FillWeight = 105;

            if (dgvOrders.Columns["Телефон"] != null)
                dgvOrders.Columns["Телефон"].FillWeight = 95;

            if (dgvOrders.Columns["Автомобиль"] != null)
                dgvOrders.Columns["Автомобиль"].FillWeight = 125;

            if (dgvOrders.Columns["Проблема"] != null)
                dgvOrders.Columns["Проблема"].FillWeight = 125;

            if (dgvOrders.Columns["Статус"] != null)
                dgvOrders.Columns["Статус"].FillWeight = 100;

            if (dgvOrders.Columns["Итого"] != null)
            {
                dgvOrders.Columns["Итого"].FillWeight = 95;
                dgvOrders.Columns["Итого"].DefaultCellStyle.Format = "N2";
                dgvOrders.Columns["Итого"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }

            dgvOrders.ClearSelection();
        }

        private void DgvOrders_CellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (dgvOrders.Columns[e.ColumnIndex].Name != "Статус" ||
                e.Value == null)
                return;

            switch (e.Value.ToString())
            {
                case "Принята":
                    e.CellStyle.ForeColor = Color.FromArgb(45, 105, 175);
                    break;

                case "В работе":
                    e.CellStyle.ForeColor = Color.FromArgb(190, 125, 25);
                    break;

                case "Ожидает запчасти":
                    e.CellStyle.ForeColor = Color.FromArgb(190, 100, 35);
                    break;

                case "Готова":
                    e.CellStyle.ForeColor = Color.FromArgb(35, 145, 90);
                    break;

                case "Выдана":
                    e.CellStyle.ForeColor = Color.FromArgb(90, 100, 115);
                    break;
            }

            e.CellStyle.Font = new Font(
                "Segoe UI", 9.5F, FontStyle.Bold);
        }

        private RepairOrder? GetSelectedOrder()
        {
            if (dgvOrders.CurrentRow == null ||
                dgvOrders.CurrentRow.Cells["OrderId"].Value is not Guid id)
                return null;

            return _data.Orders.FirstOrDefault(o => o.Id == id);
        }


        private void BtnAddClientCar_Click(object? sender, EventArgs e)
        {
            // Запоминаем состояние до открытия формы
            var clientsBefore = _data.Clients.ToList();
            var carsBefore = _data.Cars.ToList();

            using var form = new AddClientCarForm(_data);

            if (form.ShowDialog() != DialogResult.OK)
                return;

            if (SaveData())
            {
                RefreshGrid();

                MessageBox.Show(
                    "Клиент и автомобиль успешно сохранены!",
                    "JDM GARAGE",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                // Откатываем изменения при ошибке сохранения
                _data.Clients.Clear();
                _data.Clients.AddRange(clientsBefore);

                _data.Cars.Clear();
                _data.Cars.AddRange(carsBefore);

                RefreshGrid();
            }
        }


        private void BtnNewOrder_Click(object? sender, EventArgs e)
        {
            if (_data.Cars.Count == 0)
            {
                MessageBox.Show(
                    "Сначала добавьте хотя бы одного клиента и автомобиль!",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var form = new CreateOrderForm(_data);

            if (form.ShowDialog() == DialogResult.OK)
            {
                if (SaveData())
                    RefreshGrid();
            }
        }

        private void BtnChangeStatus_Click(object? sender, EventArgs e)
        {
            var order = GetSelectedOrder();

            if (order == null)
            {
                MessageBox.Show(
                    "Выберите заявку в таблице!",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (cmbStatus.SelectedItem == null)
                return;

            string newStatus = cmbStatus.SelectedItem.ToString()!;

            if (order.Status == newStatus)
            {
                MessageBox.Show("У заявки уже установлен этот статус.");
                return;
            }

            string oldStatus = order.Status;
            order.Status = newStatus;

            if (SaveData())
            {
                RefreshGrid();

                MessageBox.Show(
                    $"Статус заявки изменён:\n{oldStatus} → {newStatus}",
                    "Статус обновлён",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                order.Status = oldStatus;
            }
        }

        private void BtnOrderDetails_Click(object? sender, EventArgs e)
        {
            var order = GetSelectedOrder();

            if (order == null)
            {
                MessageBox.Show(
                    "Выберите заявку в таблице!",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var form = new OrderDetailsForm(order);

            if (form.ShowDialog() == DialogResult.OK)
            {
                if (SaveData())
                    RefreshGrid();
            }
        }

        private void BtnHistory_Click(object? sender, EventArgs e)
        {
            var order = GetSelectedOrder();

            if (order == null)
            {
                MessageBox.Show(
                    "Выберите заявку, чтобы посмотреть историю автомобиля.",
                    "История обслуживания",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var car = _data.Cars.FirstOrDefault(c => c.Id == order.CarId);

            if (car == null)
            {
                MessageBox.Show("Автомобиль не найден.");
                return;
            }

            var history = _data.Orders
                .Where(o => o.CarId == car.Id)
                .OrderByDescending(o => o.CreatedDate)
                .ToList();

            string report =
                $"История обслуживания\n" +
                $"Автомобиль: {car}\n" +
                $"Всего обращений: {history.Count}\n\n";

            foreach (var item in history)
            {
                report +=
                    $"Дата: {item.CreatedDate:dd.MM.yyyy HH:mm}\n" +
                    $"Статус: {item.Status}\n" +
                    $"Проблема: {item.ProblemDescription}\n" +
                    $"Стоимость: {item.TotalPrice:N2} руб.\n" +
                    "--------------------------------\n";
            }

            MessageBox.Show(
                report,
                "История автомобиля",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
