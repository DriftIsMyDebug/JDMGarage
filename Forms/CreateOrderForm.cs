
using StoManager.Models;
using StoManager.Services;

namespace StoManager.Forms
{
    public partial class CreateOrderForm : Form
    {
        private readonly AppData _data;

        public CreateOrderForm(AppData data)
        {
            InitializeComponent();

            _data = data;

            cmbCars.DataSource = _data.Cars.ToList();
            cmbCars.Format += CmbCars_Format;

            lblDate.Text = $"Дата создания: {DateTime.Now:dd.MM.yyyy HH:mm}";

            btnCreate.Click += BtnCreate_Click;
            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            AcceptButton = btnCreate;
            CancelButton = btnCancel;
            StartPosition = FormStartPosition.CenterParent;
        }

        private void CmbCars_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Car car)
            {
                var client = _data.Clients.FirstOrDefault(
                    c => c.Id == car.ClientId);

                string owner = client?.FullName ?? "Владелец неизвестен";

                e.Value = $"{car.Brand} {car.Model} | {car.LicensePlate} | {owner}";
            }
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            if (cmbCars.SelectedItem is not Car selectedCar)
            {
                MessageBox.Show(
                    "Выберите автомобиль!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string problem = txtProblem.Text.Trim();

            if (string.IsNullOrWhiteSpace(problem))
            {
                MessageBox.Show(
                    "Опишите причину обращения или неисправность!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtProblem.Focus();
                return;
            }

            var order = new RepairOrder
            {
                Id = Guid.NewGuid(),
                CarId = selectedCar.Id,
                ProblemDescription = problem,
                Status = "Принята",
                CreatedDate = DateTime.Now
            };

            _data.Orders.Add(order);

            MessageBox.Show(
                "Заявка успешно создана!",
                "Успех",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
