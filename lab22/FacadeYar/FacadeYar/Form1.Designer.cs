namespace FacadeYar
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvCars = new DataGridView();
            dgvInstruments = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            txtBrand = new TextBox();
            txtModel = new TextBox();
            label3 = new Label();
            nudYear = new NumericUpDown();
            label4 = new Label();
            nudPrice = new NumericUpDown();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtName = new TextBox();
            txtType = new TextBox();
            nudInsPrice = new NumericUpDown();
            btnAddCar = new Button();
            btnAddInstrument = new Button();
            btnAddBoth = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCars).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInstruments).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudInsPrice).BeginInit();
            SuspendLayout();
            // 
            // dgvCars
            // 
            dgvCars.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCars.Location = new Point(12, 12);
            dgvCars.Name = "dgvCars";
            dgvCars.Size = new Size(406, 173);
            dgvCars.TabIndex = 0;
            // 
            // dgvInstruments
            // 
            dgvInstruments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInstruments.Location = new Point(424, 12);
            dgvInstruments.Name = "dgvInstruments";
            dgvInstruments.Size = new Size(337, 173);
            dgvInstruments.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(73, 218);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 2;
            label1.Text = "Марка:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(73, 252);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 3;
            label2.Text = "Модель:";
            // 
            // txtBrand
            // 
            txtBrand.Location = new Point(141, 215);
            txtBrand.Name = "txtBrand";
            txtBrand.Size = new Size(152, 23);
            txtBrand.TabIndex = 4;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(142, 249);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(151, 23);
            txtModel.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(75, 291);
            label3.Name = "label3";
            label3.Size = new Size(29, 15);
            label3.TabIndex = 6;
            label3.Text = "Год:";
            // 
            // nudYear
            // 
            nudYear.Location = new Point(115, 289);
            nudYear.Maximum = new decimal(new int[] { 2027, 0, 0, 0 });
            nudYear.Name = "nudYear";
            nudYear.Size = new Size(67, 23);
            nudYear.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(74, 327);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 8;
            label4.Text = "Цена:";
            // 
            // nudPrice
            // 
            nudPrice.Location = new Point(128, 325);
            nudPrice.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(86, 23);
            nudPrice.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(410, 215);
            label5.Name = "label5";
            label5.Size = new Size(62, 15);
            label5.TabIndex = 10;
            label5.Text = "Название:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(410, 249);
            label6.Name = "label6";
            label6.Size = new Size(30, 15);
            label6.TabIndex = 11;
            label6.Text = "Тип:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(410, 286);
            label7.Name = "label7";
            label7.Size = new Size(38, 15);
            label7.TabIndex = 12;
            label7.Text = "Цена:";
            // 
            // txtName
            // 
            txtName.Location = new Point(478, 210);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 13;
            // 
            // txtType
            // 
            txtType.Location = new Point(460, 246);
            txtType.Name = "txtType";
            txtType.Size = new Size(100, 23);
            txtType.TabIndex = 14;
            // 
            // nudInsPrice
            // 
            nudInsPrice.Location = new Point(460, 283);
            nudInsPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudInsPrice.Name = "nudInsPrice";
            nudInsPrice.Size = new Size(100, 23);
            nudInsPrice.TabIndex = 15;
            // 
            // btnAddCar
            // 
            btnAddCar.Location = new Point(77, 363);
            btnAddCar.Name = "btnAddCar";
            btnAddCar.Size = new Size(137, 23);
            btnAddCar.TabIndex = 16;
            btnAddCar.Text = "Добавить машину";
            btnAddCar.UseVisualStyleBackColor = true;
            btnAddCar.Click += btnAddCar_Click;
            // 
            // btnAddInstrument
            // 
            btnAddInstrument.Location = new Point(414, 327);
            btnAddInstrument.Name = "btnAddInstrument";
            btnAddInstrument.Size = new Size(146, 23);
            btnAddInstrument.TabIndex = 17;
            btnAddInstrument.Text = "Добавить инструмент";
            btnAddInstrument.UseVisualStyleBackColor = true;
            btnAddInstrument.Click += btnAddInstrument_Click;
            // 
            // btnAddBoth
            // 
            btnAddBoth.Location = new Point(351, 403);
            btnAddBoth.Name = "btnAddBoth";
            btnAddBoth.Size = new Size(209, 23);
            btnAddBoth.TabIndex = 18;
            btnAddBoth.Text = "Добавить и машину и инструмент";
            btnAddBoth.UseVisualStyleBackColor = true;
            btnAddBoth.Click += btnAddBoth_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(602, 403);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(97, 23);
            btnRefresh.TabIndex = 19;
            btnRefresh.Text = "Обновить все";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRefresh);
            Controls.Add(btnAddBoth);
            Controls.Add(btnAddInstrument);
            Controls.Add(btnAddCar);
            Controls.Add(nudInsPrice);
            Controls.Add(txtType);
            Controls.Add(txtName);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(nudPrice);
            Controls.Add(label4);
            Controls.Add(nudYear);
            Controls.Add(label3);
            Controls.Add(txtModel);
            Controls.Add(txtBrand);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvInstruments);
            Controls.Add(dgvCars);
            Name = "Form1";
            Text = "FacadeYar";
            ((System.ComponentModel.ISupportInitialize)dgvCars).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInstruments).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudInsPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCars;
        private DataGridView dgvInstruments;
        private Label label1;
        private Label label2;
        private TextBox txtBrand;
        private TextBox txtModel;
        private Label label3;
        private NumericUpDown nudYear;
        private Label label4;
        private NumericUpDown nudPrice;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtName;
        private TextBox txtType;
        private NumericUpDown nudInsPrice;
        private Button btnAddCar;
        private Button btnAddInstrument;
        private Button btnAddBoth;
        private Button btnRefresh;
    }
}
