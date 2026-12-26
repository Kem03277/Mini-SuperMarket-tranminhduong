# 🛒 HỆ THỐNG QUẢN LÝ BÁN HÀNG – BÁCH HÓA MINI HỒNG PHÁT

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Đề tài:** Nghiên cứu và Phát triển Phần mềm Bán hàng Doanh nghiệp quy mô nhỏ với .NET Core – Bách hóa Mini Hồng Phát  
> **Bài thực hành:** Lab 5 – ADO.NET Nâng cao (`MySqlConnector`), Stored Procedure & Giao dịch POS Checkout chuẩn ACID (`MySqlTransaction`).

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server & ADO.NET)

Giải pháp mở rộng từ nền tảng Lab 4 gồm 3 project trong cùng Solution `Mini-SuperMarket-tranminhduong`:

- **`MiniSupermarket_Lab05/Lab05_Tiet1_AdoNet` (Console App – .NET 8.0):** Project thực hành ADO.NET thuần (`MySqlConnection`, `MySqlCommand`, `MySqlDataReader`, `MySqlTransaction`) cho **Tiết 1** và **Tiết 4**.
- **`MiniSupermarket.API` (Backend – .NET 8.0):** ASP.NET Core Web API kết hợp **Entity Framework Core** (CRUD danh mục, khách hàng, tài khoản...) và **ADO.NET thuần (`MySqlConnector`)** cho các tác vụ hiệu năng cao (quét mã vạch POS, báo cáo Stored Procedure, giao dịch Checkout đa bảng chuẩn ACID).
- **`MiniSupermarket.WinForms` (Frontend Client – .NET 8.0):** Ứng dụng Windows Forms kiến trúc Single-Form Shell (`FormMainShell`) tông màu **Sky Blue**.

```text
┌──────────────────────────────────────────────────────────┐
│  Lab05_Tiet1_AdoNet (Console)   │  MiniSupermarket.WinForms │
│  - Bai1 (ExecuteScalar)         │  - FormMainShell          │
│  - Bai2 (ExecuteNonQuery)       │  - FormPOS / Category /   │
│  - Bai3 (MySqlDataReader)       │    Product / Customer /   │
│  - Bai4 (Transaction Rollback)  │    OrderHistory / User    │
└────────────────┬────────────────┴──────────────┬─────────┘
                 │ ADO.NET                       │ HTTP / RESTful API
                 │                               ▼
                 │            ┌────────────────────────────┐
                 │            │    MiniSupermarket.API     │
                 │            │  - AdoProductController    │
                 │            │  - ReportsController       │
                 │            │  - CheckoutController      │
                 │            └──────────────┬─────────────┘
                 │                           │ MySqlConnector
                 ▼                           ▼
┌──────────────────────────────────────────────────────────┐
│              MySQL / MariaDB (XAMPP - Port 3306)         │
│              Database: tranminhduong_minimarket          │
│              Stored Procedure: sp_GetRevenueByCashier    │
└──────────────────────────────────────────────────────────┘
```

---

## 📚 2. Tổng hợp Nội dung Thực hành 5 Tiết (Lab 5)

### Tiết 1: Kiến trúc ADO.NET Căn bản (`Lab05_Tiet1_AdoNet`)
- **`Bai1_DemSanPham_Scalar.cs`**: Dùng `ExecuteScalar()` đếm tổng số mặt hàng trong bảng `Products`.
- **`Bai2_CapNhatTonKho_NonQuery.cs`**: Dùng `ExecuteNonQuery()` và tham số hóa `@Stock`, `@Id` (chống SQL Injection) để cập nhật tồn kho.
- **`Bai3_DocDanhSach_DataReader.cs`**: Dùng `MySqlDataReader` đọc tuần tự danh sách sản phẩm hiệu năng cao.

### Tiết 2: Tra cứu Mã vạch Siêu tốc & Mô hình Ngắt kết nối (`AdoProductController.cs`)
- **Connected Mode (`MySqlDataReader`)**: Đọc trực tiếp 1 dòng sản phẩm theo mã vạch (`GET /api/ado-products/barcode/{barcode}`), giải phóng kết nối ngay sau khi đọc.
- **Disconnected Mode (`MySqlDataAdapter` + `DataTable`)**: Nạp toàn bộ bảng `Products` vào bộ nhớ RAM qua `adapter.Fill(productTable)` (`GET /api/ado-products/disconnected-cache`), kết nối DB tự động đóng ngay sau khi `Fill()` hoàn tất.
- **Bài tập mở rộng 2.1 & 2.2**: Lọc sản phẩm tồn kho thấp (`filter-stock`) và đếm số sản phẩm theo danh mục (`count-by-category`).

