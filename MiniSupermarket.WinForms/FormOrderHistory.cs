using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrderHistory : Form
    {
        private List<OrderSummaryDto> _allOrders = new();

        public FormOrderHistory()
        {
            InitializeComponent();
        }

        private async void FormOrderHistory_Load(object sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                _allOrders = await ApiClientService.Client.GetFromJsonAsync<List<OrderSummaryDto>>("orders") ?? new List<OrderSummaryDto>();
                dgvOrders.DataSource = null;
                dgvOrders.DataSource = _allOrders;
                dgvOrderDetails.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            txtKeyword.Clear();
            await LoadOrdersAsync();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                dgvOrders.DataSource = null;
                dgvOrders.DataSource = _allOrders;
                return;
            }

            var filtered = _allOrders
                .Where(o => o.OrderCode.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                         || o.CashierUsername.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                         || o.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            dgvOrders.DataSource = null;
            dgvOrders.DataSource = filtered;
        }

        private async void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var value = dgvOrders.Rows[e.RowIndex].Cells["OrderId"].Value;
            if (value == null || !int.TryParse(value.ToString(), out int orderId)) return;

            try
            {
                var details = await ApiClientService.Client.GetFromJsonAsync<List<OrderDetailDto>>($"orders/{orderId}/details") ?? new List<OrderDetailDto>();
                dgvOrderDetails.DataSource = null;
                dgvOrderDetails.DataSource = details;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class OrderSummaryDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string CashierUsername { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPoints { get; set; }
    }

    public class OrderDetailDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}
