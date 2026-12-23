namespace StorageComposite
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
            btnTree = new Button();
            btnSum = new Button();
            txtTree = new TextBox();
            txtSum = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtResult = new TextBox();
            btnDelivery = new Button();
            btnTax = new Button();
            SuspendLayout();
            // 
            // btnTree
            // 
            btnTree.Location = new Point(12, 373);
            btnTree.Name = "btnTree";
            btnTree.Size = new Size(105, 35);
            btnTree.TabIndex = 0;
            btnTree.Text = "Показать заказ";
            btnTree.UseVisualStyleBackColor = true;
            btnTree.Click += btnTree_Click;
            // 
            // btnSum
            // 
            btnSum.Location = new Point(154, 373);
            btnSum.Name = "btnSum";
            btnSum.Size = new Size(101, 35);
            btnSum.TabIndex = 1;
            btnSum.Text = "Сумма заказа";
            btnSum.UseVisualStyleBackColor = true;
            btnSum.Click += btnSum_Click;
            // 
            // txtTree
            // 
            txtTree.Location = new Point(12, 51);
            txtTree.Multiline = true;
            txtTree.Name = "txtTree";
            txtTree.ReadOnly = true;
            txtTree.ScrollBars = ScrollBars.Vertical;
            txtTree.Size = new Size(776, 215);
            txtTree.TabIndex = 2;
            // 
            // txtSum
            // 
            txtSum.Location = new Point(12, 321);
            txtSum.Name = "txtSum";
            txtSum.ReadOnly = true;
            txtSum.Size = new Size(100, 23);
            txtSum.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(12, 26);
            label1.Name = "label1";
            label1.Size = new Size(64, 22);
            label1.TabIndex = 4;
            label1.Text = "Заказ:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.Location = new Point(12, 284);
            label2.Name = "label2";
            label2.Size = new Size(136, 22);
            label2.TabIndex = 5;
            label2.Text = "Сумма заказа:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.Location = new Point(524, 284);
            label3.Name = "label3";
            label3.Size = new Size(156, 22);
            label3.TabIndex = 6;
            label3.Text = "Доставка/Налог:";
            // 
            // txtResult
            // 
            txtResult.Location = new Point(524, 321);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.ReadOnly = true;
            txtResult.Size = new Size(229, 23);
            txtResult.TabIndex = 7;
            // 
            // btnDelivery
            // 
            btnDelivery.Location = new Point(524, 373);
            btnDelivery.Name = "btnDelivery";
            btnDelivery.Size = new Size(102, 35);
            btnDelivery.TabIndex = 8;
            btnDelivery.Text = "Доставка";
            btnDelivery.UseVisualStyleBackColor = true;
            btnDelivery.Click += btnDelivery_Click;
            // 
            // btnTax
            // 
            btnTax.Location = new Point(660, 373);
            btnTax.Name = "btnTax";
            btnTax.Size = new Size(93, 35);
            btnTax.TabIndex = 9;
            btnTax.Text = "Налог";
            btnTax.UseVisualStyleBackColor = true;
            btnTax.Click += btnTax_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnTax);
            Controls.Add(btnDelivery);
            Controls.Add(txtResult);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtSum);
            Controls.Add(txtTree);
            Controls.Add(btnSum);
            Controls.Add(btnTree);
            Name = "Form1";
            Text = "CompositeFlyweightFactory";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnTree;
        private Button btnSum;
        private TextBox txtTree;
        private TextBox txtSum;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtResult;
        private Button btnDelivery;
        private Button btnTax;
    }
}
