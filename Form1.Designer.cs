
namespace StoManager
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panel1 = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            btnHistory = new Button();
            btnNewOrder = new Button();
            btnAddClientCar = new Button();

            panel2 = new Panel();
            label1 = new Label();
            btnOrderDetails = new Button();
            btnChangeStatus = new Button();
            cmbStatus = new ComboBox();

            dgvOrders = new DataGridView();

            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();

            // panel1
            panel1.BackColor = Color.FromArgb(32, 43, 58);
            panel1.Controls.Add(lblSubtitle);
            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(btnHistory);
            panel1.Controls.Add(btnNewOrder);
            panel1.Controls.Add(btnAddClientCar);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1100, 115);
            panel1.TabIndex = 0;

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(24, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(200, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "JDM GARAGE";

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.LightGray;
            lblSubtitle.Location = new Point(27, 47);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(240, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Система управления автосервисом";

            // btnAddClientCar
            btnAddClientCar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddClientCar.Location = new Point(390, 35);
            btnAddClientCar.Name = "btnAddClientCar";
            btnAddClientCar.Size = new Size(205, 42);
            btnAddClientCar.TabIndex = 2;
            btnAddClientCar.Text = "Добавить клиента / авто";
            btnAddClientCar.UseVisualStyleBackColor = true;

            // btnNewOrder
            btnNewOrder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNewOrder.Location = new Point(615, 35);
            btnNewOrder.Name = "btnNewOrder";
            btnNewOrder.Size = new Size(180, 42);
            btnNewOrder.TabIndex = 3;
            btnNewOrder.Text = "Создать заявку";
            btnNewOrder.UseVisualStyleBackColor = true;

            // btnHistory
            btnHistory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHistory.Location = new Point(815, 35);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(250, 42);
            btnHistory.TabIndex = 4;
            btnHistory.Text = "История автомобиля";
            btnHistory.UseVisualStyleBackColor = true;

            // panel2
            panel2.BackColor = Color.FromArgb(32, 43, 58);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(btnOrderDetails);
            panel2.Controls.Add(btnChangeStatus);
            panel2.Controls.Add(cmbStatus);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 515);
            panel2.Name = "panel2";
            panel2.Size = new Size(1100, 85);
            panel2.TabIndex = 1;

            // label1
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(25, 12);
            label1.Name = "label1";
            label1.Size = new Size(135, 15);
            label1.TabIndex = 0;
            label1.Text = "Новый статус заявки:";

            // cmbStatus
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 10F);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(25, 38);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(200, 25);
            cmbStatus.TabIndex = 1;

            // btnChangeStatus
            btnChangeStatus.Location = new Point(245, 34);
            btnChangeStatus.Name = "btnChangeStatus";
            btnChangeStatus.Size = new Size(185, 35);
            btnChangeStatus.TabIndex = 2;
            btnChangeStatus.Text = "Изменить статус";
            btnChangeStatus.UseVisualStyleBackColor = true;

            // btnOrderDetails
            btnOrderDetails.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOrderDetails.Location = new Point(850, 34);
            btnOrderDetails.Name = "btnOrderDetails";
            btnOrderDetails.Size = new Size(215, 35);
            btnOrderDetails.TabIndex = 3;
            btnOrderDetails.Text = "Работы и запчасти";
            btnOrderDetails.UseVisualStyleBackColor = true;

            // dgvOrders
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.BorderStyle = BorderStyle.None;
            dgvOrders.ColumnHeadersHeight = 42;
            dgvOrders.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.Location = new Point(0, 115);
            dgvOrders.MultiSelect = false;
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvOrders.Size = new Size(1100, 400);
            dgvOrders.TabIndex = 2;

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);

            ClientSize = new Size(1100, 600);
            MinimumSize = new Size(950, 500);

            Controls.Add(dgvOrders);
            Controls.Add(panel2);
            Controls.Add(panel1);

            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "JDM Garage";

            panel1.ResumeLayout(false);
            panel1.PerformLayout();

            panel2.ResumeLayout(false);
            panel2.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();

            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnHistory;
        private Button btnNewOrder;
        private Button btnAddClientCar;
        private Panel panel2;
        private DataGridView dgvOrders;
        private Button btnOrderDetails;
        private Button btnChangeStatus;
        private ComboBox cmbStatus;
        private Label label1;
        private Label lblTitle;
        private Label lblSubtitle;
    }
}
