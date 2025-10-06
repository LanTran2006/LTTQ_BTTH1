using System;

namespace Bai2 {
    class Program {
        // Hàm kiểm tra số nguyên tố
        static bool LaSoNguyenTo(int n) {
            if (n < 2) return false; // Số nhỏ hơn 2 không phải là số nguyên tố

            for (int i = 2; i <= Math.Sqrt(n); i++) {
                if (n % i == 0)
                    return false;
            }
            return true;
        }

        static void Main(string[] args) {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // Hỗ trợ tiếng Việt trong console

            // Nhập số nguyên dương n
            Console.Write("Nhập số nguyên dương n: ");
            int n = int.Parse(Console.ReadLine());

            int tongNguyenTo = 0;

            // Duyệt tất cả các số nhỏ hơn n
            for (int i = 2; i < n; i++) {
                if (LaSoNguyenTo(i))
                    tongNguyenTo += i;
            }

            // Xuất kết quả
            Console.WriteLine($"\nTổng các số nguyên tố nhỏ hơn {n} là: {tongNguyenTo}");
        }
    }
}
