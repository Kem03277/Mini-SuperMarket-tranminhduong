/*
 * Ho ten sinh vien: Tran Minh Duong
 * Ma sinh vien: 2124110223
 * Ngay tao: 26/12/2026
 * Mo ta: Bai tap 1 - Dem tong so mat hang bang ExecuteScalar()
 */

using System;
using MySqlConnector;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai1_DemSanPham_Scalar
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI TẬP 1: ĐẾM TỔNG SỐ LƯỢNG MẶT HÀNG ===");

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                try
                {
                    string query = "SELECT COUNT(*) FROM Products";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        connection.Open();
                        Console.WriteLine("-> Đã kết nối thành công tới MySQL!");

                        object? result = command.ExecuteScalar();
                        int totalCount = Convert.ToInt32(result);

                        Console.WriteLine($"-> Tổng số mặt hàng hiện có trong kho siêu thị: {totalCount} sản phẩm.");
                    }
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine($"[LỖI SQL]: Không thể truy vấn CSDL. Chi tiết: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[LỖI HỆ THỐNG]: {ex.Message}");
                }
            }

            Console.WriteLine("-> Nhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
