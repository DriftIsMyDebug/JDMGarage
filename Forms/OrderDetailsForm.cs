using StoManager.Models;

namespace StoManager.Forms
{
    public partial class OrderDetailsForm : Form
    {
        private readonly RepairOrder _order;
        private readonly RepairOrder _workingOrder;

        private List<(string Type, OrderItem Item)> _displayItems = new();

        public OrderDetailsForm(RepairOrder order)
        {
            InitializeComponent();

            _order = order;

            // Создаём отдельную копию заказа.
            // До нажатия «Сохранить» оригинальный заказ не меняется.
            _workingOrder = new RepairOrder
            {
                Id = order.Id,
                CarId = order.CarId,
                CreatedDate = order.CreatedDate,
                Status = order.Status,
                ProblemDescription = order.ProblemDescription,

                Works = order.Works.Select(CopyItem).ToList(),
                Parts = order.Parts.Select(CopyItem).ToList()
            };

            cmbType.Items.AddRange(new object[]
            {
                "Работа",
                "Запчасть"
            });

            cmbType.SelectedIndex = 0;

            btnAddItem.Click += BtnAddItem_Click;
            btnEditItem.Click += BtnEditItem_Click;
            btnDeleteItem.Click += BtnDeleteItem_Click;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;

            dgvItems.CellClick += DgvItems_CellClick;

            StartPosition = FormStartPosition.CenterParent;
            AcceptButton = btnAddItem;
            CancelButton = btnCancel;

            ApplyDesign();
            RefreshDetails();
        }

        private OrderItem CopyItem(OrderItem item)
        {
            return new OrderItem
            {
                Name = item.Name,
                Price = item.Price,
                Quantity = item.Quantity
            };
        }

        private void ApplyDesign()
        {
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9F);

            Color darkColor = Color.FromArgb(32, 43, 58);
            Color accentColor = Color.FromArgb(55, 130, 210);

            foreach (var button in new[]
            {
                btnAddItem,
                btnEditItem,
                btnDeleteItem,
                btnSave,
                btnCancel
            })
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.Cursor = Cursors.Hand;
                button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }

            btnAddItem.BackColor = accentColor;
            btnAddItem.ForeColor = Color.White;

            btnEditItem.BackColor = darkColor;
            btnEditItem.ForeColor = Color.White;

            btnDeleteItem.BackColor = Color.FromArgb(190, 65, 65);
            btnDeleteItem.ForeColor = Color.White;

            btnSave.BackColor = accentColor;
            btnSave.ForeColor = Color.White;

            btnCancel.BackColor = Color.FromArgb(225, 229, 235);
            btnCancel.ForeColor = darkColor;

            dgvItems.BackgroundColor = Color.White;
            dgvItems.BorderStyle = BorderStyle.None;
            dgvItems.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvItems.GridColor = Color.FromArgb(230, 233, 238);
            dgvItems.EnableHeadersVisualStyles = false;

            dgvItems.ColumnHeadersDefaultCellStyle.BackColor = darkColor;
            dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvItems.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvItems.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvItems.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(220, 235, 250);
            dgvItems.DefaultCellStyle.SelectionForeColor = darkColor;

            dgvItems.RowTemplate.Height = 30;

            lblTotal.ForeColor = darkColor;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        }

        private void DgvItems_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            var selected = GetSelectedItem();

            if (selected == null)
                return;

            cmbType.SelectedItem = selected.Value.Type;
            txtItemName.Text = selected.Value.Item.Name;

            numPrice.Value = Math.Min(
                numPrice.Maximum,
                Math.Max(numPrice.Minimum, selected.Value.Item.Price));

            numQty.Value = Math.Min(
                numQty.Maximum,
                Math.Max(numQty.Minimum, selected.Value.Item.Quantity));
        }

        private (string Type, OrderItem Item)? GetSelectedItem()
        {
            if (dgvItems.CurrentRow == null)
                return null;

            int index = dgvItems.CurrentRow.Index;

            if (index < 0 || index >= _displayItems.Count)
                return null;

            return _displayItems[index];
        }

        private void BtnAddItem_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            var item = new OrderItem
            {
                Name = txtItemName.Text.Trim(),
                Price = numPrice.Value,
                Quantity = (int)numQty.Value
            };

            string type = cmbType.SelectedItem?.ToString() ?? "Работа";

            if (type == "Работа")
                _workingOrder.Works.Add(item);
            else
                _workingOrder.Parts.Add(item);

            ClearInputs();
            RefreshDetails();
        }

        private void BtnEditItem_Click(object? sender, EventArgs e)
        {
            var selected = GetSelectedItem();

            if (selected == null)
            {
                MessageBox.Show(
                    "Выберите строку в таблице, которую хотите изменить!",
                    "Подсказка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!ValidateInputs())
                return;

            string newType = cmbType.SelectedItem?.ToString() ?? "Работа";
            var item = selected.Value.Item;

            item.Name = txtItemName.Text.Trim();
            item.Price = numPrice.Value;
            item.Quantity = (int)numQty.Value;

            if (selected.Value.Type != newType)
            {
                if (selected.Value.Type == "Работа")
                    _workingOrder.Works.Remove(item);
                else
                    _workingOrder.Parts.Remove(item);

                if (newType == "Работа")
                    _workingOrder.Works.Add(item);
                else
                    _workingOrder.Parts.Add(item);
            }

            ClearInputs();
            RefreshDetails();
        }

        private void BtnDeleteItem_Click(object? sender, EventArgs e)
        {
            var selected = GetSelectedItem();

            if (selected == null)
            {
                MessageBox.Show(
                    "Выберите строку для удаления!",
                    "Подсказка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var result = MessageBox.Show(
                "Удалить выбранную позицию из заказа?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            if (selected.Value.Type == "Работа")
                _workingOrder.Works.Remove(selected.Value.Item);
            else
                _workingOrder.Parts.Remove(selected.Value.Item);

            ClearInputs();
            RefreshDetails();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            // Переносим изменения в исходный заказ только при сохранении.
            _order.Works = _workingOrder.Works.Select(CopyItem).ToList();
            _order.Parts = _workingOrder.Parts.Select(CopyItem).ToList();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                MessageBox.Show(
                    "Введите название работы или запчасти!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtItemName.Focus();
                return false;
            }

            if (numPrice.Value <= 0)
            {
                MessageBox.Show(
                    "Укажите цену больше нуля!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                numPrice.Focus();
                return false;
            }

            if (numQty.Value < 1)
            {
                MessageBox.Show(
                    "Количество должно быть не меньше 1!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                numQty.Focus();
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            txtItemName.Clear();
            numPrice.Value = 0;
            numQty.Value = 1;
            cmbType.SelectedIndex = 0;
            dgvItems.ClearSelection();
        }

        private void RefreshDetails()
        {
            _displayItems = new List<(string Type, OrderItem Item)>();

            foreach (var work in _workingOrder.Works)
                _displayItems.Add(("Работа", work));

            foreach (var part in _workingOrder.Parts)
                _displayItems.Add(("Запчасть", part));

            dgvItems.DataSource = _displayItems.Select(x => new
            {
                Тип = x.Type,
                Наименование = x.Item.Name,
                Цена = x.Item.Price,
                Количество = x.Item.Quantity,
                Сумма = x.Item.Total
            }).ToList();

            lblTotal.Text = $"Итого: {_workingOrder.TotalPrice:N2} руб.";

            dgvItems.ClearSelection();
        }
    }
}