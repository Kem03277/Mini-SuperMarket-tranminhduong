namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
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
            dgvCategories = new DataGridView();
            txtId = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            txtKeyword = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnLoad = new Button();
            button1 = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            button4 = new Button();
            panelTopSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            panelDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();

            // panelTopSearch
            panelTopSearch.BackColor = Color.White;
            panelTopSearch.Controls.Add(button4);
            panelTopSearch.Controls.Add(txtKeyword);
            panelTopSearch.Controls.Add(label1);
            panelTopSearch.Dock = DockStyle.Top;
            panelTopSearch.Location = new Point(0, 0);
            panelTopSearch.Name = "panelTopSearch";
            panelTopSearch.Padding = new Padding(12);
            panelTopSearch.Size = new Size(1050, 60);
            panelTopSearch.TabIndex = 0;

            // label1 (Tìm kiếm)
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.Location = new Point(16, 19);
            label1.Name = "label1";
            label1.Size = new Size(73, 19);
            label1.TabIndex = 0;
            label1.Text = "Tìm kiếm:";
            label1.Click += label1_Click;

            // txtKeyword
            txtKeyword.Font = new Font("Segoe UI", 10F);
            txtKeyword.Location = new Point(98, 16);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Nhập tên danh mục cần tìm...";
            txtKeyword.Size = new Size(340, 25);
            txtKeyword.TabIndex = 1;
            txtKeyword.TextChanged += txtKeyword_TextChanged;

            // button4 (Tìm kiếm)
            button4.BackColor = Color.FromArgb(2, 132, 199);
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(454, 14);
            button4.Name = "button4";
            button4.Size = new Size(110, 30);
            button4.TabIndex = 2;
            button4.Text = "Tìm kiếm";
            button4.UseVisualStyleBackColor = false;
            button4.Click += btnSearch_Click;

            // splitMain
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 60);
            splitMain.Name = "splitMain";
            splitMain.Panel1.Controls.Add(dgvCategories);
            splitMain.Panel1.Padding = new Padding(12);
            splitMain.Panel2.Controls.Add(panelDetails);
            splitMain.Panel2.Padding = new Padding(0, 12, 12, 12);
            splitMain.Size = new Size(1050, 600);
            splitMain.SplitterDistance = 690;
            splitMain.TabIndex = 1;

            // dgvCategories
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Dock = DockStyle.Fill;
            dgvCategories.Location = new Point(12, 12);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(666, 576);
            dgvCategories.TabIndex = 0;
            dgvCategories.CellClick += dgvCategories_CellClick;

            // panelDetails
            panelDetails.BackColor = Color.White;
            panelDetails.Controls.Add(btnDelete);
            panelDetails.Controls.Add(btnUpdate);
            panelDetails.Controls.Add(button1);
            panelDetails.Controls.Add(btnLoad);
            panelDetails.Controls.Add(txtDescription);
            panelDetails.Controls.Add(label2);
            panelDetails.Controls.Add(txtCategoryName);
            panelDetails.Controls.Add(label3);
            panelDetails.Controls.Add(txtId);
            panelDetails.Controls.Add(label4);
            panelDetails.Dock = DockStyle.Fill;
            panelDetails.Location = new Point(0, 12);
            panelDetails.Name = "panelDetails";
            panelDetails.Padding = new Padding(16);
            panelDetails.Size = new Size(344, 576);
            panelDetails.TabIndex = 0;

            // label4 (Mã danh mục)
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label4.Location = new Point(16, 16);
            label4.Name = "label4";
            label4.Size = new Size(92, 17);
            label4.TabIndex = 0;
            label4.Text = "Mã danh mục:";

            // txtId
            txtId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtId.Font = new Font("Segoe UI", 10F);
            txtId.Location = new Point(16, 38);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(312, 25);
            txtId.TabIndex = 1;

            // label3 (Tên danh mục)
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label3.Location = new Point(16, 78);
            label3.Name = "label3";
            label3.Size = new Size(97, 17);
            label3.TabIndex = 2;
            label3.Text = "Tên danh mục:";

            // txtCategoryName
            txtCategoryName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCategoryName.Font = new Font("Segoe UI", 10F);
            txtCategoryName.Location = new Point(16, 100);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(312, 25);
            txtCategoryName.TabIndex = 3;

            // label2 (Mô tả)
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label2.Location = new Point(16, 140);
            label2.Name = "label2";
            label2.Size = new Size(46, 17);
            label2.TabIndex = 4;
            label2.Text = "Mô tả:";

            // txtDescription
            txtDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.Location = new Point(16, 162);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(312, 80);
            txtDescription.TabIndex = 5;

            // btnLoad
            btnLoad.BackColor = Color.FromArgb(108, 117, 125);
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(16, 268);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(148, 38);
            btnLoad.TabIndex = 6;
            btnLoad.Text = "Tải dữ liệu";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;

            // button1 (Thêm)
            button1.BackColor = Color.FromArgb(25, 135, 84);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(180, 268);
            button1.Name = "button1";
            button1.Size = new Size(148, 38);
            button1.TabIndex = 7;
            button1.Text = "Thêm";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.BackColor = Color.FromArgb(255, 193, 7);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.Black;
            btnUpdate.Location = new Point(16, 318);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(148, 38);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(180, 318);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(148, 38);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            // FormCategoryManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 249, 255);
            ClientSize = new Size(1050, 660);
            Controls.Add(splitMain);
            Controls.Add(panelTopSearch);
            Name = "FormCategoryManagement";
            Text = "Quản lý Danh mục";
            Load += FormCategoryManagement_Load;
            panelTopSearch.ResumeLayout(false);
            panelTopSearch.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            panelDetails.ResumeLayout(false);
            panelDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTopSearch;
        private SplitContainer splitMain;
        private Panel panelDetails;
        private DataGridView dgvCategories;
        private TextBox txtId;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private TextBox txtKeyword;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnLoad;
        private Button button1;
        private Button btnUpdate;
        private Button btnDelete;
        private Button button4;
    }
}
