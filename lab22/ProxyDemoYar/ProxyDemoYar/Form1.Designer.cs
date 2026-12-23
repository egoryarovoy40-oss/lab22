namespace ProxyDemoYar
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
            btnShow = new Button();
            btnReset = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // btnShow
            // 
            btnShow.Location = new Point(136, 153);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(149, 23);
            btnShow.TabIndex = 0;
            btnShow.Text = "Показать картинку";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(331, 153);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 1;
            btnReset.Text = "Сбросить";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // lblResult
            // 
            lblResult.Location = new Point(136, 211);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(466, 23);
            lblResult.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnReset);
            Controls.Add(btnShow);
            Name = "Form1";
            Text = "ProxyDemoYar";
            ResumeLayout(false);
        }

        #endregion

        private Button btnShow;
        private Button btnReset;
        private Label lblResult;
    }
}
