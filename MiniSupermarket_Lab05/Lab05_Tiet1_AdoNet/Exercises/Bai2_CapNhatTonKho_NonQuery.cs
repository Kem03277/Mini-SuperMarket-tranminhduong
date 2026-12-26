/*
 * Ho ten sinh vien: Tran Minh Duong
 * Ma sinh vien: 2124110223
 * Ngay tao: 26/12/2026
 * Mo ta: Bai tap 2 - Cap nhat ton kho san pham bang ExecuteNonQuery() va Parameter
 */

using System;
using MySqlConnector;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai2_CapNhatTonKho_NonQuery
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI TẬP 2: CẬP NHẬT TỒN KHO AN TOÀN VỚI PARAMETER ===");

            int maSanPhamCanSua = 1;
            int soLuongTonKhoMoi = 250;

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                try
                {
                    string updateSql = @"UPDATE Products
                                         SET StockQuantity = @Stock
                                         WHERE ProductId = @Id";

                    using (MySqlCommand command = new MySqlCommand(updateSql, connection))
                    {
                        command.Parameters.AddWithValue("@Stock", soLuongTonKhoMoi);
                        command.Parameters.AddWithValue("@Id", maSanPhamCanSua);

                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Console.WriteLine($"-> THÀNH CÔNG: Đã cập nhật tồn kho cho Sản phẩm ID = {maSanPhamCanSua} thành {soLuongTonKhoMoi} đơn vị.");
                            Console.WriteLine($"-> Số dòng dữ liệu bị ảnh hưởng: {rowsAffected} dòng.");
                        }
                        else
                        {
                            Console.WriteLine($"-> CẢNH BÁO: Không tìm thấy sản phẩm có ID = {maSanPhamCanSua} để cập nhật.");
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine($"[LỖI SQL]: {ex.Message}");
                }
            }

            Console.WriteLine("-> Nhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
