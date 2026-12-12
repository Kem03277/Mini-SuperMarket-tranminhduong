# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Lab 3 – Tích hợp Entity Framework Core, MySQL, Code First Migration và Data Seeding.

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức theo mô hình phân tầng gồm 2 project độc lập trong cùng một Solution:

- **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0), chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ, kết nối MySQL thông qua Entity Framework Core và cung cấp RESTful API.
- **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0), cung cấp giao diện quản lý tại quầy. Sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API.

### Luồng hoạt động

1. Người dùng đăng nhập vào ứng dụng WinForms.
2. WinForms gửi yêu cầu đến Backend thông qua RESTful API.
3. Backend tiếp nhận và xử lý yêu cầu.
4. Entity Framework Core sử dụng `SupermarketDbContext` để tương tác với MySQL.
5. MySQL thực hiện truy vấn, thêm, sửa, xóa và lưu trữ dữ liệu.
6. Backend trả kết quả về cho WinForms.
7. WinForms hiển thị dữ liệu lên giao diện quản lý.

### Mô hình hoạt động

```text
┌─────────────────────────────────┐
│     MiniSupermarket.WinForms    │
│                                 │
│  FormLogin                      │
│  FormCategoryManagement         │
│  FormCustomerManagement         │
│                                 │
└───────────────┬─────────────────┘
                │
                │ HTTP / RESTful API
                │ JWT Bearer Token
                ▼
┌─────────────────────────────────┐
│       MiniSupermarket.API       │
│                                 │
│  Controllers                    │
│  Models                         │
│  SupermarketDbContext           │
│  Entity Framework Core          │
│                                 │
└───────────────┬─────────────────┘
                │
                │ MySQL Provider
                ▼
┌─────────────────────────────────┐
│          MySQL / MariaDB        │
│                                 │
│  TranMinhDuong_minimarket       │
│                                 │
│  Categories                     │
│  Customers                      │
│  Products                       │
│  Users                          │
│  Orders                         │
│  OrderDetails                   │
│                                 │
└─────────────────────────────────┘
```

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng

- **Ngôn ngữ lập trình:** C# (.NET 8.0).
- **Backend:** ASP.NET Core Web API, Controllers, LINQ.
- **Frontend:** Windows Forms App (.NET 8.0).
- **Giao tiếp API:** `HttpClient`, `System.Net.Http.Json`.
- **ORM:** Entity Framework Core.
- **Database Provider:** Pomelo.EntityFrameworkCore.MySql.
- **Database:** MySQL / MariaDB.
- **Database Management:** phpMyAdmin, XAMPP.
- **Code First:** Entity Framework Core Migrations.
- **Data Seeding:** Entity Framework Core `HasData()`.
- **Authentication:** JWT Authentication & Authorization (kế thừa từ Lab 2).
- **Kiểm thử API:** Swagger UI.
- **Môi trường phát triển:** Visual Studio 2022 / 2026.

---

## 🗄️ 3. Tích hợp Entity Framework Core và MySQL

### 3.1. Cấu hình kết nối Database

Sử dụng file `appsettings.json` để khai báo thông tin kết nối đến MySQL.

```json
{
    "ConnectionStrings": {
        "DefaultConnection": "Server=localhost;Port=3306;Database=TranMinhDuong_minimarket;User=root;Password=;"
    }
}
```

Ý nghĩa các thuộc tính:

| Thuộc tính | Ý nghĩa |
|---|---|
| Server | Địa chỉ máy chủ MySQL |
| Port | Cổng kết nối MySQL |
| Database | Tên cơ sở dữ liệu |
| User | Tài khoản đăng nhập |
| Password | Mật khẩu đăng nhập |

### 3.2. SupermarketDbContext

`SupermarketDbContext` là lớp kế thừa từ `DbContext` của Entity Framework Core.

Nhiệm vụ:

- Quản lý kết nối giữa ứng dụng và Database.
- Khai báo các bảng thông qua `DbSet`.
- Cấu hình khóa chính và khóa ngoại.
- Thiết lập quan hệ giữa các bảng.
- Cấu hình các ràng buộc dữ liệu bằng Fluent API.
- Khai báo dữ liệu mẫu thông qua `HasData()`.

Các DbSet được khai báo:

```csharp
public DbSet<Category> Categories { get; set; }
public DbSet<Customer> Customers { get; set; }
public DbSet<Product> Products { get; set; }
public DbSet<User> Users { get; set; }
public DbSet<Order> Orders { get; set; }
public DbSet<OrderDetail> OrderDetails { get; set; }
```

### 3.3. Cấu hình Entity Framework Core trong Program.cs

Đăng ký `SupermarketDbContext` vào hệ thống Dependency Injection.

