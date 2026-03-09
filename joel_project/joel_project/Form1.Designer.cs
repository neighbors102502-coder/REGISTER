namespace joel_project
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
            txtusername = new TextBox();
            txtpassword = new TextBox();
            btbLogin = new Button();
            SuspendLayout();
            // 
            // txtusername
            // 
            txtusername.Location = new Point(29, 45);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(134, 23);
            txtusername.TabIndex = 0;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(29, 85);
            txtpassword.Name = "txtpassword";
            txtpassword.PasswordChar = '●';
            txtpassword.Size = new Size(134, 23);
            txtpassword.TabIndex = 1;
            // 
            // btbLogin
            // 
            btbLogin.Location = new Point(54, 130);
            btbLogin.Name = "btbLogin";
            btbLogin.Size = new Size(75, 23);
            btbLogin.TabIndex = 2;
            btbLogin.Text = "button1";
            btbLogin.UseVisualStyleBackColor = true;
            btbLogin.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(189, 220);
            Controls.Add(btbLogin);
            Controls.Add(txtpassword);
            Controls.Add(txtusername);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtusername;
        private TextBox txtpassword;
        private Button btbLogin;
    }
}
