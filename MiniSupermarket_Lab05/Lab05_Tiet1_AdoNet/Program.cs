/*
 * Ho ten sinh vien: Tran Minh Duong
 * Ma sinh vien: 2124110223
 * Ngay tao: 26/12/2026
 * Mo ta: Menu dieu huong chay 3 bai tap ADO.NET can ban (Tiet 1 - Buoi 5)
 */

using System;
using System.Text;
using Lab05_Tiet1_AdoNet.Exercises;

namespace Lab05_Tiet1_AdoNet
{
    internal class Program
    {
        public static readonly string ConnString =
            "Server=localhost;Port=3306;Database=TranMinhDuong_minimarket;User=root;Password=;";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("============================================================");
                Console.WriteLine("   LAB 05 - TIẾT 1: THỰC HÀNH ADO.NET CĂN BẢN (MYSQL)");
                Console.WriteLine("   Sinh viên: Tran Minh Duong - MSSV: 2124110223");
                Console.WriteLine("============================================================");
                Console.WriteLine("  1. Bài 1: Đếm tổng số mặt hàng (ExecuteScalar)");
                Console.WriteLine("  2. Bài 2: Cập nhật tồn kho sản phẩm (ExecuteNonQuery + Parameter)");
                Console.WriteLine("  3. Bài 3: Đọc danh sách sản phẩm (ExecuteReader)");
                Console.WriteLine("  4. Tiết 4: Thử nghiệm Transaction & Rollback");
                Console.WriteLine("  0. Thoát");
                Console.WriteLine("============================================================");
                Console.Write("Chọn bài thực hành (0-4): ");

                string? choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Bai1_DemSanPham_Scalar.Run(ConnString);
                        break;
                    case "2":
                        Bai2_CapNhatTonKho_NonQuery.Run(ConnString);
                        break;
                    case "3":
                        Bai3_DocDanhSach_DataReader.Run(ConnString);
                        break;
                    case "4":
                        Bai4_ThuNghiemTransaction_Rollback.Run(ConnString);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ! Nhấn phím bất kỳ để chọn lại...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
