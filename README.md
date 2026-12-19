# 🛒 HỆ THỐNG QUẢN LÝ BÁN HÀNG – BÁCH HÓA MINI HỒNG PHÁT

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Đề tài:** Nghiên cứu và Phát triển Phần mềm Bán hàng Doanh nghiệp quy mô nhỏ với .NET Core – Bách hóa Mini Hồng Phát  
> **Bài thực hành:** Lab 4 – Thiết kế Kiến trúc Giao diện WinForms Shell (Single-Form Shell), Nhúng Form Động & Phân quyền RBAC (`Admin` / `Cashier` / `Warehouse`).

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Giải pháp gồm 2 project độc lập trong cùng Solution `Mini-SuperMarket-tranminhduong`:

- **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API (.NET 8.0), kết nối MySQL qua Entity Framework Core (`SupermarketDbContext`), xác thực JWT Bearer Token và phân quyền theo Role (`Admin`, `Cashier`, `Warehouse`).
- **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) sử dụng kiến trúc **Single-Form Shell** (`FormMainShell`) với tông màu chủ đạo **Sky Blue**, nạp động các Form con vào vùng làm việc trung tâm và giao tiếp API qua `ApiClientService.Client` (`HttpClient` tự động gắn JWT Token).

```text
┌──────────────────────────────────────────────────────────┐
│                  MiniSupermarket.WinForms                │
│                                                          │
│  FormLogin ──► FormMainShell (Single-Form Shell)         │
│                   ├── FormPOS (Bán hàng POS)             │
│                   ├── FormCategoryManagement             │
│                   ├── FormProductManagement              │
│                   ├── FormCustomerManagement             │
│                   ├── FormQuickReport (Báo cáo nhanh)    │
│                   └── FormUserManagement (Tài khoản)     │
└────────────────────────────┬─────────────────────────────┘
                             │ HTTP / RESTful API (JWT Bearer)
                             ▼
┌──────────────────────────────────────────────────────────┐
│                    MiniSupermarket.API                   │
│                                                          │
│  AuthController | CategoriesController | CustomersCtrl   │
│  ProductsController | UsersController | OrdersController │
│  ReportsController  ──► SupermarketDbContext (EF Core)   │
└────────────────────────────┬─────────────────────────────┘
                             │ Pomelo.EntityFrameworkCore.MySql
                             ▼
┌──────────────────────────────────────────────────────────┐
│              MySQL / MariaDB (Port 3306)                 │
│              Database: TranMinhDuong_minimarket          │
└──────────────────────────────────────────────────────────┘
```

---

## 🖥️ 2. Kiến trúc Giao diện Single-Form Shell (`FormMainShell.cs`)

Thay vì mở nhiều cửa sổ rời rạc, `FormMainShell` (`1280x720`, `CenterScreen`) tổ chức thành 1 khung làm việc duy nhất gồm 3 phân vùng:

```text
┌─────────────────────────────────────────────────────────────────────────┐
│                       Bách hóa Mini Hồng Phát                           │
├────────────────────┬────────────────────────────────────────────────────┤
│ panelSidebar       │ panelTopHeader (Height = 60, White)                │
│ (Width = 230,      │  lblTitle (Trái)       lblUserInfo (Phải)          │
│  Sky Blue)         ├────────────────────────────────────────────────────┤
│                    │                                                    │
│ - 🛒 Bách hóa Mini │ panelMainContent (Dock = Fill, Sky Tint)           │
│      Hồng Phát     │                                                    │
│ - btnPOS           │  [Vùng nhúng động các Form con]                    │
│ - btnCategory      │  (TopLevel = false, FormBorderStyle = None,        │
│ - btnProduct       │   Dock = Fill)                                     │
│ - btnCustomer      │                                                    │
│ - btnReports       │                                                    │
│ - btnUserManage    │                                                    │
│ ────────────────── │                                                    │
│ - panelUserFooter  │                                                    │
│   (btnLogout)      │                                                    │
└────────────────────┴────────────────────────────────────────────────────┘
```

