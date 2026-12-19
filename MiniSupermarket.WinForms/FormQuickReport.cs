using System;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
            this.Load += FormQuickReport_Load;
            btnRunReport.Click += btnRunReport_Click;
        }

        private async void FormQuickReport_Load(object? sender, EventArgs e)
        {
            await LoadReportAsync(dtpReportDate.Value.Date);
        }

        private async void btnRunReport_Click(object? sender, EventArgs e)
        {
            await LoadReportAsync(dtpReportDate.Value.Date);
        }

        private async Task LoadReportAsync(DateTime date)
        {
            try
            {
                string dateStr = date.ToString("yyyy-MM-dd");
                var report = await ApiClientService.Client.GetFromJsonAsync<QuickReportDto>($"reports/daily?date={dateStr}");

                if (report != null)
                {
                    lblTotalOrders.Text = $"{report.TotalOrders:N0}";
                    lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                    lblBestSeller.Text = string.IsNullOrWhiteSpace(report.BestSeller) ? "Chưa có" : report.BestSeller;
                }
            }
            catch (Exception)
            {
                // Trường hợp Backend chưa có endpoint reports/daily
                lblTotalOrders.Text = "0";
                lblTotalRevenue.Text = "0 đ";
                lblBestSeller.Text = "Chưa có dữ liệu";
            }
        }
    }

    public class QuickReportDto
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSeller { get; set; } = string.Empty;
    }
}
