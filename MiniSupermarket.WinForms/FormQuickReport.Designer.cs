namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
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
            this.panelFilter = new System.Windows.Forms.Panel();
            this.btnRunReport = new System.Windows.Forms.Button();
            this.dtpReportDate = new System.Windows.Forms.DateTimePicker();
            this.lblDateCaption = new System.Windows.Forms.Label();
            this.tlpKpiCards = new System.Windows.Forms.TableLayoutPanel();
            this.panelCardOrders = new System.Windows.Forms.Panel();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.panelCardRevenue = new System.Windows.Forms.Panel();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblRevenueTitle = new System.Windows.Forms.Label();
            this.panelCardBestSeller = new System.Windows.Forms.Panel();
            this.lblBestSeller = new System.Windows.Forms.Label();
            this.lblBestSellerTitle = new System.Windows.Forms.Label();
            this.panelFilter.SuspendLayout();
            this.tlpKpiCards.SuspendLayout();
            this.panelCardOrders.SuspendLayout();
            this.panelCardRevenue.SuspendLayout();
            this.panelCardBestSeller.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelFilter
            // 
            this.panelFilter.BackColor = System.Drawing.Color.White;
            this.panelFilter.Controls.Add(this.btnRunReport);
            this.panelFilter.Controls.Add(this.dtpReportDate);
            this.panelFilter.Controls.Add(this.lblDateCaption);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Padding = new System.Windows.Forms.Padding(16);
            this.panelFilter.Size = new System.Drawing.Size(1050, 72);
            this.panelFilter.TabIndex = 0;
            // 
            // lblDateCaption
            // 
            this.lblDateCaption.AutoSize = true;
            this.lblDateCaption.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblDateCaption.Location = new System.Drawing.Point(20, 24);
            this.lblDateCaption.Name = "lblDateCaption";
            this.lblDateCaption.Size = new System.Drawing.Size(142, 19);
            this.lblDateCaption.TabIndex = 0;
            this.lblDateCaption.Text = "Chọn ngày báo cáo:";
            // 
            // dtpReportDate
            // 
            this.dtpReportDate.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpReportDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReportDate.Location = new System.Drawing.Point(176, 20);
            this.dtpReportDate.Name = "dtpReportDate";
            this.dtpReportDate.Size = new System.Drawing.Size(180, 26);
            this.dtpReportDate.TabIndex = 1;
            // 
            // btnRunReport
            // 
            this.btnRunReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnRunReport.FlatAppearance.BorderSize = 0;
            this.btnRunReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunReport.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnRunReport.ForeColor = System.Drawing.Color.White;
            this.btnRunReport.Location = new System.Drawing.Point(374, 17);
            this.btnRunReport.Name = "btnRunReport";
            this.btnRunReport.Size = new System.Drawing.Size(145, 34);
            this.btnRunReport.TabIndex = 2;
            this.btnRunReport.Text = "Xem báo cáo";
            this.btnRunReport.UseVisualStyleBackColor = false;
            // 
            // tlpKpiCards
            // 
            this.tlpKpiCards.ColumnCount = 3;
            this.tlpKpiCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpKpiCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpKpiCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpKpiCards.Controls.Add(this.panelCardOrders, 0, 0);
            this.tlpKpiCards.Controls.Add(this.panelCardRevenue, 1, 0);
            this.tlpKpiCards.Controls.Add(this.panelCardBestSeller, 2, 0);
            this.tlpKpiCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpKpiCards.Location = new System.Drawing.Point(0, 72);
            this.tlpKpiCards.Name = "tlpKpiCards";
            this.tlpKpiCards.Padding = new System.Windows.Forms.Padding(16);
            this.tlpKpiCards.RowCount = 1;
            this.tlpKpiCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpiCards.Size = new System.Drawing.Size(1050, 210);
            this.tlpKpiCards.TabIndex = 1;
            // 
            // panelCardOrders
            // 
            this.panelCardOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.panelCardOrders.Controls.Add(this.lblTotalOrders);
            this.panelCardOrders.Controls.Add(this.lblOrdersTitle);
            this.panelCardOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardOrders.Location = new System.Drawing.Point(24, 24);
            this.panelCardOrders.Margin = new System.Windows.Forms.Padding(8);
            this.panelCardOrders.Name = "panelCardOrders";
            this.panelCardOrders.Padding = new System.Windows.Forms.Padding(16);
            this.panelCardOrders.Size = new System.Drawing.Size(323, 162);
            this.panelCardOrders.TabIndex = 0;
            // 
            // lblOrdersTitle
            // 
            this.lblOrdersTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOrdersTitle.ForeColor = System.Drawing.Color.White;
            this.lblOrdersTitle.Location = new System.Drawing.Point(16, 16);
            this.lblOrdersTitle.Name = "lblOrdersTitle";
            this.lblOrdersTitle.Size = new System.Drawing.Size(291, 32);
            this.lblOrdersTitle.TabIndex = 0;
            this.lblOrdersTitle.Text = "TỔNG SỐ HÓA ĐƠN";
            // 
            // lblTotalOrders
            // 
            this.lblTotalOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalOrders.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblTotalOrders.ForeColor = System.Drawing.Color.White;
            this.lblTotalOrders.Location = new System.Drawing.Point(16, 48);
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Size = new System.Drawing.Size(291, 98);
            this.lblTotalOrders.TabIndex = 1;
            this.lblTotalOrders.Text = "0";
            this.lblTotalOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelCardRevenue
            // 
            this.panelCardRevenue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.panelCardRevenue.Controls.Add(this.lblTotalRevenue);
            this.panelCardRevenue.Controls.Add(this.lblRevenueTitle);
            this.panelCardRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardRevenue.Location = new System.Drawing.Point(363, 24);
            this.panelCardRevenue.Margin = new System.Windows.Forms.Padding(8);
            this.panelCardRevenue.Name = "panelCardRevenue";
            this.panelCardRevenue.Padding = new System.Windows.Forms.Padding(16);
            this.panelCardRevenue.Size = new System.Drawing.Size(323, 162);
            this.panelCardRevenue.TabIndex = 1;
            // 
            // lblRevenueTitle
            // 
            this.lblRevenueTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRevenueTitle.ForeColor = System.Drawing.Color.White;
            this.lblRevenueTitle.Location = new System.Drawing.Point(16, 16);
            this.lblRevenueTitle.Name = "lblRevenueTitle";
            this.lblRevenueTitle.Size = new System.Drawing.Size(291, 32);
            this.lblRevenueTitle.TabIndex = 0;
            this.lblRevenueTitle.Text = "TỔNG DOANH THU";
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalRevenue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.White;
            this.lblTotalRevenue.Location = new System.Drawing.Point(16, 48);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(291, 98);
            this.lblTotalRevenue.TabIndex = 1;
            this.lblTotalRevenue.Text = "0 đ";
            this.lblTotalRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelCardBestSeller
            // 
            this.panelCardBestSeller.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(126)))), ((int)(((byte)(20)))));
            this.panelCardBestSeller.Controls.Add(this.lblBestSeller);
            this.panelCardBestSeller.Controls.Add(this.lblBestSellerTitle);
            this.panelCardBestSeller.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardBestSeller.Location = new System.Drawing.Point(702, 24);
            this.panelCardBestSeller.Margin = new System.Windows.Forms.Padding(8);
            this.panelCardBestSeller.Name = "panelCardBestSeller";
            this.panelCardBestSeller.Padding = new System.Windows.Forms.Padding(16);
            this.panelCardBestSeller.Size = new System.Drawing.Size(324, 162);
            this.panelCardBestSeller.TabIndex = 2;
            // 
            // lblBestSellerTitle
            // 
            this.lblBestSellerTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBestSellerTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBestSellerTitle.ForeColor = System.Drawing.Color.White;
            this.lblBestSellerTitle.Location = new System.Drawing.Point(16, 16);
            this.lblBestSellerTitle.Name = "lblBestSellerTitle";
            this.lblBestSellerTitle.Size = new System.Drawing.Size(292, 32);
            this.lblBestSellerTitle.TabIndex = 0;
            this.lblBestSellerTitle.Text = "MẶT HÀNG BÁN CHẠY NHẤT";
            // 
            // lblBestSeller
            // 
            this.lblBestSeller.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBestSeller.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBestSeller.ForeColor = System.Drawing.Color.White;
            this.lblBestSeller.Location = new System.Drawing.Point(16, 48);
            this.lblBestSeller.Name = "lblBestSeller";
            this.lblBestSeller.Size = new System.Drawing.Size(292, 98);
            this.lblBestSeller.TabIndex = 1;
            this.lblBestSeller.Text = "Chưa có dữ liệu";
            this.lblBestSeller.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormQuickReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1050, 660);
            this.Controls.Add(this.tlpKpiCards);
            this.Controls.Add(this.panelFilter);
            this.Name = "FormQuickReport";
            this.Text = "Báo cáo Doanh thu Nhanh";
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.tlpKpiCards.ResumeLayout(false);
            this.panelCardOrders.ResumeLayout(false);
            this.panelCardRevenue.ResumeLayout(false);
            this.panelCardBestSeller.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.Label lblDateCaption;
        private System.Windows.Forms.DateTimePicker dtpReportDate;
        private System.Windows.Forms.Button btnRunReport;
        private System.Windows.Forms.TableLayoutPanel tlpKpiCards;
        private System.Windows.Forms.Panel panelCardOrders;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Panel panelCardRevenue;
        private System.Windows.Forms.Label lblRevenueTitle;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Panel panelCardBestSeller;
        private System.Windows.Forms.Label lblBestSellerTitle;
        private System.Windows.Forms.Label lblBestSeller;
    }
}