### Cơ chế nhúng Form động & Điều hướng

- **`OpenChildForm(Form childForm, string screenTitle, Button senderButton)`**:
  1. Đóng Form con đang mở (`_activeForm.Close()`) để giải phóng bộ nhớ.
  2. Gọi `HighlightActiveButton(senderButton)` để tô màu Sky Blue đậm cho nút đang chọn.
  3. Thiết lập `TopLevel = false`, `FormBorderStyle = FormBorderStyle.None`, `Dock = DockStyle.Fill`.
  4. Xóa control cũ trong `panelMainContent`, thêm `childForm` và đồng bộ tiêu đề `lblTitle`.
- **`btnLogout_Click`**: Xóa `JwtToken`, `CurrentUsername`, `CurrentRole` trong `SessionManager` và quay lại `FormLogin`.

---

## 🧩 3. Danh sách các Form Chức năng Động (Child Forms)

| STT | Tên Form                 | Chức năng chính                                                                                        | API sử dụng                                                        |
| --: | ------------------------ | ------------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------ |
|   1 | `FormLogin`              | Đăng nhập hệ thống, có checkbox `Hiện mật khẩu`, lưu JWT & Role vào `SessionManager`                   | `POST /api/auth/login`                                             |
|   2 | `FormPOS`                | Quầy bán hàng POS: quét mã vạch (Enter), giỏ hàng `dgvCart`, tính tiền thừa, thanh toán (`F9`)         | `GET /api/products/barcode/{barcode}`, `POST /api/orders/checkout` |
|   3 | `FormCategoryManagement` | Quản lý danh mục nhóm hàng (xem, tìm kiếm, thêm, sửa, xóa)                                             | `/api/categories`                                                  |
|   4 | `FormProductManagement`  | Quản lý sản phẩm & tồn kho (xem, tìm kiếm, thêm, sửa, xóa)                                             | `/api/products`, `GET /api/categories`                             |
|   5 | `FormCustomerManagement` | Quản lý khách hàng & điểm thưởng (xem, tìm kiếm, thêm, sửa, xóa)                                       | `/api/customers`                                                   |
|   6 | `FormQuickReport`        | Báo cáo doanh thu nhanh theo ngày với 3 thẻ KPI (`lblTotalOrders`, `lblTotalRevenue`, `lblBestSeller`) | `GET /api/reports/daily?date=...`                                  |
|   7 | `FormUserManagement`     | Quản trị tài khoản nhân viên: danh sách, tạo tài khoản, khóa/mở khóa tài khoản                         | `GET/POST /api/users`, `PUT /api/users/{id}/toggle-lock`           |

---

## 🔐 4. Bảng Phân quyền 3 Vai trò (RBAC & Bảo vệ 2 lớp)

### 4.1. Bảng tổng kết vai trò & trách nhiệm trên `FormMainShell`

| Vai trò (Role)            | Form khởi chạy mặc định  | Các Form được cấp phép mở                                                                                                       | Quyền hạn bị ngăn chặn                                                                                                         |
| ------------------------- | ------------------------ | ------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------ |
| **Admin**                 | `FormCategoryManagement` | `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement` | Không bị chặn (Toàn quyền hệ thống)                                                                                            |
| **Cashier** _(Thu ngân)_  | `FormPOS`                | `FormPOS`, `FormCustomerManagement`                                                                                             | Quản lý kho/danh mục/sản phẩm, Xem báo cáo doanh thu, Quản trị tài khoản; không được xóa khách hàng (`btnDelete` ẩn)           |
| **Warehouse** _(Thủ kho)_ | `FormProductManagement`  | `FormProductManagement`, `FormCategoryManagement`                                                                               | Bán hàng POS, Quản lý khách hàng, Xem báo cáo doanh thu, Quản trị tài khoản; không được xóa sản phẩm/danh mục (`btnDelete` ẩn) |

### 4.2. Cơ chế phân quyền đa lớp (Defense-in-Depth)