### Tiết 3: Stored Procedure & Báo cáo Doanh thu Ca bán (`ReportsController.cs`)
- Tạo Stored Procedure **`sp_GetRevenueByCashier`** trên MySQL (`Scripts/sp_GetRevenueByCashier.sql`) để tổng hợp `TotalOrders`, `TotalRevenue`, `TotalPointsAwarded` theo từng `CashierUsername`.
- Gọi thủ tục từ C# bằng `command.CommandType = CommandType.StoredProcedure` kết hợp `MySqlDataReader` ánh xạ sang `CashierRevenueDto` (`DBNull.Value` an toàn).

### Tiết 4: Chuẩn ACID & Điều khiển Giao dịch (`Bai4_ThuNghiemTransaction_Rollback.cs`)
- **4 đặc tính ACID**:
  - **A – Atomicity**: Toàn bộ thao tác là một khối thống nhất ("tất cả hoặc không có gì").
  - **C – Consistency**: CSDL luôn chuyển từ trạng thái hợp lệ này sang trạng thái hợp lệ khác.
  - **I – Isolation**: Các giao dịch đồng thời không nhìn thấy dữ liệu tạm chưa Commit của nhau.
  - **D – Durability**: Khi đã `Commit()`, dữ liệu được ghi vĩnh viễn xuống ổ đĩa.
- Kiểm chứng trực quan cơ chế `BeginTransaction()` → lỗi giả lập hết hàng → `Rollback()` hoàn trả nguyên vẹn tồn kho SP ID `1`.

### Tiết 5: API Thanh toán POS Đa bảng bọc trong Transaction (`CheckoutController.cs`)
- **`POST /api/Checkout`**: Thực thi chuỗi 4 bước khép kín trong `MySqlTransaction`:
  1. Tạo hóa đơn mới trong `Orders` và lấy ID vừa sinh (`SELECT LAST_INSERT_ID()`).
  2. Kiểm tra tồn kho từng sản phẩm; nếu `currentStock < item.Quantity` → ném `InvalidOperationException` kích hoạt `Rollback()`.
  3. Lưu chi tiết từng dòng vào `OrderDetails` và trừ `StockQuantity` trong `Products`.
  4. Cộng điểm tích lũy (`1 điểm / 10.000đ`) vào `Customers`.
- **`DELETE /api/Checkout/cancel/{orderId}`**: Hủy hóa đơn trong `MySqlTransaction` — hoàn trả tồn kho `Products`, khấu trừ điểm thưởng `Customers`, xóa `OrderDetails` rồi xóa `Orders`.

---

## 🧩 3. Danh sách các API Endpoints Mới (Lab 5)

| STT | Controller | Method & Endpoint | Chức năng | Công nghệ ADO.NET |
|---:|---|---|---|---|
| 1 | `AdoProductController` | `GET /api/ado-products/barcode/{barcode}` | Tra cứu sản phẩm theo mã vạch | `MySqlDataReader` |
| 2 | `AdoProductController` | `GET /api/ado-products/disconnected-cache` | Nạp danh sách sản phẩm lưu đệm trên RAM | `MySqlDataAdapter` + `DataTable` |
| 3 | `AdoProductController` | `GET /api/ado-products/filter-stock?minStock=50` | Lọc sản phẩm có tồn kho `<= minStock` | `MySqlDataReader` |
| 4 | `AdoProductController` | `GET /api/ado-products/count-by-category` | Đếm số lượng sản phẩm theo từng danh mục | `MySqlDataAdapter` + `DataTable` |
| 5 | `ReportsController` | `GET /api/Reports/revenue-by-cashier` | Báo cáo doanh thu theo thu ngân | `CommandType.StoredProcedure` |
| 6 | `CheckoutController` | `POST /api/Checkout` | Thanh toán POS đa bảng chuẩn ACID | `MySqlTransaction` (`Commit` / `Rollback`) |
| 7 | `CheckoutController` | `DELETE /api/Checkout/cancel/{orderId}` | Hủy đơn hàng & hoàn trả tồn kho, điểm | `MySqlTransaction` (`Commit` / `Rollback`) |

---

## 📂 4. Cấu trúc Solution

