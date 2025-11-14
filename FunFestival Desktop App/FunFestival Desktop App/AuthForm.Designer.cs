namespace FunFestival_Desktop_App
{
    partial class AuthForm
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
            btnLogin = new Button();
            txtBxEmail = new TextBox();
            txtBxPass = new TextBox();
            lblEmail = new Label();
            lblPassword = new Label();
            chkBxShowPass = new CheckBox();
            SuspendLayout();
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(169, 246);
            btnLogin.Margin = new Padding(2);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(165, 45);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtBxEmail
            // 
            txtBxEmail.Location = new Point(141, 75);
            txtBxEmail.Margin = new Padding(2);
            txtBxEmail.Name = "txtBxEmail";
            txtBxEmail.Size = new Size(225, 27);
            txtBxEmail.TabIndex = 1;
            // 
            // txtBxPass
            // 
            txtBxPass.Location = new Point(141, 132);
            txtBxPass.Margin = new Padding(2);
            txtBxPass.Name = "txtBxPass";
            txtBxPass.Size = new Size(225, 27);
            txtBxPass.TabIndex = 2;
            txtBxPass.UseSystemPasswordChar = true;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(141, 54);
            lblEmail.Margin = new Padding(2, 0, 2, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(46, 20);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(141, 111);
            lblPassword.Margin = new Padding(2, 0, 2, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 20);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            // 
            // chkBxShowPass
            // 
            chkBxShowPass.AutoSize = true;
            chkBxShowPass.Location = new Point(141, 160);
            chkBxShowPass.Margin = new Padding(2);
            chkBxShowPass.Name = "chkBxShowPass";
            chkBxShowPass.Size = new Size(134, 24);
            chkBxShowPass.TabIndex = 5;
            chkBxShowPass.Text = "Show password";
            chkBxShowPass.UseVisualStyleBackColor = true;
            chkBxShowPass.CheckedChanged += chkBxShowPass_CheckedChanged;
            // 
            // AuthForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(509, 369);
            Controls.Add(chkBxShowPass);
            Controls.Add(lblPassword);
            Controls.Add(lblEmail);
            Controls.Add(txtBxPass);
            Controls.Add(txtBxEmail);
            Controls.Add(btnLogin);
            Margin = new Padding(2);
            Name = "AuthForm";
            Text = "Authentication Page";
            Load += AuthForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLogin;
        private TextBox txtBxEmail;
        private TextBox txtBxPass;
        private Label lblEmail;
        private Label lblPassword;
        private CheckBox chkBxShowPass;
    }
}