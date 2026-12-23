namespace EShopDecoratorYar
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
            label1 = new Label();
            rdoCourier = new RadioButton();
            rdoPostal = new RadioButton();
            rdoPickup = new RadioButton();
            label2 = new Label();
            nudSum = new NumericUpDown();
            chkExpress = new CheckBox();
            btnCalc = new Button();
            btnStatus = new Button();
            btnRefresh = new Button();
            lblResult = new Label();
            bbtnShowAll = new Button();
            dgvAll = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudSum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAll).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 13);
            label1.Name = "label1";
            label1.Size = new Size(104, 15);
            label1.TabIndex = 0;
            label1.Text = "Способ доставки:";
            // 
            // rdoCourier
            // 
            rdoCourier.AutoSize = true;
            rdoCourier.Location = new Point(146, 13);
            rdoCourier.Name = "rdoCourier";
            rdoCourier.Size = new Size(88, 19);
            rdoCourier.TabIndex = 1;
            rdoCourier.TabStop = true;
            rdoCourier.Text = "Курьерская";
            rdoCourier.UseVisualStyleBackColor = true;
            // 
            // rdoPostal
            // 
            rdoPostal.AutoSize = true;
            rdoPostal.Location = new Point(255, 13);
            rdoPostal.Name = "rdoPostal";
            rdoPostal.Size = new Size(67, 19);
            rdoPostal.TabIndex = 2;
            rdoPostal.TabStop = true;
            rdoPostal.Text = "Почтой";
            rdoPostal.UseVisualStyleBackColor = true;
            // 
            // rdoPickup
            // 
            rdoPickup.AutoSize = true;
            rdoPickup.Location = new Point(346, 13);
            rdoPickup.Name = "rdoPickup";
            rdoPickup.Size = new Size(88, 19);
            rdoPickup.TabIndex = 3;
            rdoPickup.TabStop = true;
            rdoPickup.Text = "Самовывоз";
            rdoPickup.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 47);
            label2.Name = "label2";
            label2.Size = new Size(85, 15);
            label2.TabIndex = 4;
            label2.Text = "Сумма заказа:";
            // 
            // nudSum
            // 
            nudSum.Location = new Point(114, 47);
            nudSum.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudSum.Name = "nudSum";
            nudSum.Size = new Size(120, 23);
            nudSum.TabIndex = 5;
            // 
            // chkExpress
            // 
            chkExpress.AutoSize = true;
            chkExpress.Location = new Point(276, 48);
            chkExpress.Name = "chkExpress";
            chkExpress.Size = new Size(130, 19);
            chkExpress.TabIndex = 6;
            chkExpress.Text = "Экспресс-доставка";
            chkExpress.UseVisualStyleBackColor = true;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(440, 11);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(169, 23);
            btnCalc.TabIndex = 7;
            btnCalc.Text = "Расчитать доставку";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnStatus
            // 
            btnStatus.Location = new Point(440, 48);
            btnStatus.Name = "btnStatus";
            btnStatus.Size = new Size(169, 23);
            btnStatus.TabIndex = 8;
            btnStatus.Text = "Показать статус";
            btnStatus.UseVisualStyleBackColor = true;
            btnStatus.Click += btnStatus_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(440, 86);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(169, 23);
            btnRefresh.TabIndex = 9;
            btnRefresh.Text = "Обновить все";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblResult
            // 
            lblResult.Location = new Point(14, 134);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(774, 101);
            lblResult.TabIndex = 10;
            // 
            // bbtnShowAll
            // 
            bbtnShowAll.Location = new Point(12, 194);
            bbtnShowAll.Name = "bbtnShowAll";
            bbtnShowAll.Size = new Size(326, 23);
            bbtnShowAll.TabIndex = 11;
            bbtnShowAll.Text = "Показать все варианты экспрессом и без";
            bbtnShowAll.UseVisualStyleBackColor = true;
            bbtnShowAll.Click += bbtnShowAll_Click;
            // 
            // dgvAll
            // 
            dgvAll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAll.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAll.Location = new Point(14, 223);
            dgvAll.Name = "dgvAll";
            dgvAll.Size = new Size(752, 215);
            dgvAll.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvAll);
            Controls.Add(bbtnShowAll);
            Controls.Add(lblResult);
            Controls.Add(btnRefresh);
            Controls.Add(btnStatus);
            Controls.Add(btnCalc);
            Controls.Add(chkExpress);
            Controls.Add(nudSum);
            Controls.Add(label2);
            Controls.Add(rdoPickup);
            Controls.Add(rdoPostal);
            Controls.Add(rdoCourier);
            Controls.Add(label1);
            Name = "Form1";
            Text = "EShopDecoratorYar";
            ((System.ComponentModel.ISupportInitialize)nudSum).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAll).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private RadioButton rdoCourier;
        private RadioButton rdoPostal;
        private RadioButton rdoPickup;
        private Label label2;
        private NumericUpDown nudSum;
        private CheckBox chkExpress;
        private Button btnCalc;
        private Button btnStatus;
        private Button btnRefresh;
        private Label lblResult;
        private Button bbtnShowAll;
        private DataGridView dgvAll;
    }
}
