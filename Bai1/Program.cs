using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai1 {
    class Program {
        // Hàm kiểm tra số nguyên tố
        static bool IsPrime(int n) {
            if (n < 2) return false;
            if (n % 2 == 0) return n == 2;

            int limit = (int)Math.Sqrt(n);
            for (int i = 3; i <= limit; i += 2)
                if (n % i == 0) return false;

            return true;
        }

        // Hàm kiểm tra số chính phương
        static bool IsPerfectSquare(int n) {
            if (n < 0) return false;
            int root = (int)Math.Sqrt(n);
            return root * root == n;
        }

        static void Main(string[] args) {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Nhập số phần tử n
            Console.Write("Nhập số phần tử của mảng: ");
            int n = int.Parse(Console.ReadLine());

            // Tạo danh sách chứa các số nguyên ngẫu nhiên
            List<int> nums = new List<int>();
            Random rnd = new Random();
            for (int i = 0; i < n; i++) {
                nums.Add(rnd.Next(1, 101)); // sinh số ngẫu nhiên từ 1 đến 100
            }

            // In ra mảng vừa tạo
            Console.WriteLine("\nMảng vừa tạo là:");
            Console.WriteLine(string.Join(" ", nums));

            // a. Tính tổng các số lẻ trong mảng
            int tongLe = nums.Where(a => a % 2 != 0).Sum();

            // b. Đếm số nguyên tố trong mảng
            int demNguyenTo = nums.Count(IsPrime);

            // c. Tìm số chính phương nhỏ nhất (nếu không có trả về -1)
            int soChinhPhuongNhoNhat = nums.Where(IsPerfectSquare).DefaultIfEmpty(-1).Min();

            // Hiển thị kết quả
            Console.WriteLine("\n--- Kết quả ---");
            Console.WriteLine($"Tổng các số lẻ trong mảng: {tongLe}");
            Console.WriteLine($"Số lượng số nguyên tố trong mảng: {demNguyenTo}");
            Console.WriteLine($"Số chính phương nhỏ nhất: {soChinhPhuongNhoNhat}");
        }
    }
}




