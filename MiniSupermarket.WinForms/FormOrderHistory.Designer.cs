namespace MiniSupermarket.WinForms
{
    partial class FormOrderHistory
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
            btnRefresh = new Button();
            btnSearch = new Button();
            txtKeyword = new TextBox();
            lblSearch = new Label();
            splitMain = new SplitContainer();
            dgvOrders = new DataGridView();
            panelDetails = new Panel();
            dgvOrderDetails = new DataGridView();
            lblDetailsTitle = new Label();
            panelTopSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            panelDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            SuspendLayout();

            // panelTopSearch
            panelTopSearch.BackColor = Color.White;
            panelTopSearch.Controls.Add(btnRefresh);
            panelTopSearch.Controls.Add(btnSearch);
            panelTopSearch.Controls.Add(txtKeyword);
            panelTopSearch.Controls.Add(lblSearch);
            panelTopSearch.Dock = DockStyle.Top;
            panelTopSearch.Location = new Point(0, 0);
            panelTopSearch.Name = "panelTopSearch";
            panelTopSearch.Padding = new Padding(12);
            panelTopSearch.Size = new Size(1050, 60);
            panelTopSearch.TabIndex = 0;

            // lblSearch
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSearch.Location = new Point(16, 19);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(73, 19);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Tìm kiếm:";

            // txtKeyword
            txtKeyword.Font = new Font("Segoe UI", 10F);
            txtKeyword.Location = new Point(98, 16);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Mã hóa đơn, thu ngân hoặc tên khách hàng...";
            txtKeyword.Size = new Size(340, 25);
            txtKeyword.TabIndex = 1;

            // btnSearch
            btnSearch.BackColor = Color.FromArgb(2, 132, 199);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(454, 14);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(110, 30);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            // btnRefresh
            btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(576, 14);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 30);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Tải lại";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;

            // splitMain
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 60);
            splitMain.Name = "splitMain";
            splitMain.Panel1.Controls.Add(dgvOrders);
            splitMain.Panel1.Padding = new Padding(12);
            splitMain.Panel2.Controls.Add(panelDetails);
            splitMain.Panel2.Padding = new Padding(0, 12, 12, 12);
            splitMain.Size = new Size(1050, 600);
            splitMain.SplitterDistance = 640;
            splitMain.TabIndex = 1;

            // dgvOrders
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.Location = new Point(12, 12);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(616, 576);
            dgvOrders.TabIndex = 0;
            dgvOrders.CellClick += dgvOrders_CellClick;

            // panelDetails
            panelDetails.BackColor = Color.White;
            panelDetails.Controls.Add(dgvOrderDetails);
            panelDetails.Controls.Add(lblDetailsTitle);
            panelDetails.Dock = DockStyle.Fill;
            panelDetails.Location = new Point(0, 12);
            panelDetails.Name = "panelDetails";
            panelDetails.Padding = new Padding(12);
            panelDetails.Size = new Size(394, 576);
            panelDetails.TabIndex = 0;

            // lblDetailsTitle
            lblDetailsTitle.Dock = DockStyle.Top;
            lblDetailsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailsTitle.ForeColor = Color.FromArgb(3, 105, 161);
            lblDetailsTitle.Location = new Point(12, 12);
            lblDetailsTitle.Name = "lblDetailsTitle";
            lblDetailsTitle.Size = new Size(370, 32);
            lblDetailsTitle.TabIndex = 0;
            lblDetailsTitle.Text = "CHI TIẾT HÓA ĐƠN";

            // dgvOrderDetails
            dgvOrderDetails.AllowUserToAddRows = false;
            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetails.BackgroundColor = Color.White;
            dgvOrderDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderDetails.Dock = DockStyle.Fill;
            dgvOrderDetails.Location = new Point(12, 44);
            dgvOrderDetails.Name = "dgvOrderDetails";
            dgvOrderDetails.ReadOnly = true;
            dgvOrderDetails.RowHeadersVisible = false;
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderDetails.Size = new Size(370, 520);
            dgvOrderDetails.TabIndex = 1;

            // FormOrderHistory
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 249, 255);
            ClientSize = new Size(1050, 660);
            Controls.Add(splitMain);
            Controls.Add(panelTopSearch);
            Name = "FormOrderHistory";
            Text = "Lịch sử Đơn hàng";
            Load += FormOrderHistory_Load;
            panelTopSearch.ResumeLayout(false);
            panelTopSearch.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            panelDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTopSearch;
        private Label lblSearch;
        private TextBox txtKeyword;
        private Button btnSearch;
        private Button btnRefresh;
        private SplitContainer splitMain;
        private DataGridView dgvOrders;
        private Panel panelDetails;
        private Label lblDetailsTitle;
        private DataGridView dgvOrderDetails;
    }
}