1. **Lớp 1 – Giao diện Sidebar (`ApplyRolePermissions`)**: Ẩn các nút chức năng không thuộc thẩm quyền ngay khi `FormMainShell_Load` chạy.
2. **Lớp 2 – Chặn tại sự kiện Action**:
   - `btnReports_Click` trong `FormMainShell.cs`: kiểm tra `SessionManager.CurrentRole != "Admin"` → hiển thị thông báo từ chối truy cập.
   - `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`: ẩn các nút không có quyền (`btnDelete` chỉ dành cho `Admin`, `btnUpdate` danh mục chỉ dành cho `Admin`).
3. **Lớp 3 – Bảo mật Backend API (`[Authorize(Roles = ...)]`)**: Các Controller (`ProductsController`, `UsersController`, `OrdersController`, `ReportsController`) kiểm tra trực tiếp Role trong JWT Token.

---

## 📂 5. Cấu trúc Solution

```text
Mini-SuperMarket-tranminhduong/
│
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── AuthController.cs          # Đăng nhập truy vấn bảng Users & cấp JWT
│   │   ├── CategoriesController.cs    # CRUD Danh mục
│   │   ├── CustomersController.cs     # CRUD Khách hàng
│   │   ├── ProductsController.cs      # CRUD Sản phẩm & tra cứu Barcode
│   │   ├── OrdersController.cs        # Thanh toán POS (Orders + OrderDetails + trừ tồn kho)
│   │   ├── ReportsController.cs       # Báo cáo KPI doanh thu theo ngày
│   │   └── UsersController.cs         # Quản lý tài khoản & Khóa/Mở khóa
│   ├── Data/
│   │   └── SupermarketDbContext.cs    # EF Core DbContext & Data Seeding (90 bản ghi)
│   ├── Migrations/                    # EF Core Code First Migrations
│   ├── Models/                        # Category, Customer, Product, User, Order, OrderDetail
│   ├── appsettings.json
│   └── Program.cs
│
├── MiniSupermarket.WinForms/
│   ├── FormLogin.cs                   # Màn hình đăng nhập (có Hiện mật khẩu)
│   ├── FormMainShell.cs               # Khung Shell chính, nạp Form động & RBAC
│   ├── FormPOS.cs                     # Quầy thu ngân POS
│   ├── FormCategoryManagement.cs      # Quản lý Danh mục
│   ├── FormProductManagement.cs       # Quản lý Sản phẩm
│   ├── FormCustomerManagement.cs      # Quản lý Khách hàng
│   ├── FormQuickReport.cs             # Báo cáo Doanh thu nhanh
│   ├── FormUserManagement.cs          # Quản trị Tài khoản
│   ├── SessionManager.cs              # Lưu phiên đăng nhập & ApiClientService.Client
│   └── Program.cs
│
└── README.md
```

---

## 🧪 6. Tài khoản Kiểm thử & Hướng dẫn Chạy

### 6.1. Tài khoản kiểm thử 3 vai trò

| Vai trò       | Tên đăng nhập | Mật khẩu | Ghi chú                     |
| ------------- | ------------- | -------- | --------------------------- |
| **Admin**     | `admin01`     | `123456` | Toàn quyền toàn hệ thống    |
| **Cashier**   | `cashier01`   | `123456` | Bán hàng POS & Khách hàng   |
| **Warehouse** | `ware01`      | `123456` | Quản lý Sản phẩm & Danh mục |

### 6.2. Các bước chạy hệ thống

1. Mở **XAMPP Control Panel** → **Start** dịch vụ **MySQL** (Port `3306`, Database `TranMinhDuong_minimarket`).
2. Mở Solution bằng **Visual Studio 2022 / 2026**.
3. Chuột phải vào Solution → **Configure Startup Projects...** → chọn **Multiple startup projects** → đặt **Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`.
4. Nhấn **`F5`** để khởi chạy cả API (`https://localhost:7123`) và WinForms Client.

---

## 👨‍💻 7. Tác giả

- **Họ tên sinh viên:** Trần Minh Dương
- **Mã sinh viên:** 2124110223
- **Lớp học phần:** CCQ2411E