```csharp
builder.Services.AddDbContext<SupermarketDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(
            builder.Configuration.GetConnectionString("DefaultConnection")
        )
    ));
```

Việc đăng ký này giúp các Controller có thể sử dụng `SupermarketDbContext` thông qua Dependency Injection.

---

## 📊 4. Thiết kế và Quản lý 6 bảng dữ liệu

Hệ thống hiện có 6 Model tương ứng với 6 bảng dữ liệu chính trong Database.

### 4.1. Danh sách các bảng

| STT | Model | Bảng Database | Chức năng |
|---:|---|---|---|
| 1 | `Category` | Categories | Quản lý nhóm hàng hóa |
| 2 | `Customer` | Customers | Quản lý khách hàng |
| 3 | `Product` | Products | Quản lý sản phẩm |
| 4 | `User` | Users | Quản lý tài khoản người dùng |
| 5 | `Order` | Orders | Quản lý hóa đơn |
| 6 | `OrderDetail` | OrderDetails | Quản lý chi tiết hóa đơn |

### 4.2. Chức năng từng bảng

**1. Categories – Nhóm hàng hóa**

Lưu trữ thông tin các nhóm hàng trong siêu thị.

**2. Customers – Khách hàng**

Lưu trữ thông tin khách hàng, số điện thoại, địa chỉ, điểm thưởng và hạng thành viên.

**3. Products – Sản phẩm**

Quản lý thông tin sản phẩm, mã vạch, tên sản phẩm, nhóm hàng, giá vốn, giá bán và số lượng tồn kho.

**4. Users – Tài khoản người dùng**

Lưu trữ thông tin đăng nhập, mật khẩu đã mã hóa, họ tên, vai trò và trạng thái tài khoản.

**5. Orders – Hóa đơn**

Lưu trữ thông tin hóa đơn bán hàng, mã hóa đơn, thời gian tạo và các thông tin liên quan.

**6. OrderDetails – Chi tiết hóa đơn**

Lưu trữ các sản phẩm thuộc từng hóa đơn, số lượng, đơn giá và thành tiền của từng dòng sản phẩm.

### 4.3. Quan hệ giữa các bảng

Các bảng được liên kết với nhau thông qua khóa chính và khóa ngoại.

Các quan hệ chính:

- `Categories` – `Products`: Một nhóm hàng có thể chứa nhiều sản phẩm.
- `Customers` – `Orders`: Một khách hàng có thể có nhiều hóa đơn.
- `Users` – `Orders`: Một nhân viên có thể lập nhiều hóa đơn.
- `Orders` – `OrderDetails`: Một hóa đơn có thể có nhiều dòng chi tiết.
- `Products` – `OrderDetails`: Một sản phẩm có thể xuất hiện trong nhiều chi tiết hóa đơn.

Sơ đồ quan hệ tổng quát:

```text
Categories
    │
    │ 1 - N
    ▼
 Products
    │
    │ 1 - N
    ▼
OrderDetails
    ▲
    │ N - 1
    │
  Orders
   ▲   ▲
   │   │
   │   └──────── Customers
   │
  Users
```

*Lưu ý: Sơ đồ mô tả các quan hệ chính về mặt nghiệp vụ. Khóa ngoại và cấu hình thực tế được xác định trong Model và SupermarketDbContext.*

---

## 🌱 5. Khởi tạo dữ liệu mẫu (Data Seeding)

### 5.1. Giới thiệu Data Seeding

Data Seeding là kỹ thuật khởi tạo dữ liệu mẫu vào Database thông qua Entity Framework Core.

Dự án sử dụng phương thức `HasData()` trong `SupermarketDbContext.cs` để khai báo dữ liệu mẫu cho các bảng.

Mục đích:

- Tạo dữ liệu ban đầu để kiểm thử hệ thống.
- Không cần nhập thủ công từng bản ghi trong phpMyAdmin.
- Giúp các bảng có dữ liệu để phục vụ truy vấn.
- Hỗ trợ kiểm thử các chức năng quản lý và quan hệ giữa các bảng.

### 5.2. Danh sách dữ liệu mẫu

Hệ thống đã bổ sung 15 bản ghi mẫu cho mỗi bảng.

| STT | Bảng | Số lượng dữ liệu mẫu |
|---:|---|---:|
| 1 | Categories | 15 |
| 2 | Customers | 15 |
| 3 | Products | 15 |
| 4 | Users | 15 |
| 5 | Orders | 15 |
| 6 | OrderDetails | 15 |
| | **Tổng cộng** | **90 bản ghi** |

<text>**Tổng số dữ liệu mẫu:** 90 bản ghi trên 6 bảng.</text>

### 5.3. Ví dụ khai báo Data Seeding

