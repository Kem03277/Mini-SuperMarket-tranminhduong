using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private Label lblUser;
        private Label lblPass;
        private TextBox txtUser;
        private TextBox txtPass;
        private CheckBox chkShowPassword;
        private Button btnLogin;
        private Panel panelBrand;
        private Label lblBrandTitle;
        private Label lblBrandSub;
        private Panel panelForm;
        private Label lblLoginHeader;

        private System.ComponentModel.IContainer components = null;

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
            panelBrand = new Panel();
            lblBrandSub = new Label();
            lblBrandTitle = new Label();
            panelForm = new Panel();
            lblLoginHeader = new Label();
            lblUser = new Label();
            lblPass = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            panelBrand.SuspendLayout();
            panelForm.SuspendLayout();
            SuspendLayout();

            // panelBrand (Left sky blue panel)
            panelBrand.BackColor = Color.FromArgb(14, 165, 233);
            panelBrand.Controls.Add(lblBrandSub);
            panelBrand.Controls.Add(lblBrandTitle);
            panelBrand.Dock = DockStyle.Left;
            panelBrand.Location = new Point(0, 0);
            panelBrand.Name = "panelBrand";
            panelBrand.Size = new Size(240, 340);
            panelBrand.TabIndex = 0;

            // lblBrandTitle
            lblBrandTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.White;
            lblBrandTitle.Location = new Point(16, 105);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(208, 45);
            lblBrandTitle.TabIndex = 0;
            lblBrandTitle.Text = "🛒 Hồng Phát";
            lblBrandTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblBrandSub
            lblBrandSub.Font = new Font("Segoe UI", 10F);
            lblBrandSub.ForeColor = Color.FromArgb(224, 242, 254);
            lblBrandSub.Location = new Point(16, 155);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(208, 50);
            lblBrandSub.TabIndex = 1;
            lblBrandSub.Text = "Bách hóa Mini Hồng Phát\nPhần mềm Bán hàng .NET Core";
            lblBrandSub.TextAlign = ContentAlignment.TopCenter;

            // panelForm (Right white panel)
            panelForm.BackColor = Color.White;
            panelForm.Controls.Add(lblLoginHeader);
            panelForm.Controls.Add(lblUser);
            panelForm.Controls.Add(txtUser);
            panelForm.Controls.Add(lblPass);
            panelForm.Controls.Add(txtPass);
            panelForm.Controls.Add(chkShowPassword);
            panelForm.Controls.Add(btnLogin);
            panelForm.Dock = DockStyle.Fill;
            panelForm.Location = new Point(240, 0);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(380, 340);
            panelForm.TabIndex = 1;

            // lblLoginHeader
            lblLoginHeader.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblLoginHeader.ForeColor = Color.FromArgb(3, 105, 161);
            lblLoginHeader.Location = new Point(36, 32);
            lblLoginHeader.Name = "lblLoginHeader";
            lblLoginHeader.Size = new Size(308, 36);
            lblLoginHeader.TabIndex = 0;
            lblLoginHeader.Text = "ĐĂNG NHẬP HỆ THỐNG";

            // lblUser
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUser.ForeColor = Color.FromArgb(60, 65, 80);
            lblUser.Location = new Point(36, 88);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(80, 19);
            lblUser.TabIndex = 1;
            lblUser.Text = "Tài khoản:";

            // txtUser
            txtUser.Font = new Font("Segoe UI", 11F);
            txtUser.Location = new Point(36, 112);
            txtUser.Name = "txtUser";
            txtUser.PlaceholderText = "Nhập tên đăng nhập...";
            txtUser.Size = new Size(308, 27);
            txtUser.TabIndex = 2;

            // lblPass
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPass.ForeColor = Color.FromArgb(60, 65, 80);
            lblPass.Location = new Point(36, 156);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(76, 19);
            lblPass.TabIndex = 3;
            lblPass.Text = "Mật khẩu:";

            // txtPass
            txtPass.Font = new Font("Segoe UI", 11F);
            txtPass.Location = new Point(36, 180);
            txtPass.Name = "txtPass";
            txtPass.PlaceholderText = "Nhập mật khẩu...";
            txtPass.Size = new Size(308, 27);
            txtPass.TabIndex = 4;
            txtPass.UseSystemPasswordChar = true;

            // chkShowPassword
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9.5F);
            chkShowPassword.ForeColor = Color.FromArgb(60, 65, 80);
            chkShowPassword.Location = new Point(36, 214);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(115, 21);
            chkShowPassword.TabIndex = 5;
            chkShowPassword.Text = "Hiện mật khẩu";
            chkShowPassword.UseVisualStyleBackColor = true;

            // btnLogin
            btnLogin.BackColor = Color.FromArgb(2, 132, 199);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(36, 248);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(308, 44);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.UseVisualStyleBackColor = false;

            // FormLogin
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(620, 340);
            Controls.Add(panelForm);
            Controls.Add(panelBrand);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bách hóa Mini Hồng Phát - Đăng nhập";
            panelBrand.ResumeLayout(false);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}
