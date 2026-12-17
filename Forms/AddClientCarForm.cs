
using StoManager.Models;
using StoManager.Services;
using System.ComponentModel.DataAnnotations;

namespace StoManager.Forms
{
    public partial class AddClientCarForm : Form
    {
        private readonly AppData _data;

        public AddClientCarForm(AppData data)
        {
            InitializeComponent();
            _data = data;

            btnSave.Click += btnSave_Click;
            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            ApplyDesign();
        }

        private void ApplyDesign()
        {
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9.5F);

            lblTitle.ForeColor = Color.FromArgb(32, 43, 58);

            StyleGroupBox(grpClient);
            StyleGroupBox(grpCar);

            StyleButton(btnSave, Color.FromArgb(55, 130, 210));
            StyleButton(btnCancel, Color.FromArgb(90, 105, 125));

            foreach (TextBox txt in new[]
            {
                txtFullName, txtPhone, txtBrand,
                txtModel, txtPlate, txtVin
            })
            {
                txt.Font = new Font("Segoe UI", 10F);
                txt.BackColor = Color.White;
                txt.ForeColor = Color.FromArgb(40, 50, 65);
                txt.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void StyleGroupBox(GroupBox group)
        {
            group.ForeColor = Color.FromArgb(45, 60, 80);
            group.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        private void StyleButton(Button button, Color color)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string brand = txtBrand.Text.Trim();
            string model = txtModel.Text.Trim();
            string plate = txtPlate.Text.Trim().ToUpperInvariant();
            string vin = txtVin.Text.Trim().ToUpperInvariant();

            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(brand) ||
                string.IsNullOrWhiteSpace(model) ||
                string.IsNullOrWhiteSpace(plate))
            {
                ShowWarning("Заполните все обязательные поля.");
                return;
            }

            // Проверка телефона
            string normalizedPhone = NormalizePhone(phone);

            if (normalizedPhone.Length < 7 ||
                normalizedPhone.Length > 15 ||
                !new PhoneAttribute().IsValid(phone))
            {
                ShowWarning("Введите корректный номер телефона.");
                return;
            }

            // Проверка VIN
            if (!string.IsNullOrWhiteSpace(vin))
            {
                bool invalidVin =
                    vin.Length != 17 ||
                    vin.Any(c =>
                        !((c >= 'A' && c <= 'Z') ||
                          (c >= '0' && c <= '9'))) ||
                    vin.Any(c => "IOQ".Contains(c));

                if (invalidVin)
                {
                    ShowWarning(
                        "VIN должен содержать 17 латинских букв и цифр " +
                        "без символов I, O и Q.");
                    return;
                }
            }

            // Проверка госномера
            bool plateExists = _data.Cars.Any(c =>
                string.Equals(
                    c.LicensePlate.Trim(),
                    plate,
                    StringComparison.OrdinalIgnoreCase));

            if (plateExists)
            {
                ShowWarning(
                    "Автомобиль с таким госномером уже зарегистрирован.");
                return;
            }

            // Проверка VIN
            if (!string.IsNullOrWhiteSpace(vin))
            {
                bool vinExists = _data.Cars.Any(c =>
                    !string.IsNullOrWhiteSpace(c.Vin) &&
                    string.Equals(
                        c.Vin.Trim(),
                        vin,
                        StringComparison.OrdinalIgnoreCase));

                if (vinExists)
                {
                    ShowWarning(
                        "Автомобиль с таким VIN уже зарегистрирован.");
                    return;
                }
            }

            // Поиск существующего клиента по телефону
            Client? existingClient = _data.Clients.FirstOrDefault(c =>
                NormalizePhone(c.Phone) == normalizedPhone);

            Client client;

            if (existingClient != null)
            {
                if (!string.Equals(
                    existingClient.FullName.Trim(),
                    fullName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    DialogResult result = MessageBox.Show(
                        $"Клиент с таким телефоном уже существует:\n\n" +
                        $"ФИО: {existingClient.FullName}\n" +
                        $"Телефон: {existingClient.Phone}\n\n" +
                        "Использовать существующую запись?",
                        "Клиент уже существует",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result != DialogResult.Yes)
                        return;
                }

                client = existingClient;
            }
            else
            {
                client = new Client
                {
                    FullName = fullName,
                    Phone = phone
                };

                _data.Clients.Add(client);
            }

            // Создание автомобиля
            var car = new Car
            {
                ClientId = client.Id,
                Brand = brand,
                Model = model,
                LicensePlate = plate,
                Vin = vin
            };

            _data.Cars.Add(car);

            DialogResult = DialogResult.OK;
            Close();
        }

        private static string NormalizePhone(string phone)
        {
            return new string(
                phone.Where(char.IsDigit).ToArray());
        }

        private static void ShowWarning(string message)
        {
            MessageBox.Show(
                message,
                "Проверка данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}
