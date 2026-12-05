
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        // Khai báo các thành phần giao diện
        private Label lblUser;
        private Label lblPass;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;

        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up resources.
        /// </summary>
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
            lblUser = new Label();
            lblPass = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();

            SuspendLayout();

            // lblUser
            lblUser.AutoSize = true;
            lblUser.Location = new Point(50, 55);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(74, 20);
            lblUser.TabIndex = 0;
            lblUser.Text = "Tài khoản:";

            // txtUser
            txtUser.Location = new Point(150, 50);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(220, 27);
            txtUser.TabIndex = 1;

            // lblPass
            lblPass.AutoSize = true;
            lblPass.Location = new Point(50, 105);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(73, 20);
            lblPass.TabIndex = 2;
            lblPass.Text = "Mật khẩu:";

            // txtPass
            txtPass.Location = new Point(150, 100);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(220, 27);
            txtPass.TabIndex = 3;
            txtPass.UseSystemPasswordChar = true;

            // btnLogin
            btnLogin.Location = new Point(150, 155);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(220, 40);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.UseVisualStyleBackColor = true;

            // FormLogin
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(461, 253);
            Controls.Add(lblUser);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);
            Name = "FormLogin";
            Text = "Đăng nhập hệ thống";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
