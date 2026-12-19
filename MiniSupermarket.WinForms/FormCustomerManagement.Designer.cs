namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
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
            panelTopSearch = new Panel();
            splitMain = new SplitContainer();
            panelDetails = new Panel();
            dgvCustomers = new DataGridView();
            txtCustomerId = new TextBox();
            txtPhoneNumber = new TextBox();
            txtCustomerName = new TextBox();
            txtAddress = new TextBox();
            txtKeyword = new TextBox();
            txtRewardPoints = new TextBox();
            button1 = new Button();
            button2 = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            button5 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            cboMembershipRank = new ComboBox();
            panelTopSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            panelDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();

            // panelTopSearch
            panelTopSearch.BackColor = Color.White;
            panelTopSearch.Controls.Add(button5);
            panelTopSearch.Controls.Add(txtKeyword);
            panelTopSearch.Controls.Add(label7);
            panelTopSearch.Dock = DockStyle.Top;
            panelTopSearch.Location = new Point(0, 0);
            panelTopSearch.Name = "panelTopSearch";
            panelTopSearch.Padding = new Padding(12);
            panelTopSearch.Size = new Size(1050, 60);
            panelTopSearch.TabIndex = 0;

            // label7 (Tìm kiếm)
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label7.Location = new Point(16, 19);
            label7.Name = "label7";
            label7.Size = new Size(73, 19);
            label7.TabIndex = 0;
            label7.Text = "Tìm kiếm:";

            // txtKeyword
            txtKeyword.Font = new Font("Segoe UI", 10F);
            txtKeyword.Location = new Point(98, 16);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Nhập tên hoặc số điện thoại khách hàng...";
            txtKeyword.Size = new Size(340, 25);
            txtKeyword.TabIndex = 1;

            // button5 (Tìm kiếm)
            button5.BackColor = Color.FromArgb(2, 132, 199);
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(454, 14);
            button5.Name = "button5";
            button5.Size = new Size(110, 30);
            button5.TabIndex = 2;
            button5.Text = "Tìm kiếm";
            button5.UseVisualStyleBackColor = false;
            button5.Click += btnSearch_Click;

            // splitMain
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 60);
            splitMain.Name = "splitMain";
            splitMain.Panel1.Controls.Add(dgvCustomers);
            splitMain.Panel1.Padding = new Padding(12);
            splitMain.Panel2.Controls.Add(panelDetails);
            splitMain.Panel2.Padding = new Padding(0, 12, 12, 12);
            splitMain.Size = new Size(1050, 600);
            splitMain.SplitterDistance = 680;
            splitMain.TabIndex = 1;

            // dgvCustomers
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.Location = new Point(12, 12);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(656, 576);
            dgvCustomers.TabIndex = 0;
            dgvCustomers.CellClick += dgvCustomers_CellClick;

            // panelDetails
            panelDetails.BackColor = Color.White;
            panelDetails.Controls.Add(btnDelete);
            panelDetails.Controls.Add(btnUpdate);
            panelDetails.Controls.Add(button2);
            panelDetails.Controls.Add(button1);
            panelDetails.Controls.Add(cboMembershipRank);
            panelDetails.Controls.Add(label6);
            panelDetails.Controls.Add(txtRewardPoints);
            panelDetails.Controls.Add(label5);
            panelDetails.Controls.Add(txtAddress);
            panelDetails.Controls.Add(label4);
            panelDetails.Controls.Add(txtPhoneNumber);
            panelDetails.Controls.Add(label3);
            panelDetails.Controls.Add(txtCustomerName);
            panelDetails.Controls.Add(label2);
            panelDetails.Controls.Add(txtCustomerId);
            panelDetails.Controls.Add(label1);
            panelDetails.Dock = DockStyle.Fill;
            panelDetails.Location = new Point(0, 12);
            panelDetails.Name = "panelDetails";
            panelDetails.Padding = new Padding(16);
            panelDetails.Size = new Size(354, 576);
            panelDetails.TabIndex = 0;

            // label1 (Mã khách hàng)
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label1.Location = new Point(16, 16);
            label1.Name = "label1";
            label1.Size = new Size(105, 17);
            label1.TabIndex = 0;
            label1.Text = "Mã khách hàng:";

            // txtCustomerId
            txtCustomerId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCustomerId.Font = new Font("Segoe UI", 10F);
            txtCustomerId.Location = new Point(16, 36);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(322, 25);
            txtCustomerId.TabIndex = 1;

            // label2 (Tên khách hàng)
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label2.Location = new Point(16, 72);
            label2.Name = "label2";
            label2.Size = new Size(107, 17);
            label2.TabIndex = 2;
            label2.Text = "Tên khách hàng:";

            // txtCustomerName
            txtCustomerName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCustomerName.Font = new Font("Segoe UI", 10F);
            txtCustomerName.Location = new Point(16, 92);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(322, 25);
            txtCustomerName.TabIndex = 3;

            // label3 (Số điện thoại)
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label3.Location = new Point(16, 128);
            label3.Name = "label3";
            label3.Size = new Size(94, 17);
            label3.TabIndex = 4;
            label3.Text = "Số điện thoại:";

            // txtPhoneNumber
            txtPhoneNumber.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPhoneNumber.Font = new Font("Segoe UI", 10F);
            txtPhoneNumber.Location = new Point(16, 148);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(322, 25);
            txtPhoneNumber.TabIndex = 5;

            // label4 (Địa chỉ)
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label4.Location = new Point(16, 184);
            label4.Name = "label4";
            label4.Size = new Size(54, 17);
            label4.TabIndex = 6;
            label4.Text = "Địa chỉ:";

            // txtAddress
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.Font = new Font("Segoe UI", 10F);
            txtAddress.Location = new Point(16, 204);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(322, 25);
            txtAddress.TabIndex = 7;

            // label5 (Điểm thưởng)
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label5.Location = new Point(16, 240);
            label5.Name = "label5";
            label5.Size = new Size(93, 17);
            label5.TabIndex = 8;
            label5.Text = "Điểm thưởng:";

            // txtRewardPoints
            txtRewardPoints.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRewardPoints.Font = new Font("Segoe UI", 10F);
            txtRewardPoints.Location = new Point(16, 260);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(322, 25);
            txtRewardPoints.TabIndex = 9;

            // label6 (Hạng thành viên)
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label6.Location = new Point(16, 296);
            label6.Name = "label6";
            label6.Size = new Size(113, 17);
            label6.TabIndex = 10;
            label6.Text = "Hạng thành viên:";

            // cboMembershipRank
            cboMembershipRank.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.Font = new Font("Segoe UI", 10F);
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Location = new Point(16, 316);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(322, 25);
            cboMembershipRank.TabIndex = 11;

            // button1 (Tải dữ liệu)
            button1.BackColor = Color.FromArgb(108, 117, 125);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(16, 370);
            button1.Name = "button1";
            button1.Size = new Size(153, 38);
            button1.TabIndex = 12;
            button1.Text = "Tải dữ liệu";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnLoad_Click;

            // button2 (Thêm)
            button2.BackColor = Color.FromArgb(25, 135, 84);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(185, 370);
            button2.Name = "button2";
            button2.Size = new Size(153, 38);
            button2.TabIndex = 13;
            button2.Text = "Thêm";
            button2.UseVisualStyleBackColor = false;
            button2.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.BackColor = Color.FromArgb(255, 193, 7);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.Black;
            btnUpdate.Location = new Point(16, 420);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(153, 38);
            btnUpdate.TabIndex = 14;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(185, 420);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(153, 38);
            btnDelete.TabIndex = 15;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            // FormCustomerManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 249, 255);
            ClientSize = new Size(1050, 660);
            Controls.Add(splitMain);
            Controls.Add(panelTopSearch);
            Name = "FormCustomerManagement";
            Text = "Quản lý Khách hàng";
            Load += FormCustomerManagement_Load;
            panelTopSearch.ResumeLayout(false);
            panelTopSearch.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            panelDetails.ResumeLayout(false);
            panelDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTopSearch;
        private SplitContainer splitMain;
        private Panel panelDetails;
        private DataGridView dgvCustomers;
        private TextBox txtCustomerId;
        private TextBox txtPhoneNumber;
        private TextBox txtCustomerName;
        private TextBox txtAddress;
        private TextBox txtKeyword;
        private TextBox txtRewardPoints;
        private Button button1;
        private Button button2;
        private Button btnUpdate;
        private Button btnDelete;
        private Button button5;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private ComboBox cboMembershipRank;
    }
}
