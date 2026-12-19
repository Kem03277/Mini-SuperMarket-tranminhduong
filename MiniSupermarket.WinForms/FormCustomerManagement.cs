
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        // Cấu hình HttpClient kèm JWT Token
        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7123/api/")
            };

            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        SessionManager.JwtToken
                    );
            }

            return client;
        }

        public FormCustomerManagement()
        {
            InitializeComponent();
        }

        // Tự động tải danh sách và phân quyền khi mở Form
        private async void FormCustomerManagement_Load(
            object sender,
            EventArgs e)
        {
            // Chỉ Admin mới được phép xóa khách hàng; Admin và Cashier được phép cập nhật
            if (SessionManager.CurrentRole != "Admin" && SessionManager.CurrentRole != "Cashier")
            {
                btnUpdate.Visible = false;
            }

            if (SessionManager.CurrentRole != "Admin")
            {
                btnDelete.Visible = false;
                txtRewardPoints.Enabled = false;
                cboMembershipRank.Enabled = false;
            }

            // Hiển thị thông tin vai trò đang đăng nhập trên tiêu đề Form
            this.Text =
                $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";

            await LoadCustomersAsync();
        }

        // GET: Lấy danh sách khách hàng
        private async Task LoadCustomersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();

                var customers =
                    await client.GetFromJsonAsync<List<CustomerDto>>(
                        "customers"
                    );

                dgvCustomers.DataSource = customers;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối Server: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Nút tải lại danh sách
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        // Click dòng DataGridView để hiển thị thông tin
        private void dgvCustomers_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];

                txtCustomerId.Text =
                    row.Cells["CustomerId"].Value?.ToString() ?? "";

                txtCustomerName.Text =
                    row.Cells["CustomerName"].Value?.ToString() ?? "";

                txtPhoneNumber.Text =
                    row.Cells["PhoneNumber"].Value?.ToString() ?? "";

                txtAddress.Text =
                    row.Cells["Address"].Value?.ToString() ?? "";

                txtRewardPoints.Text =
                    row.Cells["RewardPoints"].Value?.ToString() ?? "0";

                cboMembershipRank.Text =
                    row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
            }
        }

        // POST: Thêm khách hàng
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            int.TryParse(txtRewardPoints.Text, out int points);

            var newCustomer = new
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(
                    cboMembershipRank.Text
                ) ? "Chuẩn" : cboMembershipRank.Text
            };

            try
            {
                using var client = GetAuthenticatedClient();

                var response = await client.PostAsJsonAsync(
                    "customers",
                    newCustomer
                );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Thêm khách hàng mới thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(
                        "Thêm mới thất bại! Kiểm tra lại thông tin hoặc số điện thoại bị trùng.",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thêm khách hàng: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // PUT: Cập nhật khách hàng
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin" && SessionManager.CurrentRole != "Cashier")
            {
                MessageBox.Show(
                    "Bạn không có quyền cập nhật khách hàng!",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần sửa!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Mã khách hàng không hợp lệ!");
                return;
            }

            int.TryParse(txtRewardPoints.Text, out int points);

            var updateCustomer = new
            {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(
                    cboMembershipRank.Text
                ) ? "Chuẩn" : cboMembershipRank.Text
            };

            try
            {
                using var client = GetAuthenticatedClient();

                var response = await client.PutAsJsonAsync(
                    $"customers/{id}",
                    updateCustomer
                );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Cập nhật khách hàng thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(
                        "Cập nhật thất bại!",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // DELETE: Xóa khách hàng (Chỉ Admin)
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            // Kiểm tra quyền trước khi xóa
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show(
                    "Bạn không có quyền xóa khách hàng! Chỉ Admin mới được thực hiện.",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần xóa!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Mã khách hàng không hợp lệ!");
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa khách hàng ID = {id}?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using var client = GetAuthenticatedClient();

                    var response = await client.DeleteAsync(
                        $"customers/{id}"
                    );

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show(
                            "Xóa khách hàng thành công!",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        await LoadCustomersAsync();
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Xóa thất bại!",
                            "Lỗi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Lỗi xóa khách hàng: " + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        // SEARCH: Tìm kiếm theo tên hoặc số điện thoại
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();

                var result =
                    await client.GetFromJsonAsync<List<CustomerDto>>(
                        $"customers/search?keyword={Uri.EscapeDataString(keyword)}"
                    );

                dgvCustomers.DataSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm khách hàng: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // Xóa trắng các ô nhập liệu
        private void ClearInputs()
        {
            txtCustomerId.Text = "";
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            txtAddress.Text = "";
            txtRewardPoints.Text = "0";

            if (cboMembershipRank.Items.Count > 0)
            {
                cboMembershipRank.SelectedIndex = 0;
            }
            else
            {
                cboMembershipRank.Text = "Chuẩn";
            }
        }
    }

    // DTO nhận dữ liệu JSON từ API
    public class CustomerDto
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Address { get; set; }

        public int RewardPoints { get; set; }

        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
