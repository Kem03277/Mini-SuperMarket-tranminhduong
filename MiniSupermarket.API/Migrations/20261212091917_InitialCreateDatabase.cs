using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CategoryName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CustomerName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RewardPoints = table.Column<int>(type: "int", nullable: false),
                    MembershipRank = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PasswordHash = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FullName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Role = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Barcode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProductName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SellingPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    Unit = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.CheckConstraint("CK_Products_CostPrice", "`CostPrice` >= 0");
                    table.CheckConstraint("CK_Products_SellingPrice", "`SellingPrice` >= 0");
                    table.CheckConstraint("CK_Products_StockQuantity", "`StockQuantity` >= 0");
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrderCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CashierUsername = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Bánh kẹo", "Bánh quy, bánh ngọt, kẹo và đồ ăn vặt" },
                    { 2, "Nước giải khát", "Nước ngọt, nước suối và nước tăng lực" },
                    { 3, "Sữa và sản phẩm từ sữa", "Sữa tươi, sữa đặc, sữa chua và phô mai" },
                    { 4, "Mì và thực phẩm ăn liền", "Mì gói, phở gói và thực phẩm chế biến nhanh" },
                    { 5, "Gia vị và dầu ăn", "Nước mắm, dầu ăn, hạt nêm và gia vị" },
                    { 6, "Thực phẩm đóng hộp", "Cá hộp, thịt hộp và thực phẩm đóng hộp" },
                    { 7, "Hóa phẩm tẩy rửa", "Nước giặt, nước rửa chén và chất tẩy rửa" },
                    { 8, "Chăm sóc cá nhân", "Dầu gội, sữa tắm và kem đánh răng" },
                    { 9, "Đồ gia dụng", "Khăn giấy, túi rác và vật dụng gia đình" },
                    { 10, "Rau củ quả", "Rau xanh, củ quả và thực phẩm tươi" },
                    { 11, "Thịt và thủy sản", "Thịt heo, thịt gà và thủy sản" },
                    { 12, "Thực phẩm đông lạnh", "Cá viên, bò viên và thực phẩm đông lạnh" },
                    { 13, "Cà phê và trà", "Cà phê hòa tan và trà đóng gói" },
                    { 14, "Văn phòng phẩm", "Bút, vở và dụng cụ học tập" },
                    { 15, "Vật tư đóng gói", "Túi đựng hàng, giấy in hóa đơn và tem nhãn" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "12 Lê Lợi, Phường Bến Thành, TP.HCM", "Nguyễn Văn An", "Chuẩn", "0901000001", 10 },
                    { 2, "25 Nguyễn Thị Minh Khai, Phường Xuân Hòa, TP.HCM", "Trần Thị Bình", "Bạc", "0901000002", 25 },
                    { 3, "38 Hùng Vương, Phường An Đông, TP.HCM", "Lê Minh Cường", "Chuẩn", "0901000003", 15 },
                    { 4, "45 Nguyễn Hữu Thọ, Phường Tân Hưng, TP.HCM", "Phạm Thị Dung", "Bạc", "0901000004", 40 },
                    { 5, "56 Lũy Bán Bích, Phường Vườn Lài, TP.HCM", "Hoàng Văn Đức", "Vàng", "0901000005", 55 },
                    { 6, "78 Lạc Long Quân, Phường Bình Thới, TP.HCM", "Võ Thị Hà", "Chuẩn", "0901000006", 12 },
                    { 7, "89 Cách Mạng Tháng Tám, Phường Bảy Hiền, TP.HCM", "Đặng Quốc Khánh", "Vàng", "0901000007", 70 },
                    { 8, "102 Phan Đăng Lưu, Phường Gia Định, TP.HCM", "Bùi Thị Lan", "Bạc", "0901000008", 30 },
                    { 9, "115 Quang Trung, Phường Gò Vấp, TP.HCM", "Ngô Văn Minh", "Chuẩn", "0901000009", 8 },
                    { 10, "126 Phan Xích Long, Phường Cầu Kiệu, TP.HCM", "Dương Thị Nga", "Vàng", "0901000010", 90 },
                    { 11, "138 Lê Văn Khương, Phường Thới An, TP.HCM", "Lý Quốc Phong", "Chuẩn", "0901000011", 18 },
                    { 12, "145 Võ Văn Ngân, Phường Thủ Đức, TP.HCM", "Mai Thị Quỳnh", "Bạc", "0901000012", 45 },
                    { 13, "157 Kinh Dương Vương, Phường An Lạc, TP.HCM", "Trương Văn Sơn", "Vàng", "0901000013", 110 },
                    { 14, "168 Tân Kỳ Tân Quý, Phường Tân Phú, TP.HCM", "Phan Thị Thảo", "Chuẩn", "0901000014", 20 },
                    { 15, "179 Bình Đông, Phường Phú Định, TP.HCM", "Vũ Minh Tuấn", "Bạc", "0901000015", 35 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Tran Minh Duong", true, "123456", "admin", "Minh Duong" },
                    { 2, "Dino Tran", true, "123456", "admin", "Dino01" },
                    { 3, "Nguyễn Thị Lan", true, "cashier@123", "cashier", "cashier01" },
                    { 4, "Trần Thị Hoa", true, "cashier@123", "cashier", "cashier02" },
                    { 5, "Lê Văn Nam", true, "cashier@123", "cashier", "cashier03" },
                    { 6, "Phạm Thị Hương", true, "cashier@123", "cashier", "cashier04" },
                    { 7, "Hoàng Thị Mai", true, "cashier@123", "cashier", "cashier05" },
                    { 8, "Võ Minh Đức", true, "cashier@123", "cashier", "cashier06" },
                    { 9, "Đặng Thị Ngọc", true, "cashier@123", "cashier", "cashier07" },
                    { 10, "Bùi Quốc Bảo", true, "cashier@123", "cashier", "cashier08" },
                    { 11, "Nguyễn Văn Thành", true, "warehouse@123", "Warehouse", "warehouse01" },
                    { 12, "Trần Quốc Việt", true, "warehouse@123", "Warehouse", "warehouse02" },
                    { 13, "Lê Minh Khang", true, "warehouse@123", "Warehouse", "warehouse03" },
                    { 14, "Phạm Văn Long", true, "warehouse@123", "Warehouse", "warehouse04" },
                    { 15, "Hoàng Minh Phúc", true, "warehouse@123", "Warehouse", "warehouse05" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), 1, 25000m, "HP20261201-001", 2, 2 },
                    { 2, "cashier02", new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, 30000m, "HP20261201-002", 3, 3 },
                    { 3, "cashier03", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 3, 69000m, "HP20261201-003", 6, 2 },
                    { 4, "cashier04", new DateTime(2026, 12, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), 4, 18000m, "HP20261201-004", 1, 4 },
                    { 5, "cashier05", new DateTime(2026, 12, 1, 13, 0, 0, 0, DateTimeKind.Unspecified), 5, 155000m, "HP20261201-005", 15, 2 },
                    { 6, "cashier06", new DateTime(2026, 12, 1, 14, 0, 0, 0, DateTimeKind.Unspecified), 6, 54000m, "HP20261201-006", 5, 3 },
                    { 7, "cashier07", new DateTime(2026, 12, 2, 8, 0, 0, 0, DateTimeKind.Unspecified), 7, 22500m, "HP20261202-001", 2, 5 },
                    { 8, "cashier08", new DateTime(2026, 12, 2, 9, 0, 0, 0, DateTimeKind.Unspecified), 8, 125000m, "HP20261202-002", 12, 2 },
                    { 9, "cashier01", new DateTime(2026, 12, 2, 10, 0, 0, 0, DateTimeKind.Unspecified), 9, 45000m, "HP20261202-003", 4, 2 },
                    { 10, "cashier02", new DateTime(2026, 12, 2, 11, 0, 0, 0, DateTimeKind.Unspecified), 10, 34000m, "HP20261202-004", 3, 3 },
                    { 11, "cashier03", new DateTime(2026, 12, 3, 8, 0, 0, 0, DateTimeKind.Unspecified), 11, 29000m, "HP20261203-001", 2, 2 },
                    { 12, "cashier04", new DateTime(2026, 12, 3, 9, 0, 0, 0, DateTimeKind.Unspecified), 12, 52000m, "HP20261203-002", 5, 2 },
                    { 13, "cashier05", new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Unspecified), 13, 68000m, "HP20261203-003", 6, 3 },
                    { 14, "cashier06", new DateTime(2026, 12, 3, 11, 0, 0, 0, DateTimeKind.Unspecified), 14, 30000m, "HP20261203-004", 3, 2 },
                    { 15, "cashier07", new DateTime(2026, 12, 3, 12, 0, 0, 0, DateTimeKind.Unspecified), 15, 8000m, "HP20261203-005", 0, 2 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 1, "893456789101", 1, 42000m, "Bánh Chocopie Orion hộp 12 cái", 54000m, 60, "Hộp" },
                    { 2, "893456789102", 1, 9000m, "Snack O'Star khoai tây 60g", 12500m, 150, "Gói" },
                    { 3, "893456789103", 2, 7500m, "Nước ngọt Coca-Cola lon 320ml", 10000m, 320, "Lon" },
                    { 4, "893456789104", 2, 4000m, "Nước khoáng Lavie chai 500ml", 6000m, 200, "Chai" },
                    { 5, "893456789105", 3, 28000m, "Sữa tươi Vinamilk hộp 1L", 34500m, 85, "Hộp" },
                    { 6, "893456789106", 3, 21000m, "Sữa đặc Ông Thọ lon 380g", 26000m, 110, "Lon" },
                    { 7, "893456789107", 4, 3500m, "Mì Hảo Hảo tôm chua cay 75g", 4500m, 500, "Gói" },
                    { 8, "893456789108", 5, 105000m, "Dầu ăn Simply can 2L", 125000m, 45, "Can" },
                    { 9, "893456789109", 5, 24000m, "Nước mắm Nam Ngư chai 900ml", 30000m, 90, "Chai" },
                    { 10, "893456789110", 6, 15000m, "Cá nục sốt cà Ba Cô Gái hộp 155g", 19000m, 130, "Hộp" },
                    { 11, "893456789111", 7, 23000m, "Nước rửa chén Sunlight chanh 750g", 29000m, 80, "Chai" },
                    { 12, "893456789112", 8, 35000m, "Dầu gội Clear chai 180ml", 45000m, 55, "Chai" },
                    { 13, "893456789113", 9, 18000m, "Khăn giấy lụa hộp 180 tờ", 25000m, 100, "Hộp" },
                    { 14, "893456789114", 13, 55000m, "Cà phê G7 hòa tan 3in1 hộp 21 gói", 68000m, 70, "Hộp" },
                    { 15, "893456789115", 14, 2500m, "Bút bi Thiên Long TL-027", 4000m, 200, "Cây" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 25000m, 1, 1, 1, 25000m },
                    { 2, 30000m, 2, 3, 3, 10000m },
                    { 3, 69000m, 3, 5, 2, 34500m },
                    { 4, 18000m, 4, 7, 4, 4500m },
                    { 5, 125000m, 5, 8, 1, 125000m },
                    { 6, 54000m, 6, 1, 1, 54000m },
                    { 7, 22500m, 7, 7, 5, 4500m },
                    { 8, 125000m, 8, 8, 1, 125000m },
                    { 9, 45000m, 9, 12, 1, 45000m },
                    { 10, 136000m, 10, 14, 2, 68000m },
                    { 11, 29000m, 11, 11, 1, 29000m },
                    { 12, 52000m, 12, 6, 2, 26000m },
                    { 13, 68000m, 13, 14, 1, 68000m },
                    { 14, 30000m, 14, 9, 1, 30000m },
                    { 15, 8000m, 15, 15, 2, 4000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