```text
Mini-SuperMarket-tranminhduong/
│
├── MiniSupermarket_Lab05/
│   └── Lab05_Tiet1_AdoNet/
│       ├── Exercises/
│       │   ├── Bai1_DemSanPham_Scalar.cs
│       │   ├── Bai2_CapNhatTonKho_NonQuery.cs
│       │   ├── Bai3_DocDanhSach_DataReader.cs
│       │   └── Bai4_ThuNghiemTransaction_Rollback.cs
│       ├── Lab05_Tiet1_AdoNet.csproj
│       └── Program.cs
│
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── AdoProductController.cs    # Tiết 2: DataReader & DataTable Cache
│   │   ├── AuthController.cs          # Đăng nhập & cấp JWT
│   │   ├── CategoriesController.cs    # CRUD Danh mục
│   │   ├── CheckoutController.cs      # Tiết 5: Thanh toán & Hủy đơn ACID
│   │   ├── CustomersController.cs     # CRUD Khách hàng
│   │   ├── OrdersController.cs        # Xem đơn hàng & POS Checkout
│   │   ├── ProductsController.cs      # CRUD Sản phẩm
│   │   ├── ReportsController.cs       # Tiết 3: Gọi Stored Procedure báo cáo
│   │   └── UsersController.cs         # Quản trị tài khoản
│   ├── Models/
│   │   ├── CashierRevenueDto.cs       # Tiết 3: DTO báo cáo thu ngân
│   │   ├── CheckoutDtos.cs            # Tiết 5: DTO thanh toán POS
│   │   └── ...                        # Category, Customer, Product, User, Order, OrderDetail
│   ├── Scripts/
│   │   └── sp_GetRevenueByCashier.sql # Script tạo Stored Procedure trên MySQL
│   ├── Data/
│   │   └── SupermarketDbContext.cs
│   ├── appsettings.json
│   └── Program.cs
│
├── MiniSupermarket.WinForms/
│   ├── FormLogin.cs / FormMainShell.cs
│   ├── FormPOS.cs / FormOrderHistory.cs
│   ├── FormCategoryManagement.cs / FormProductManagement.cs
│   ├── FormCustomerManagement.cs / FormQuickReport.cs / FormUserManagement.cs
│   └── SessionManager.cs
│
└── README.md
```

---

## 🧪 5. Hướng dẫn Chạy & Kiểm thử Lab 5

### 5.1. Chuẩn bị Cơ sở dữ liệu (MySQL XAMPP)
1. Mở **XAMPP Control Panel** → **Start** dịch vụ **Apache** và **MySQL** (Port `3306`).
2. Vào `http://localhost/phpmyadmin` → chọn Database **`tranminhduong_minimarket`**.
3. Mở tab **SQL**, chạy nội dung file `MiniSupermarket.API/Scripts/sp_GetRevenueByCashier.sql` để tạo Stored Procedure **`sp_GetRevenueByCashier`**.

### 5.2. Kiểm thử Tiết 1 & Tiết 4 (Console App)
1. Chuột phải vào **`Lab05_Tiet1_AdoNet`** → **Set as Startup Project** → nhấn **`F5`**.
2. Chọn lần lượt các mục **`1`**, **`2`**, **`3`** (Tiết 1) và **`4`** (Tiết 4 kiểm chứng `Rollback()`).

### 5.3. Kiểm thử Tiết 2, Tiết 3 & Tiết 5 (Swagger UI)
1. Chuột phải vào **`MiniSupermarket.API`** → **Set as Startup Project** → nhấn **`F5`** (Swagger mở tại `https://localhost:7123/swagger`).
2. **Tiết 2 (`AdoProduct`)**:
   - `GET /api/ado-products/barcode/893456789101` → `200 OK`; thử `999999999999` → `404 Not Found`.
   - `GET /api/ado-products/disconnected-cache` → `200 OK` trả về dữ liệu nạp trên RAM.
3. **Tiết 3 (`Reports`)**:
   - `GET /api/Reports/revenue-by-cashier` → `200 OK` thống kê doanh thu theo thu ngân.
4. **Tiết 5 (`Checkout`)**:
   - **Commit (`200 OK`)**: `POST /api/Checkout` với số lượng hợp lệ → tạo đơn mới, trừ tồn kho, cộng điểm khách hàng.
   - **Rollback (`400 BadRequest`)**: `POST /api/Checkout` với `quantity: 999` → tự động hoàn tác sạch, không sinh hóa đơn rác, tồn kho sản phẩm trước đó giữ nguyên.
   - **Hủy đơn (`200 OK`)**: `DELETE /api/Checkout/cancel/{orderId}` → xóa đơn, cộng trả tồn kho và trừ lại điểm thưởng.

---

## 👨‍💻 6. Tác giả

- **Họ tên sinh viên:** Trần Minh Dương
- **Mã sinh viên:** 2124110223
- **Lớp học phần:** CCQ2411E
