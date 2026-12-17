
namespace StoManager.Forms
{
    partial class CreateOrderForm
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
            lblCar = new Label();
            cmbCars = new ComboBox();
            lblProblem = new Label();
            txtProblem = new TextBox();
            lblDate = new Label();
            lblStatus = new Label();
            btnCreate = new Button();
            btnCancel = new Button();

            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(25, 20);
            lblTitle.Text = "Создание заказ-наряда";

            // lblCar
            lblCar.AutoSize = true;
            lblCar.Location = new Point(30, 85);
            lblCar.Text = "Автомобиль:";

            // cmbCars
            cmbCars.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCars.FormattingEnabled = true;
            cmbCars.Location = new Point(30, 110);
            cmbCars.Size = new Size(590, 28);
            cmbCars.Font = new Font("Segoe UI", 10F);

            // lblProblem
            lblProblem.AutoSize = true;
            lblProblem.Location = new Point(30, 165);
            lblProblem.Text = "Описание неисправности:";

            // txtProblem
            txtProblem.Location = new Point(30, 190);
            txtProblem.Size = new Size(590, 115);
            txtProblem.Multiline = true;
            txtProblem.ScrollBars = ScrollBars.Vertical;
            txtProblem.MaxLength = 1000;
            txtProblem.Font = new Font("Segoe UI", 10F);
            txtProblem.PlaceholderText = "Опишите проблему автомобиля...";

            // lblDate
            lblDate.AutoSize = true;
            lblDate.Location = new Point(30, 325);
            lblDate.Text = "Дата создания:";

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(30, 350);
            lblStatus.Text = "Начальный статус: Принята";
            lblStatus.ForeColor = Color.DarkGreen;

            // btnCreate
            btnCreate.Location = new Point(290, 395);
            btnCreate.Size = new Size(160, 40);
            btnCreate.Text = "Создать заявку";
            btnCreate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCreate.UseVisualStyleBackColor = true;

            // btnCancel
            btnCancel.Location = new Point(460, 395);
            btnCancel.Size = new Size(160, 40);
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;

            // CreateOrderForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(660, 465);
            Controls.Add(lblTitle);
            Controls.Add(lblCar);
            Controls.Add(cmbCars);
            Controls.Add(lblProblem);
            Controls.Add(txtProblem);
            Controls.Add(lblDate);
            Controls.Add(lblStatus);
            Controls.Add(btnCreate);
            Controls.Add(btnCancel);

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Создание заявки на ремонт";

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblCar;
        private ComboBox cmbCars;
        private Label lblProblem;
        private TextBox txtProblem;
        private Label lblDate;
        private Label lblStatus;
        private Button btnCreate;
        private Button btnCancel;
    }
}
