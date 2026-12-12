
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    /// <summary>
    /// Thực thể quản lý hàng hóa và tồn kho
    /// Ánh xạ tương ứng với bảng Products
    /// </summary>
    [Table("Products")]
    public class Product
    {
        // 1. Khóa chính tự tăng
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        // 2. Mã vạch sản phẩm (duy nhất)
        [Required]
        [StringLength(50)]
        public string Barcode { get; set; } = string.Empty;

        // 3. Tên sản phẩm
        [Required]
        [StringLength(150)]
        public string ProductName { get; set; } = string.Empty;

        // 4. Khóa ngoại tham chiếu Categories
        [Required]
        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public virtual Category? Category { get; set; }

        // 5. Giá nhập kho
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal CostPrice { get; set; }

        // 6. Giá bán lẻ
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal SellingPrice { get; set; }

        // 7. Số lượng tồn kho
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        // 8. Đơn vị tính (Gói, Hộp, Chai, Lon...)
        [Required]
        [StringLength(20)]
        public string Unit { get; set; } = string.Empty;

        // Danh sách chi tiết hóa đơn
        [JsonIgnore]
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
            = new List<OrderDetail>();
    }
}
