namespace StoManager.Forms
{
    partial class OrderDetailsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            cmbType = new ComboBox();
            txtItemName = new TextBox();
            numPrice = new NumericUpDown();
            numQty = new NumericUpDown();
            btnAddItem = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dgvItems = new DataGridView();
            lblTotal = new Label();
            btnEditItem = new Button();
            btnDeleteItem = new Button();
            btnSave = new Button();
            btnCancel = new Button();

            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();

            SuspendLayout();

            // cmbType
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.FormattingEnabled = true;
            cmbType.Location = new Point(20, 28);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(140, 23);
            cmbType.TabIndex = 0;

            // txtItemName
            txtItemName.Location = new Point(180, 28);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(190, 23);
            txtItemName.TabIndex = 1;

            // numPrice
            numPrice.DecimalPlaces = 2;
            numPrice.Location = new Point(390, 28);
            numPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(120, 23);
            numPrice.TabIndex = 2;

            // numQty
            numQty.Location = new Point(530, 28);
            numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQty.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numQty.Name = "numQty";
            numQty.Size = new Size(100, 23);
            numQty.TabIndex = 3;
            numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // btnAddItem
            btnAddItem.Location = new Point(650, 27);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(140, 25);
            btnAddItem.TabIndex = 4;
            btnAddItem.Text = "Добавить";
            btnAddItem.UseVisualStyleBackColor = true;

            // label1
            label1.AutoSize = true;
            label1.Location = new Point(20, 8);
            label1.Name = "label1";
            label1.Size = new Size(130, 15);
            label1.TabIndex = 5;
            label1.Text = "Тип позиции";

            // label2
            label2.AutoSize = true;
            label2.Location = new Point(180, 8);
            label2.Name = "label2";
            label2.Size = new Size(90, 15);
            label2.TabIndex = 6;
            label2.Text = "Наименование";

            // label3
            label3.AutoSize = true;
            label3.Location = new Point(390, 8);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 7;
            label3.Text = "Цена, руб.";

            // label4
            label4.AutoSize = true;
            label4.Location = new Point(530, 8);
            label4.Name = "label4";
            label4.Size = new Size(85, 15);
            label4.TabIndex = 8;
            label4.Text = "Количество";

            // dgvItems
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Location = new Point(20, 70);
            dgvItems.MultiSelect = false;
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(770, 320);
            dgvItems.TabIndex = 9;

            // lblTotal
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font(
                "Segoe UI",
                12F,
                FontStyle.Bold,
                GraphicsUnit.Point,
                204);
            lblTotal.Location = new Point(530, 410);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(150, 21);
            lblTotal.TabIndex = 10;
            lblTotal.Text = "Итого: 0,00 руб.";

            // btnEditItem
            btnEditItem.Location = new Point(20, 410);
            btnEditItem.Name = "btnEditItem";
            btnEditItem.Size = new Size(120, 30);
            btnEditItem.TabIndex = 11;
            btnEditItem.Text = "Изменить";
            btnEditItem.UseVisualStyleBackColor = true;

            // btnDeleteItem
            btnDeleteItem.Location = new Point(155, 410);
            btnDeleteItem.Name = "btnDeleteItem";
            btnDeleteItem.Size = new Size(120, 30);
            btnDeleteItem.TabIndex = 12;
            btnDeleteItem.Text = "Удалить";
            btnDeleteItem.UseVisualStyleBackColor = true;

            // btnSave
            btnSave.Location = new Point(610, 450);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(85, 32);
            btnSave.TabIndex = 13;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;

            // btnCancel
            btnCancel.Location = new Point(705, 450);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 32);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;

            // OrderDetailsForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(810, 500);

            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(btnDeleteItem);
            Controls.Add(btnEditItem);
            Controls.Add(lblTotal);
            Controls.Add(dgvItems);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnAddItem);
            Controls.Add(numQty);
            Controls.Add(numPrice);
            Controls.Add(txtItemName);
            Controls.Add(cmbType);

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "OrderDetailsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Работы, запчасти и итоговый расчет";

            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbType;
        private TextBox txtItemName;
        private NumericUpDown numPrice;
        private NumericUpDown numQty;
        private Button btnAddItem;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridView dgvItems;
        private Label lblTotal;
        private Button btnEditItem;
        private Button btnDeleteItem;
        private Button btnSave;
        private Button btnCancel;
    }
}