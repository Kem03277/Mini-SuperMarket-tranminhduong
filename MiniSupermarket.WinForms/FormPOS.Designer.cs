namespace MiniSupermarket.WinForms
{
    partial class FormPOS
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
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.panelBarcodeBar = new System.Windows.Forms.Panel();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.lblBarcodeHint = new System.Windows.Forms.Label();
            this.panelCheckout = new System.Windows.Forms.Panel();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.lblChange = new System.Windows.Forms.Label();
            this.lblChangeCaption = new System.Windows.Forms.Label();
            this.txtCashReceived = new System.Windows.Forms.TextBox();
            this.lblCashCaption = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.txtCustomerPhone = new System.Windows.Forms.TextBox();
            this.lblCustomerCaption = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.panelBarcodeBar.SuspendLayout();
            this.panelCheckout.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainerMain
            // 
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(0, 0);
            this.splitContainerMain.Name = "splitContainerMain";
            // 
            // splitContainerMain.Panel1 (65%)
            // 
            this.splitContainerMain.Panel1.Controls.Add(this.dgvCart);
            this.splitContainerMain.Panel1.Controls.Add(this.panelBarcodeBar);
            this.splitContainerMain.Panel1.Padding = new System.Windows.Forms.Padding(12);
            // 
            // splitContainerMain.Panel2 (35%)
            // 
            this.splitContainerMain.Panel2.Controls.Add(this.panelCheckout);
            this.splitContainerMain.Panel2.Padding = new System.Windows.Forms.Padding(0, 12, 12, 12);
            this.splitContainerMain.Size = new System.Drawing.Size(1050, 660);
            this.splitContainerMain.SplitterDistance = 682;
            this.splitContainerMain.TabIndex = 0;
            // 
            // panelBarcodeBar
            // 
            this.panelBarcodeBar.BackColor = System.Drawing.Color.White;
            this.panelBarcodeBar.Controls.Add(this.txtBarcode);
            this.panelBarcodeBar.Controls.Add(this.lblBarcodeHint);
            this.panelBarcodeBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBarcodeBar.Location = new System.Drawing.Point(12, 12);
            this.panelBarcodeBar.Name = "panelBarcodeBar";
            this.panelBarcodeBar.Padding = new System.Windows.Forms.Padding(10);
            this.panelBarcodeBar.Size = new System.Drawing.Size(658, 70);
            this.panelBarcodeBar.TabIndex = 0;
            // 
            // lblBarcodeHint
            // 
            this.lblBarcodeHint.AutoSize = true;
            this.lblBarcodeHint.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBarcodeHint.Location = new System.Drawing.Point(10, 8);
            this.lblBarcodeHint.Name = "lblBarcodeHint";
            this.lblBarcodeHint.Size = new System.Drawing.Size(185, 17);
            this.lblBarcodeHint.TabIndex = 0;
            this.lblBarcodeHint.Text = "Quét mã vạch (nhấn Enter):";
            // 
            // txtBarcode
            // 
            this.txtBarcode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBarcode.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtBarcode.Location = new System.Drawing.Point(10, 30);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.PlaceholderText = "Nhập hoặc quét mã Barcode...";
            this.txtBarcode.Size = new System.Drawing.Size(635, 29);
            this.txtBarcode.TabIndex = 1;
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);
            // 
            // dgvCart
            // 
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.Location = new System.Drawing.Point(12, 82);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(658, 566);
            this.dgvCart.TabIndex = 1;
            // 
            // panelCheckout
            // 
            this.panelCheckout.BackColor = System.Drawing.Color.White;
            this.panelCheckout.Controls.Add(this.btnClearCart);
            this.panelCheckout.Controls.Add(this.btnCheckout);
            this.panelCheckout.Controls.Add(this.lblChange);
            this.panelCheckout.Controls.Add(this.lblChangeCaption);
            this.panelCheckout.Controls.Add(this.txtCashReceived);
            this.panelCheckout.Controls.Add(this.lblCashCaption);
            this.panelCheckout.Controls.Add(this.lblTotalAmount);
            this.panelCheckout.Controls.Add(this.lblTotalCaption);
            this.panelCheckout.Controls.Add(this.lblCustomerName);
            this.panelCheckout.Controls.Add(this.txtCustomerPhone);
            this.panelCheckout.Controls.Add(this.lblCustomerCaption);
            this.panelCheckout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCheckout.Location = new System.Drawing.Point(0, 12);
            this.panelCheckout.Name = "panelCheckout";
            this.panelCheckout.Padding = new System.Windows.Forms.Padding(16);
            this.panelCheckout.Size = new System.Drawing.Size(352, 636);
            this.panelCheckout.TabIndex = 0;
            // 
            // lblCustomerCaption
            // 
            this.lblCustomerCaption.AutoSize = true;
            this.lblCustomerCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCustomerCaption.Location = new System.Drawing.Point(16, 18);
            this.lblCustomerCaption.Name = "lblCustomerCaption";
            this.lblCustomerCaption.Size = new System.Drawing.Size(170, 19);
            this.lblCustomerCaption.TabIndex = 0;
            this.lblCustomerCaption.Text = "SĐT Khách hàng thân thiết:";
            // 
            // txtCustomerPhone
            // 
            this.txtCustomerPhone.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCustomerPhone.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCustomerPhone.Location = new System.Drawing.Point(16, 42);
            this.txtCustomerPhone.Name = "txtCustomerPhone";
            this.txtCustomerPhone.PlaceholderText = "Nhập SĐT tích điểm...";
            this.txtCustomerPhone.Size = new System.Drawing.Size(320, 27);
            this.txtCustomerPhone.TabIndex = 1;
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblCustomerName.ForeColor = System.Drawing.Color.DimGray;
            this.lblCustomerName.Location = new System.Drawing.Point(16, 76);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(102, 19);
            this.lblCustomerName.TabIndex = 2;
            this.lblCustomerName.Text = "Khách vãng lai";
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.AutoSize = true;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalCaption.Location = new System.Drawing.Point(16, 130);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Size = new System.Drawing.Size(166, 20);
            this.lblTotalCaption.TabIndex = 3;
            this.lblTotalCaption.Text = "TỔNG TIỀN THANH TOÁN:";
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblTotalAmount.Location = new System.Drawing.Point(16, 156);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(320, 48);
            this.lblTotalAmount.TabIndex = 4;
            this.lblTotalAmount.Text = "0 đ";
            this.lblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCashCaption
            // 
            this.lblCashCaption.AutoSize = true;
            this.lblCashCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCashCaption.Location = new System.Drawing.Point(16, 230);
            this.lblCashCaption.Name = "lblCashCaption";
            this.lblCashCaption.Size = new System.Drawing.Size(113, 19);
            this.lblCashCaption.TabIndex = 5;
            this.lblCashCaption.Text = "Tiền khách đưa:";
            // 
            // txtCashReceived
            // 
            this.txtCashReceived.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCashReceived.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.txtCashReceived.Location = new System.Drawing.Point(16, 254);
            this.txtCashReceived.Name = "txtCashReceived";
            this.txtCashReceived.Size = new System.Drawing.Size(320, 31);
            this.txtCashReceived.TabIndex = 6;
            this.txtCashReceived.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCashReceived.TextChanged += new System.EventHandler(this.txtCashReceived_TextChanged);
            // 
            // lblChangeCaption
            // 
            this.lblChangeCaption.AutoSize = true;
            this.lblChangeCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChangeCaption.Location = new System.Drawing.Point(16, 305);
            this.lblChangeCaption.Name = "lblChangeCaption";
            this.lblChangeCaption.Size = new System.Drawing.Size(134, 19);
            this.lblChangeCaption.TabIndex = 7;
            this.lblChangeCaption.Text = "Tiền thừa trả khách:";
            // 
            // lblChange
            // 
            this.lblChange.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblChange.Location = new System.Drawing.Point(16, 330);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(320, 34);
            this.lblChange.TabIndex = 8;
            this.lblChange.Text = "0 đ";
            this.lblChange.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnCheckout
            // 
            this.btnCheckout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnCheckout.FlatAppearance.BorderSize = 0;
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCheckout.ForeColor = System.Drawing.Color.White;
            this.btnCheckout.Location = new System.Drawing.Point(16, 498);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(320, 54);
            this.btnCheckout.TabIndex = 9;
            this.btnCheckout.Text = "THANH TOÁN (F9)";
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);
            // 
            // btnClearCart
            // 
            this.btnClearCart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnClearCart.FlatAppearance.BorderSize = 0;
            this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnClearCart.ForeColor = System.Drawing.Color.White;
            this.btnClearCart.Location = new System.Drawing.Point(16, 566);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(320, 44);
            this.btnClearCart.TabIndex = 10;
            this.btnClearCart.Text = "HỦY GIỎ HÀNG";
            this.btnClearCart.UseVisualStyleBackColor = false;
            // 
            // FormPOS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1050, 660);
            this.Controls.Add(this.splitContainerMain);
            this.Name = "FormPOS";
            this.Text = "Quầy Bán Hàng (POS)";
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.panelBarcodeBar.ResumeLayout(false);
            this.panelBarcodeBar.PerformLayout();
            this.panelCheckout.ResumeLayout(false);
            this.panelCheckout.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.Panel panelBarcodeBar;
        private System.Windows.Forms.Label lblBarcodeHint;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.Panel panelCheckout;
        private System.Windows.Forms.Label lblCustomerCaption;
        private System.Windows.Forms.TextBox txtCustomerPhone;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label lblCashCaption;
        private System.Windows.Forms.TextBox txtCashReceived;
        private System.Windows.Forms.Label lblChangeCaption;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.Button btnClearCart;
    }
}