Sử dụng `HasData()` để khai báo dữ liệu mẫu cho từng Entity.

Ví dụ:

```csharp
modelBuilder.Entity<Category>().HasData(
    new Category
    {
        CategoryId = 1,
        CategoryName = "Đồ uống",
        Description = "Các loại nước giải khát"
    }
);
```

Ví dụ khởi tạo dữ liệu cho Order:

```csharp
modelBuilder.Entity<Order>().HasData(
    new Order
    {
        OrderId = 12,
        OrderCode = "HP20261203-002",
        CreatedDate = new DateTime(2026, 12, 3, 9, 0, 0)
    }
);
```

*Các thuộc tính và giá trị trong ví dụ cần khớp với Model thực tế của dự án.*

### 5.4. Quy trình khởi tạo dữ liệu mẫu

1. Khai báo các Model.
2. Khai báo DbSet trong `SupermarketDbContext`.
3. Cấu hình dữ liệu mẫu bằng `HasData()`.
4. Tạo Migration để ghi nhận các thay đổi.
5. Chạy `Update-Database`.
6. Entity Framework Core thực hiện tạo bảng và thêm dữ liệu mẫu.
7. Kiểm tra dữ liệu trong phpMyAdmin.

**Lưu ý:** Với `HasData()`, dữ liệu mẫu được quản lý thông qua Migration. Khi thay đổi dữ liệu khai báo, cần tạo Migration mới và cập nhật Database.

---

## 🔒 6. Cấu hình các ràng buộc dữ liệu

### 6.1. Check Constraint cho bảng Products

Sử dụng Fluent API để thiết lập các điều kiện kiểm tra dữ liệu tại tầng Database.

```csharp
modelBuilder.Entity<Product>()
    .ToTable(t =>
    {
        t.HasCheckConstraint(
            "CK_Products_CostPrice",
            "`CostPrice` >= 0");

        t.HasCheckConstraint(
            "CK_Products_SellingPrice",
            "`SellingPrice` >= 0");

        t.HasCheckConstraint(
            "CK_Products_StockQuantity",
            "`StockQuantity` >= 0");
    });
```

Ý nghĩa:

- `CostPrice`: Giá vốn không được âm.
- `SellingPrice`: Giá bán không được âm.
- `StockQuantity`: Số lượng tồn kho không được âm.

Các ràng buộc giúp bảo vệ tính toàn vẹn dữ liệu ngay tại Database.

---

## 🔄 7. Quản lý Database bằng Code First Migration

Dự án sử dụng phương pháp Code First của Entity Framework Core.

Thay vì tạo bảng thủ công trong phpMyAdmin, lập trình viên khai báo cấu trúc dữ liệu bằng các Model C# và sử dụng Migration để tạo hoặc cập nhật Database.

### 7.1. Các bước thực hiện

**Bước 1: Xây dựng các Model**

Khai báo 6 Model: Category, Customer, Product, User, Order và OrderDetail.

**Bước 2: Tạo SupermarketDbContext**

Khai báo 6 DbSet tương ứng với các bảng cần quản lý.

**Bước 3: Cấu hình Connection String**

Khai báo thông tin kết nối MySQL trong `appsettings.json`.

**Bước 4: Cấu hình quan hệ và dữ liệu mẫu**

Sử dụng Fluent API và `HasData()` trong `SupermarketDbContext`.

**Bước 5: Tạo Migration**

Mở Package Manager Console trong Visual Studio:

```powershell
Add-Migration InitialCreateDatabase
```

**Bước 6: Cập nhật Database**

```powershell
Update-Database
```

Sau khi thực thi thành công, các bảng và dữ liệu mẫu được cập nhật vào MySQL.

### 7.2. Các lệnh Migration thường sử dụng

| Lệnh | Chức năng |
|---|---|
| `Add-Migration TenMigration` | Tạo Migration mới |
| `Update-Database` | Cập nhật Database |
| `Remove-Migration` | Xóa Migration cuối cùng chưa được áp dụng |
| `Get-Migration` | Xem danh sách Migration |
| `Update-Database TenMigration` | Cập nhật Database đến Migration được chỉ định |

---

## 📂 8. Cấu trúc Solution

```text
Mini-SuperMarket-hotensinhvien/
│
├── MiniSupermarket.API/
│   │
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── CategoriesController.cs
│   │   ├── CustomersController.cs
│   │   └── WeatherForecastController.cs
│   │
│   ├── Data/
│   │   └── SupermarketDbContext.cs
│   │
│   ├── Migrations/
│   │   └── Các file Migration được tạo bởi EF Core
│   │
│   ├── Models/
│   │   ├── Category.cs
│   │   ├── Customer.cs
│   │   ├── Product.cs
│   │   ├── User.cs
│   │   ├── Order.cs
│   │   └── OrderDetail.cs
│   │
│   ├── appsettings.json
│   └── Program.cs
│
├── MiniSupermarket.WinForms/
│   │
│   ├── FormLogin.cs
│   ├── SessionManager.cs
│   ├── FormCategoryManagement.cs
│   ├── FormCustomerManagement.cs
│   └── Các Form quản lý khác
│
└── README.md
```

