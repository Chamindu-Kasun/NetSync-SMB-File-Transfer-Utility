namespace FileTransferApp
{
    partial class frmTransferFiles
    {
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
            lblFromIP = new Label();
            txtBoxFromIP = new TextBox();
            lblFromDirectory = new Label();
            lblFromFileTypeRequired = new Label();
            lblToIP = new Label();
            lblToDirectory = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            btnProcess = new Button();
            SuspendLayout();
            // 
            // lblFromIP
            // 
            lblFromIP.AutoSize = true;
            lblFromIP.FlatStyle = FlatStyle.System;
            lblFromIP.Location = new Point(84, 41);
            lblFromIP.Name = "lblFromIP";
            lblFromIP.Size = new Size(48, 15);
            lblFromIP.TabIndex = 0;
            lblFromIP.Text = "From IP";
            // 
            // txtBoxFromIP
            // 
            txtBoxFromIP.Location = new Point(202, 38);
            txtBoxFromIP.Name = "txtBoxFromIP";
            txtBoxFromIP.Size = new Size(338, 23);
            txtBoxFromIP.TabIndex = 1;
            // 
            // lblFromDirectory
            // 
            lblFromDirectory.AutoSize = true;
            lblFromDirectory.FlatStyle = FlatStyle.System;
            lblFromDirectory.Location = new Point(84, 101);
            lblFromDirectory.Name = "lblFromDirectory";
            lblFromDirectory.Size = new Size(62, 15);
            lblFromDirectory.TabIndex = 2;
            lblFromDirectory.Text = "Copy Path";
            // 
            // lblFromFileTypeRequired
            // 
            lblFromFileTypeRequired.AutoSize = true;
            lblFromFileTypeRequired.FlatStyle = FlatStyle.System;
            lblFromFileTypeRequired.Location = new Point(84, 153);
            lblFromFileTypeRequired.Name = "lblFromFileTypeRequired";
            lblFromFileTypeRequired.Size = new Size(102, 15);
            lblFromFileTypeRequired.TabIndex = 3;
            lblFromFileTypeRequired.Text = "File Type Required";
            // 
            // lblToIP
            // 
            lblToIP.AutoSize = true;
            lblToIP.FlatStyle = FlatStyle.System;
            lblToIP.Location = new Point(84, 208);
            lblToIP.Name = "lblToIP";
            lblToIP.Size = new Size(32, 15);
            lblToIP.TabIndex = 4;
            lblToIP.Text = "To IP";
            // 
            // lblToDirectory
            // 
            lblToDirectory.AutoSize = true;
            lblToDirectory.FlatStyle = FlatStyle.System;
            lblToDirectory.Location = new Point(84, 261);
            lblToDirectory.Name = "lblToDirectory";
            lblToDirectory.Size = new Size(62, 15);
            lblToDirectory.TabIndex = 5;
            lblToDirectory.Text = "Paste Path";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(202, 98);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(338, 23);
            textBox1.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(202, 150);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(338, 23);
            textBox2.TabIndex = 7;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(202, 205);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(338, 23);
            textBox3.TabIndex = 8;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(202, 258);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(338, 23);
            textBox4.TabIndex = 9;
            // 
            // btnProcess
            // 
            btnProcess.Location = new Point(231, 329);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(199, 57);
            btnProcess.TabIndex = 10;
            btnProcess.Text = "Process";
            btnProcess.UseVisualStyleBackColor = true;
            btnProcess.Click += btnProcess_Click;
            // 
            // frmTransferFiles
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(652, 435);
            Controls.Add(btnProcess);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(lblToDirectory);
            Controls.Add(lblToIP);
            Controls.Add(lblFromFileTypeRequired);
            Controls.Add(lblFromDirectory);
            Controls.Add(txtBoxFromIP);
            Controls.Add(lblFromIP);
            Name = "frmTransferFiles";
            Text = "Transfer Files";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFromIP;
        private TextBox txtBoxFromIP;
        private Label lblFromDirectory;
        private Label lblFromFileTypeRequired;
        private Label lblToIP;
        private Label lblToDirectory;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private Button btnProcess;
    }
}
