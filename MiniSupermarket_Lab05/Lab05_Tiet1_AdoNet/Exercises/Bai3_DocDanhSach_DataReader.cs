/*
 * Ho ten sinh vien: Tran Minh Duong
 * Ma sinh vien: 2124110223
 * Ngay tao: 26/12/2026
 * Mo ta: Bai tap 3 - Doc danh sach san pham bang MySqlDataReader
 */

using System;
using MySqlConnector;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai3_DocDanhSach_DataReader
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI TẬP 3: DUYỆT DANH SÁCH BẰNG DATAREADER ===");

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                try
                {
                    string query = @"SELECT ProductId, Barcode, ProductName, SellingPrice AS Price, StockQuantity
                                     FROM Products
                                     ORDER BY ProductId ASC";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        connection.Open();

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            Console.WriteLine("--------------------------------------------------------------------------------");
                            Console.WriteLine(string.Format("{0,-6} | {1,-14} | {2,-35} | {3,12} | {4,8}",
                                "MÃ SP", "MÃ VẠCH", "TÊN SẢN PHẨM", "ĐƠN GIÁ", "TỒN KHO"));
                            Console.WriteLine("--------------------------------------------------------------------------------");

                            int stt = 0;
                            while (reader.Read())
                            {
                                stt++;
                                int id = Convert.ToInt32(reader["ProductId"]);
                                string barcode = reader["Barcode"].ToString() ?? "";
                                string name = reader["ProductName"].ToString() ?? "";
                                decimal price = Convert.ToDecimal(reader["Price"]);
                                int stock = Convert.ToInt32(reader["StockQuantity"]);

                                Console.WriteLine(string.Format("{0,-6} | {1,-14} | {2,-35} | {3,12:N0} đ | {4,8}",
                                    id, barcode, name, price, stock));
                            }

                            Console.WriteLine("--------------------------------------------------------------------------------");
                            Console.WriteLine($"-> Tổng cộng đã đọc thành công: {stt} mặt hàng từ MySQL.");
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine($"[LỖI SQL]: {ex.Message}");
                }
            }

            Console.WriteLine("-> Hoàn thành Tiết 1. Nhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }
}
