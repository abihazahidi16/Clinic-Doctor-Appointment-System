namespace ClinicSystem
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.loginheading = new System.Windows.Forms.Label();
            this.usernamHeading = new System.Windows.Forms.Label();
            this.textBox1Usernam = new System.Windows.Forms.TextBox();
            this.button1login = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(210, 113);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Username";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(288, 110);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(100, 20);
            this.txtUsername.TabIndex = 1;
            this.txtUsername.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(210, 136);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(53, 13);
            this.lblPassword.TabIndex = 2;
            this.lblPassword.Text = "Password";
            this.lblPassword.Click += new System.EventHandler(this.lblPassword_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(288, 133);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(100, 20);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(288, 159);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(75, 23);
            this.btnLogin.TabIndex = 4;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // loginheading
            // 
            this.loginheading.AutoSize = true;
            this.loginheading.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginheading.Location = new System.Drawing.Point(319, 56);
            this.loginheading.Name = "loginheading";
            this.loginheading.Size = new System.Drawing.Size(44, 15);
            this.loginheading.TabIndex = 5;
            this.loginheading.Text = "LOGIN";
            // 
            // usernamHeading
            // 
            this.usernamHeading.AutoSize = true;
            this.usernamHeading.Location = new System.Drawing.Point(117, 247);
            this.usernamHeading.Name = "usernamHeading";
            this.usernamHeading.Size = new System.Drawing.Size(68, 13);
            this.usernamHeading.TabIndex = 6;
            this.usernamHeading.Text = "USERNAME";
            // 
            // textBox1Usernam
            // 
            this.textBox1Usernam.Location = new System.Drawing.Point(203, 244);
            this.textBox1Usernam.Name = "textBox1Usernam";
            this.textBox1Usernam.Size = new System.Drawing.Size(100, 20);
            this.textBox1Usernam.TabIndex = 7;
            // 
            // button1login
            // 
            this.button1login.BackColor = System.Drawing.Color.LightGray;
            this.button1login.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button1login.Location = new System.Drawing.Point(369, 67);
            this.button1login.Name = "button1login";
            this.button1login.Size = new System.Drawing.Size(75, 23);
            this.button1login.TabIndex = 8;
            this.button1login.Text = "Login";
            this.button1login.UseVisualStyleBackColor = false;
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(646, 343);
            this.Controls.Add(this.button1login);
            this.Controls.Add(this.textBox1Usernam);
            this.Controls.Add(this.usernamHeading);
            this.Controls.Add(this.loginheading);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.label1);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Clinic Login";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label loginheading;
        private System.Windows.Forms.Label usernamHeading;
        private System.Windows.Forms.TextBox textBox1Usernam;
        private System.Windows.Forms.Button button1login;
    }
}

