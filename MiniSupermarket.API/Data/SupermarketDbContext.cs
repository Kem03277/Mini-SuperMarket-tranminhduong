using System;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    /// <summary>
    /// Ngữ cảnh cơ sở dữ liệu quản lý hệ thống
    /// Bách hóa Mini Hồng Phát
    /// </summary>
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options)
        {
        }

        // =====================================================
        // 1. KHAI BÁO 6 BẢNG DỮ LIỆU
        // =====================================================

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =====================================================
            // 2. CẤU HÌNH UNIQUE INDEX
            // =====================================================

            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
            modelBuilder.Entity<Order>().HasIndex(o => o.OrderCode).IsUnique();

            // =====================================================
            // 3. CHECK CONSTRAINT - PRODUCTS
            // =====================================================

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

            // =====================================================
            // 4. DATA SEEDING - USERS (15 TÀI KHOẢN)
            // Chỉ có 3 Role: admin, cashier, Warehouse
            // =====================================================

            modelBuilder.Entity<User>().HasData(
                // 2 ADMIN
                new User { UserId = 1, Username = "Minh Duong", PasswordHash = "123456", FullName = "Tran Minh Duong", Role = "admin", IsActive = true },
                new User { UserId = 2, Username = "Dino01", PasswordHash = "123456", FullName = "Dino Tran", Role = "admin", IsActive = true },

                // 8 CASHIER
                new User { UserId = 3, Username = "cashier01", PasswordHash = "cashier@123", FullName = "Nguyễn Thị Lan", Role = "cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier02", PasswordHash = "cashier@123", FullName = "Trần Thị Hoa", Role = "cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier03", PasswordHash = "cashier@123", FullName = "Lê Văn Nam", Role = "cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier04", PasswordHash = "cashier@123", FullName = "Phạm Thị Hương", Role = "cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier05", PasswordHash = "cashier@123", FullName = "Hoàng Thị Mai", Role = "cashier", IsActive = true },
                new User { UserId = 8, Username = "cashier06", PasswordHash = "cashier@123", FullName = "Võ Minh Đức", Role = "cashier", IsActive = true },
                new User { UserId = 9, Username = "cashier07", PasswordHash = "cashier@123", FullName = "Đặng Thị Ngọc", Role = "cashier", IsActive = true },
                new User { UserId = 10, Username = "cashier08", PasswordHash = "cashier@123", FullName = "Bùi Quốc Bảo", Role = "cashier", IsActive = true },

                // 5 WAREHOUSE
                new User { UserId = 11, Username = "warehouse01", PasswordHash = "warehouse@123", FullName = "Nguyễn Văn Thành", Role = "Warehouse", IsActive = true },
                new User { UserId = 12, Username = "warehouse02", PasswordHash = "warehouse@123", FullName = "Trần Quốc Việt", Role = "Warehouse", IsActive = true },
                new User { UserId = 13, Username = "warehouse03", PasswordHash = "warehouse@123", FullName = "Lê Minh Khang", Role = "Warehouse", IsActive = true },
                new User { UserId = 14, Username = "warehouse04", PasswordHash = "warehouse@123", FullName = "Phạm Văn Long", Role = "Warehouse", IsActive = true },
                new User { UserId = 15, Username = "warehouse05", PasswordHash = "warehouse@123", FullName = "Hoàng Minh Phúc", Role = "Warehouse", IsActive = true }
            );

            // =====================================================
            // 5. DATA SEEDING - CATEGORIES (15 DANH MỤC)
            // =====================================================

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Bánh kẹo", Description = "Bánh quy, bánh ngọt, kẹo và đồ ăn vặt" },
                new Category { CategoryId = 2, CategoryName = "Nước giải khát", Description = "Nước ngọt, nước suối và nước tăng lực" },
                new Category { CategoryId = 3, CategoryName = "Sữa và sản phẩm từ sữa", Description = "Sữa tươi, sữa đặc, sữa chua và phô mai" },
                new Category { CategoryId = 4, CategoryName = "Mì và thực phẩm ăn liền", Description = "Mì gói, phở gói và thực phẩm chế biến nhanh" },
                new Category { CategoryId = 5, CategoryName = "Gia vị và dầu ăn", Description = "Nước mắm, dầu ăn, hạt nêm và gia vị" },
                new Category { CategoryId = 6, CategoryName = "Thực phẩm đóng hộp", Description = "Cá hộp, thịt hộp và thực phẩm đóng hộp" },
                new Category { CategoryId = 7, CategoryName = "Hóa phẩm tẩy rửa", Description = "Nước giặt, nước rửa chén và chất tẩy rửa" },
                new Category { CategoryId = 8, CategoryName = "Chăm sóc cá nhân", Description = "Dầu gội, sữa tắm và kem đánh răng" },
                new Category { CategoryId = 9, CategoryName = "Đồ gia dụng", Description = "Khăn giấy, túi rác và vật dụng gia đình" },
                new Category { CategoryId = 10, CategoryName = "Rau củ quả", Description = "Rau xanh, củ quả và thực phẩm tươi" },
                new Category { CategoryId = 11, CategoryName = "Thịt và thủy sản", Description = "Thịt heo, thịt gà và thủy sản" },
                new Category { CategoryId = 12, CategoryName = "Thực phẩm đông lạnh", Description = "Cá viên, bò viên và thực phẩm đông lạnh" },
                new Category { CategoryId = 13, CategoryName = "Cà phê và trà", Description = "Cà phê hòa tan và trà đóng gói" },
                new Category { CategoryId = 14, CategoryName = "Văn phòng phẩm", Description = "Bút, vở và dụng cụ học tập" },
                new Category { CategoryId = 15, CategoryName = "Vật tư đóng gói", Description = "Túi đựng hàng, giấy in hóa đơn và tem nhãn" }
            );

            // =====================================================
            // 6. DATA SEEDING - PRODUCTS (15 SẢN PHẨM)
            // =====================================================

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "893456789101", ProductName = "Bánh Chocopie Orion hộp 12 cái", CategoryId = 1, CostPrice = 42000m, SellingPrice = 54000m, StockQuantity = 60, Unit = "Hộp" },
                new Product { ProductId = 2, Barcode = "893456789102", ProductName = "Snack O'Star khoai tây 60g", CategoryId = 1, CostPrice = 9000m, SellingPrice = 12500m, StockQuantity = 150, Unit = "Gói" },
                new Product { ProductId = 3, Barcode = "893456789103", ProductName = "Nước ngọt Coca-Cola lon 320ml", CategoryId = 2, CostPrice = 7500m, SellingPrice = 10000m, StockQuantity = 320, Unit = "Lon" },
                new Product { ProductId = 4, Barcode = "893456789104", ProductName = "Nước khoáng Lavie chai 500ml", CategoryId = 2, CostPrice = 4000m, SellingPrice = 6000m, StockQuantity = 200, Unit = "Chai" },
                new Product { ProductId = 5, Barcode = "893456789105", ProductName = "Sữa tươi Vinamilk hộp 1L", CategoryId = 3, CostPrice = 28000m, SellingPrice = 34500m, StockQuantity = 85, Unit = "Hộp" },
                new Product { ProductId = 6, Barcode = "893456789106", ProductName = "Sữa đặc Ông Thọ lon 380g", CategoryId = 3, CostPrice = 21000m, SellingPrice = 26000m, StockQuantity = 110, Unit = "Lon" },
                new Product { ProductId = 7, Barcode = "893456789107", ProductName = "Mì Hảo Hảo tôm chua cay 75g", CategoryId = 4, CostPrice = 3500m, SellingPrice = 4500m, StockQuantity = 500, Unit = "Gói" },
                new Product { ProductId = 8, Barcode = "893456789108", ProductName = "Dầu ăn Simply can 2L", CategoryId = 5, CostPrice = 105000m, SellingPrice = 125000m, StockQuantity = 45, Unit = "Can" },
                new Product { ProductId = 9, Barcode = "893456789109", ProductName = "Nước mắm Nam Ngư chai 900ml", CategoryId = 5, CostPrice = 24000m, SellingPrice = 30000m, StockQuantity = 90, Unit = "Chai" },
                new Product { ProductId = 10, Barcode = "893456789110", ProductName = "Cá nục sốt cà Ba Cô Gái hộp 155g", CategoryId = 6, CostPrice = 15000m, SellingPrice = 19000m, StockQuantity = 130, Unit = "Hộp" },
                new Product { ProductId = 11, Barcode = "893456789111", ProductName = "Nước rửa chén Sunlight chanh 750g", CategoryId = 7, CostPrice = 23000m, SellingPrice = 29000m, StockQuantity = 80, Unit = "Chai" },
                new Product { ProductId = 12, Barcode = "893456789112", ProductName = "Dầu gội Clear chai 180ml", CategoryId = 8, CostPrice = 35000m, SellingPrice = 45000m, StockQuantity = 55, Unit = "Chai" },
                new Product { ProductId = 13, Barcode = "893456789113", ProductName = "Khăn giấy lụa hộp 180 tờ", CategoryId = 9, CostPrice = 18000m, SellingPrice = 25000m, StockQuantity = 100, Unit = "Hộp" },
                new Product { ProductId = 14, Barcode = "893456789114", ProductName = "Cà phê G7 hòa tan 3in1 hộp 21 gói", CategoryId = 13, CostPrice = 55000m, SellingPrice = 68000m, StockQuantity = 70, Unit = "Hộp" },
                new Product { ProductId = 15, Barcode = "893456789115", ProductName = "Bút bi Thiên Long TL-027", CategoryId = 14, CostPrice = 2500m, SellingPrice = 4000m, StockQuantity = 200, Unit = "Cây" }
            );



            // =====================================================
            // 7. DATA SEEDING - CUSTOMERS (15 KHÁCH HÀNG)
            // =====================================================

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn An", PhoneNumber = "0901000001", Address = "12 Lê Lợi, Phường Bến Thành, TP.HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị Bình", PhoneNumber = "0901000002", Address = "25 Nguyễn Thị Minh Khai, Phường Xuân Hòa, TP.HCM", RewardPoints = 25, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Lê Minh Cường", PhoneNumber = "0901000003", Address = "38 Hùng Vương, Phường An Đông, TP.HCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Thị Dung", PhoneNumber = "0901000004", Address = "45 Nguyễn Hữu Thọ, Phường Tân Hưng, TP.HCM", RewardPoints = 40, MembershipRank = "Bạc" },
                new Customer { CustomerId = 5, CustomerName = "Hoàng Văn Đức", PhoneNumber = "0901000005", Address = "56 Lũy Bán Bích, Phường Vườn Lài, TP.HCM", RewardPoints = 55, MembershipRank = "Vàng" },
                new Customer { CustomerId = 6, CustomerName = "Võ Thị Hà", PhoneNumber = "0901000006", Address = "78 Lạc Long Quân, Phường Bình Thới, TP.HCM", RewardPoints = 12, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 7, CustomerName = "Đặng Quốc Khánh", PhoneNumber = "0901000007", Address = "89 Cách Mạng Tháng Tám, Phường Bảy Hiền, TP.HCM", RewardPoints = 70, MembershipRank = "Vàng" },
                new Customer { CustomerId = 8, CustomerName = "Bùi Thị Lan", PhoneNumber = "0901000008", Address = "102 Phan Đăng Lưu, Phường Gia Định, TP.HCM", RewardPoints = 30, MembershipRank = "Bạc" },
                new Customer { CustomerId = 9, CustomerName = "Ngô Văn Minh", PhoneNumber = "0901000009", Address = "115 Quang Trung, Phường Gò Vấp, TP.HCM", RewardPoints = 8, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 10, CustomerName = "Dương Thị Nga", PhoneNumber = "0901000010", Address = "126 Phan Xích Long, Phường Cầu Kiệu, TP.HCM", RewardPoints = 90, MembershipRank = "Vàng" },
                new Customer { CustomerId = 11, CustomerName = "Lý Quốc Phong", PhoneNumber = "0901000011", Address = "138 Lê Văn Khương, Phường Thới An, TP.HCM", RewardPoints = 18, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 12, CustomerName = "Mai Thị Quỳnh", PhoneNumber = "0901000012", Address = "145 Võ Văn Ngân, Phường Thủ Đức, TP.HCM", RewardPoints = 45, MembershipRank = "Bạc" },
                new Customer { CustomerId = 13, CustomerName = "Trương Văn Sơn", PhoneNumber = "0901000013", Address = "157 Kinh Dương Vương, Phường An Lạc, TP.HCM", RewardPoints = 110, MembershipRank = "Vàng" },
                new Customer { CustomerId = 14, CustomerName = "Phan Thị Thảo", PhoneNumber = "0901000014", Address = "168 Tân Kỳ Tân Quý, Phường Tân Phú, TP.HCM", RewardPoints = 20, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 15, CustomerName = "Vũ Minh Tuấn", PhoneNumber = "0901000015", Address = "179 Bình Đông, Phường Phú Định, TP.HCM", RewardPoints = 35, MembershipRank = "Bạc" }
            );


            // =====================================================
            // 8. DATA SEEDING - ORDERS (15 HÓA ĐƠN)
            // Chỉ nhân viên Cashier lập hóa đơn
            // =====================================================

            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "HP20261201-001", CreatedDate = new DateTime(2026, 12, 1, 8, 0, 0), CustomerId = 1, CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 25000m, RewardPoints = 2 },
                new Order { OrderId = 2, OrderCode = "HP20261201-002", CreatedDate = new DateTime(2026, 12, 1, 9, 0, 0), CustomerId = 2, CashierUsername = "cashier02", TotalItems = 3, FinalAmount = 30000m, RewardPoints = 3 },
                new Order { OrderId = 3, OrderCode = "HP20261201-003", CreatedDate = new DateTime(2026, 12, 1, 10, 0, 0), CustomerId = 3, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 69000m, RewardPoints = 6 },
                new Order { OrderId = 4, OrderCode = "HP20261201-004", CreatedDate = new DateTime(2026, 12, 1, 11, 0, 0), CustomerId = 4, CashierUsername = "cashier04", TotalItems = 4, FinalAmount = 18000m, RewardPoints = 1 },
                new Order { OrderId = 5, OrderCode = "HP20261201-005", CreatedDate = new DateTime(2026, 12, 1, 13, 0, 0), CustomerId = 5, CashierUsername = "cashier05", TotalItems = 2, FinalAmount = 155000m, RewardPoints = 15 },
                new Order { OrderId = 6, OrderCode = "HP20261201-006", CreatedDate = new DateTime(2026, 12, 1, 14, 0, 0), CustomerId = 6, CashierUsername = "cashier06", TotalItems = 3, FinalAmount = 54000m, RewardPoints = 5 },
                new Order { OrderId = 7, OrderCode = "HP20261202-001", CreatedDate = new DateTime(2026, 12, 2, 8, 0, 0), CustomerId = 7, CashierUsername = "cashier07", TotalItems = 5, FinalAmount = 22500m, RewardPoints = 2 },
                new Order { OrderId = 8, OrderCode = "HP20261202-002", CreatedDate = new DateTime(2026, 12, 2, 9, 0, 0), CustomerId = 8, CashierUsername = "cashier08", TotalItems = 2, FinalAmount = 125000m, RewardPoints = 12 },
                new Order { OrderId = 9, OrderCode = "HP20261202-003", CreatedDate = new DateTime(2026, 12, 2, 10, 0, 0), CustomerId = 9, CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 45000m, RewardPoints = 4 },
                new Order { OrderId = 10, OrderCode = "HP20261202-004", CreatedDate = new DateTime(2026, 12, 2, 11, 0, 0), CustomerId = 10, CashierUsername = "cashier02", TotalItems = 3, FinalAmount = 34000m, RewardPoints = 3 },
                new Order { OrderId = 11, OrderCode = "HP20261203-001", CreatedDate = new DateTime(2026, 12, 3, 8, 0, 0), CustomerId = 11, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 29000m, RewardPoints = 2 },
                new Order { OrderId = 12, OrderCode = "HP20261203-002", CreatedDate = new DateTime(2026, 12, 3, 9, 0, 0), CustomerId = 12, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 52000m, RewardPoints = 5 },
                new Order { OrderId = 13, OrderCode = "HP20261203-003", CreatedDate = new DateTime(2026, 12, 3, 10, 0, 0), CustomerId = 13, CashierUsername = "cashier05", TotalItems = 3, FinalAmount = 68000m, RewardPoints = 6 },
                new Order { OrderId = 14, OrderCode = "HP20261203-004", CreatedDate = new DateTime(2026, 12, 3, 11, 0, 0), CustomerId = 14, CashierUsername = "cashier06", TotalItems = 2, FinalAmount = 30000m, RewardPoints = 3 },
                new Order { OrderId = 15, OrderCode = "HP20261203-005", CreatedDate = new DateTime(2026, 12, 3, 12, 0, 0), CustomerId = 15, CashierUsername = "cashier07", TotalItems = 2, FinalAmount = 8000m, RewardPoints = 0 }
            );

            // =====================================================
            // 9. DATA SEEDING - ORDERDETAILS (15 CHI TIẾT)
            // Mỗi hóa đơn có 1 dòng chi tiết
            // =====================================================

            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 25000m, LineTotal = 25000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 3, Quantity = 3, UnitPrice = 10000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 5, Quantity = 2, UnitPrice = 34500m, LineTotal = 69000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 7, Quantity = 4, UnitPrice = 4500m, LineTotal = 18000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 8, Quantity = 1, UnitPrice = 125000m, LineTotal = 125000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 1, Quantity = 1, UnitPrice = 54000m, LineTotal = 54000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 5, UnitPrice = 4500m, LineTotal = 22500m },
                new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 8, Quantity = 1, UnitPrice = 125000m, LineTotal = 125000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 12, Quantity = 1, UnitPrice = 45000m, LineTotal = 45000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 14, Quantity = 2, UnitPrice = 68000m, LineTotal = 136000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 11, Quantity = 1, UnitPrice = 29000m, LineTotal = 29000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 6, Quantity = 2, UnitPrice = 26000m, LineTotal = 52000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 14, Quantity = 1, UnitPrice = 68000m, LineTotal = 68000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 9, Quantity = 1, UnitPrice = 30000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 15, Quantity = 2, UnitPrice = 4000m, LineTotal = 8000m }
            );
        }
    }
}