---

## 🚀 9. Hướng dẫn Chạy và Kiểm thử Dự án

### 9.1. Chuẩn bị môi trường

Cần cài đặt:

- Visual Studio 2022 / 2026.
- .NET 8.0 SDK.
- XAMPP.
- MySQL / MariaDB.
- Entity Framework Core Tools.
- Pomelo.EntityFrameworkCore.MySql.

### 9.2. Khởi chạy Database

1. Mở XAMPP Control Panel.
2. Khởi động dịch vụ MySQL.
3. Truy cập phpMyAdmin.
4. Kiểm tra database `TranMinhDuong_minimarket`.
5. Đảm bảo thông tin kết nối trong `appsettings.json` chính xác.

### 9.3. Cập nhật Database bằng Migration

Mở Package Manager Console trong Visual Studio.

Chạy:

```powershell
Add-Migration InitialCreateDatabase
Update-Database
```

Nếu Migration đã tồn tại thì không tạo lại Migration cùng tên; chỉ thực hiện cập nhật khi trạng thái Migration và Database đã phù hợp.

### 9.4. Kiểm tra dữ liệu mẫu

Sau khi chạy Migration thành công:

1. Mở phpMyAdmin.
2. Chọn database `TranMinhDuong_minimarket`.
3. Kiểm tra 6 bảng được tạo.
4. Mở từng bảng để kiểm tra dữ liệu.
5. Xác nhận mỗi bảng có 15 bản ghi mẫu.
6. Kiểm tra các khóa chính, khóa ngoại và Check Constraint.

### 9.5. Khởi chạy hệ thống

1. Mở Solution bằng Visual Studio.
2. Chọn **Properties** của Solution.
3. Chọn **Startup Project**.
4. Tích chọn **Multiple startup projects**.
5. Thiết lập:
   - `MiniSupermarket.API` → Start.
   - `MiniSupermarket.WinForms` → Start.
6. Nhấn **Apply → OK**.
7. Nhấn `F5` để khởi chạy hệ thống.

### 9.6. Kiểm thử chức năng

**Kiểm thử Database:**

- Kiểm tra kết nối MySQL.
- Kiểm tra 6 bảng dữ liệu.
- Kiểm tra 90 bản ghi mẫu.
- Kiểm tra quan hệ giữa các bảng.
- Kiểm tra Check Constraint.

**Kiểm thử API:**

- Kiểm tra API lấy danh sách nhóm hàng.
- Kiểm tra API lấy danh sách khách hàng.
- Kiểm tra chức năng thêm, sửa, xóa dữ liệu.
- Kiểm tra chức năng tìm kiếm.
- Kiểm tra JWT Authentication và Authorization.

**Kiểm thử WinForms:**

- Đăng nhập hệ thống.
- Hiển thị danh sách nhóm hàng.
- Hiển thị danh sách khách hàng.
- Thêm và cập nhật dữ liệu.
- Kiểm tra dữ liệu sau khi thay đổi trên giao diện có được lưu vào MySQL hay không.

---

## 🔗 10. Thông tin kết nối hệ thống

| Thành phần | Thông tin |
|---|---|
| Backend | ASP.NET Core Web API |
| Frontend | Windows Forms |
| Framework | .NET 8.0 |
| ORM | Entity Framework Core |
| Database | MySQL / MariaDB |
| Database Name | `TranMinhDuong_minimarket` |
| Database Port | `3306` |
| API HTTPS | `https://localhost:7123` |
| API HTTP | `http://localhost:5279` |
| Authentication | JWT Bearer Token |

---

## 👨‍💻 11. Tác giả

- **Họ tên sinh viên:** Trần Minh Dương
- **Mã sinh viên:** 2124110223
- **Lớp học phần:** CCQ2411E
- **Môn học:** Lập trình Ứng dụng .NET Core

---

**Kết thúc Lab 3 – MiniSupermarket System**

Dự án phát triển từ nền tảng xác thực JWT và giao tiếp Client - Server của Lab 2, bổ sung Entity Framework Core, MySQL, Code First Migration và Data Seeding.

Hệ thống hiện có 6 Model, 6 bảng dữ liệu và 90 bản ghi mẫu, phục vụ việc xây dựng, quản lý và kiểm thử dữ liệu cho hệ thống quản lý siêu thị mini.
