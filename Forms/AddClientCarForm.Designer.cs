
namespace StoManager.Forms
{
    partial class AddClientCarForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            grpClient = new GroupBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();

            grpCar = new GroupBox();
            lblBrand = new Label();
            txtBrand = new TextBox();
            lblModel = new Label();
            txtModel = new TextBox();
            lblPlate = new Label();
            txtPlate = new TextBox();
            lblVin = new Label();
            txtVin = new TextBox();

            btnSave = new Button();
            btnCancel = new Button();

            grpClient.SuspendLayout();
            grpCar.SuspendLayout();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(25, 18);
            lblTitle.Text = "Регистрация клиента и автомобиля";

            // grpClient
            grpClient.Controls.Add(lblFullName);
            grpClient.Controls.Add(txtFullName);
            grpClient.Controls.Add(lblPhone);
            grpClient.Controls.Add(txtPhone);
            grpClient.Location = new Point(25, 70);
            grpClient.Size = new Size(490, 135);
            grpClient.Text = "Данные владельца";

            // lblFullName
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(20, 30);
            lblFullName.Text = "ФИО владельца *";

            // txtFullName
            txtFullName.Location = new Point(20, 55);
            txtFullName.Size = new Size(445, 27);
            txtFullName.MaxLength = 100;

            // lblPhone
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(20, 88);
            lblPhone.Text = "Телефон *";

            // txtPhone
            txtPhone.Location = new Point(120, 84);
            txtPhone.Size = new Size(345, 27);
            txtPhone.MaxLength = 30;

            // grpCar
            grpCar.Controls.Add(lblBrand);
            grpCar.Controls.Add(txtBrand);
            grpCar.Controls.Add(lblModel);
            grpCar.Controls.Add(txtModel);
            grpCar.Controls.Add(lblPlate);
            grpCar.Controls.Add(txtPlate);
            grpCar.Controls.Add(lblVin);
            grpCar.Controls.Add(txtVin);
            grpCar.Location = new Point(25, 220);
            grpCar.Size = new Size(490, 230);
            grpCar.Text = "Данные автомобиля";

            // lblBrand
            lblBrand.AutoSize = true;
            lblBrand.Location = new Point(20, 30);
            lblBrand.Text = "Марка *";

            // txtBrand
            txtBrand.Location = new Point(20, 55);
            txtBrand.Size = new Size(210, 27);
            txtBrand.MaxLength = 50;

            // lblModel
            lblModel.AutoSize = true;
            lblModel.Location = new Point(250, 30);
            lblModel.Text = "Модель *";

            // txtModel
            txtModel.Location = new Point(250, 55);
            txtModel.Size = new Size(215, 27);
            txtModel.MaxLength = 50;

            // lblPlate
            lblPlate.AutoSize = true;
            lblPlate.Location = new Point(20, 100);
            lblPlate.Text = "Государственный номер *";

            // txtPlate
            txtPlate.Location = new Point(20, 125);
            txtPlate.Size = new Size(445, 27);
            txtPlate.MaxLength = 15;

            // lblVin
            lblVin.AutoSize = true;
            lblVin.Location = new Point(20, 170);
            lblVin.Text = "VIN (необязательно)";

            // txtVin
            txtVin.Location = new Point(20, 195);
            txtVin.Size = new Size(445, 27);
            txtVin.MaxLength = 17;

            // btnSave
            btnSave.Location = new Point(190, 470);
            btnSave.Size = new Size(155, 40);
            btnSave.Text = "Сохранить";
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.UseVisualStyleBackColor = true;

            // btnCancel
            btnCancel.Location = new Point(360, 470);
            btnCancel.Size = new Size(155, 40);
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;

            // AddClientCarForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 535);
            Controls.Add(lblTitle);
            Controls.Add(grpClient);
            Controls.Add(grpCar);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Регистрация клиента и автомобиля";

            grpClient.ResumeLayout(false);
            grpClient.PerformLayout();
            grpCar.ResumeLayout(false);
            grpCar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;

        private GroupBox grpClient;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPhone;
        private TextBox txtPhone;

        private GroupBox grpCar;
        private Label lblBrand;
        private TextBox txtBrand;
        private Label lblModel;
        private TextBox txtModel;
        private Label lblPlate;
        private TextBox txtPlate;
        private Label lblVin;
        private TextBox txtVin;

        private Button btnSave;
        private Button btnCancel;
    }
}
