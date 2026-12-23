namespace BridgeLogYar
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
            cbType = new ComboBox();
            cbTarget = new ComboBox();
            txtMessage = new TextBox();
            txtOutput = new TextBox();
            btnLog = new Button();
            SuspendLayout();
            // 
            // cbType
            // 
            cbType.FormattingEnabled = true;
            cbType.Location = new Point(163, 99);
            cbType.Name = "cbType";
            cbType.Size = new Size(121, 23);
            cbType.TabIndex = 0;
            // 
            // cbTarget
            // 
            cbTarget.FormattingEnabled = true;
            cbTarget.Location = new Point(346, 99);
            cbTarget.Name = "cbTarget";
            cbTarget.Size = new Size(121, 23);
            cbTarget.TabIndex = 1;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(163, 180);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(123, 23);
            txtMessage.TabIndex = 2;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(346, 180);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.Size = new Size(141, 149);
            txtOutput.TabIndex = 3;
            // 
            // btnLog
            // 
            btnLog.Location = new Point(163, 245);
            btnLog.Name = "btnLog";
            btnLog.Size = new Size(99, 23);
            btnLog.TabIndex = 4;
            btnLog.Text = "Залогировать";
            btnLog.UseVisualStyleBackColor = true;
            btnLog.Click += btnLog_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLog);
            Controls.Add(txtOutput);
            Controls.Add(txtMessage);
            Controls.Add(cbTarget);
            Controls.Add(cbType);
            Name = "Form1";
            Text = "BridgeLogYar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbType;
        private ComboBox cbTarget;
        private TextBox txtMessage;
        private TextBox txtOutput;
        private Button btnLog;
    }
}
