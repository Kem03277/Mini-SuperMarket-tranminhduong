namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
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
            dgvCategories = new DataGridView();
            txtId = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            txtKeyword = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // dgvCategories
            // 
            dgvCategories.AccessibleName = "";
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(67, 271);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.RowHeadersWidth = 51;
            dgvCategories.Size = new Size(427, 74);
            dgvCategories.TabIndex = 0;
            // 
            // txtId
            // 
            txtId.AccessibleName = "";
            txtId.Location = new Point(67, 112);
            txtId.Name = "txtId";
            txtId.Size = new Size(212, 27);
            txtId.TabIndex = 1;
            txtId.Text = "txtId";
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(305, 112);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(189, 27);
            txtCategoryName.TabIndex = 2;
            txtCategoryName.Text = "txtCategoryName";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(67, 175);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(427, 27);
            txtDescription.TabIndex = 3;
            txtDescription.Text = "txtDescription";
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(67, 238);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(427, 27);
            txtKeyword.TabIndex = 4;
            txtKeyword.Text = "txtKeyword";
            txtKeyword.TextChanged += txtKeyword_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(67, 215);
            label1.Name = "label1";
            label1.Size = new Size(70, 20);
            label1.TabIndex = 5;
            label1.Text = "Tìm kiếm";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Cursor = Cursors.No;
            label2.Location = new Point(67, 152);
            label2.Name = "label2";
            label2.Size = new Size(48, 20);
            label2.TabIndex = 6;
            label2.Text = "Mô tả";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(304, 81);
            label3.Name = "label3";
            label3.Size = new Size(101, 20);
            label3.TabIndex = 7;
            label3.Text = "Tên danh mục";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(66, 83);
            label4.Name = "label4";
            label4.Size = new Size(99, 20);
            label4.TabIndex = 8;
            label4.Text = "Mã danh mục";
            // 
            // FormCategoryManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtKeyword);
            Controls.Add(txtDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(txtId);
            Controls.Add(dgvCategories);
            Name = "FormCategoryManagement";
            Text = "FormCategoryManagement";
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCategories;
        private TextBox txtId;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private TextBox txtKeyword;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}