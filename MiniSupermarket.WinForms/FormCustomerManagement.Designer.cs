namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // dgvCustomers
            // 
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(51, 295);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.RowHeadersWidth = 51;
            dgvCustomers.Size = new Size(512, 143);
            dgvCustomers.TabIndex = 0;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            // 
            // txtCustomerId
            // 
            txtCustomerId.Location = new Point(53, 44);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Size = new Size(169, 27);
            txtCustomerId.TabIndex = 1;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(54, 107);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(168, 27);
            txtPhoneNumber.TabIndex = 2;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(277, 44);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(286, 27);
            txtCustomerName.TabIndex = 3;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(278, 107);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(285, 27);
            txtAddress.TabIndex = 4;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(54, 216);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(512, 27);
            txtKeyword.TabIndex = 5;
            // 
            // txtRewardPoints
            // 
            txtRewardPoints.Location = new Point(57, 163);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(165, 27);
            txtRewardPoints.TabIndex = 7;
            // 
            // button1
            // 
            button1.Location = new Point(59, 260);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 8;
            button1.Text = "Tải dữ liệu";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnLoad_Click;
            // 
            // button2
            // 
            button2.Location = new Point(159, 260);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 9;
            button2.Text = "Thêm";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(259, 260);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(359, 260);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // button5
            // 
            button5.Location = new Point(459, 260);
            button5.Name = "button5";
            button5.Size = new Size(94, 29);
            button5.TabIndex = 12;
            button5.Text = "Tìm kiếm";
            button5.UseVisualStyleBackColor = true;
            button5.Click += btnSearch_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(54, 9);
            label1.Name = "label1";
            label1.Size = new Size(109, 20);
            label1.TabIndex = 13;
            label1.Text = "Mã khách hàng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(277, 9);
            label2.Name = "label2";
            label2.Size = new Size(111, 20);
            label2.TabIndex = 14;
            label2.Text = "Tên khách hàng";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(51, 83);
            label3.Name = "label3";
            label3.Size = new Size(97, 20);
            label3.TabIndex = 15;
            label3.Text = "Số điện thoại";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(277, 83);
            label4.Name = "label4";
            label4.Size = new Size(55, 20);
            label4.TabIndex = 16;
            label4.Text = "Địa chỉ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(56, 141);
            label5.Name = "label5";
            label5.Size = new Size(97, 20);
            label5.TabIndex = 17;
            label5.Text = "Điểm thưởng";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(277, 141);
            label6.Name = "label6";
            label6.Size = new Size(117, 20);
            label6.TabIndex = 18;
            label6.Text = "Hạng thành viên";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(57, 193);
            label7.Name = "label7";
            label7.Size = new Size(70, 20);
            label7.TabIndex = 19;
            label7.Text = "Tìm kiếm";
            // 
            // cboMembershipRank
            // 
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "", "Bạc", "", "Vàng", "", "Bạch Kim" });
            cboMembershipRank.Location = new Point(277, 164);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(286, 28);
            cboMembershipRank.TabIndex = 20;
            // 
            // FormCustomerManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cboMembershipRank);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button5);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtRewardPoints);
            Controls.Add(txtKeyword);
            Controls.Add(txtAddress);
            Controls.Add(txtCustomerName);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtCustomerId);
            Controls.Add(dgvCustomers);
            Name = "FormCustomerManagement";
            Text = "FormCustomerManagement";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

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