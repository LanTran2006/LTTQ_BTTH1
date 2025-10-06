using System;
using System.Collections.Generic;

namespace Bai6 {
    class Matrix {
        private List<List<int>> data;
        private int rows;
        private int cols;

        // Hàm kiểm tra số nguyên tố
        private bool LaSoNguyenTo(int n) {
            if (n < 2) return false;
            for (int i = 2; i <= (int)Math.Sqrt(n); i++) {
                if (n % i == 0) return false;
            }
            return true;
        }

        // Hàm tạo ma trận ngẫu nhiên n x m
        public Matrix(int n, int m) {
            rows = n;
            cols = m;
            data = new List<List<int>>();
            Random rand = new Random();

            for (int i = 0; i < rows; i++) {
                List<int> row = new List<int>();
                for (int j = 0; j < cols; j++) {
                    row.Add(rand.Next(0, 100)); // sinh số ngẫu nhiên [0,100)
                }
                data.Add(row);
            }
        }

        // a. Xuất ma trận
        public void XuatMaTran() {
            Console.WriteLine("Ma trận hiện tại:");
            foreach (var row in data) {
                foreach (var val in row) {
                    Console.Write($"{val,4}");
                }
                Console.WriteLine();
            }
        }

        // b. Tìm phần tử lớn nhất
        public int TimMax() {
            int max = data[0][0];
            foreach (var row in data)
                foreach (var val in row)
                    if (val > max) max = val;
            return max;
        }

        // b. Tìm phần tử nhỏ nhất
        public int TimMin() {
            int min = data[0][0];
            foreach (var row in data)
                foreach (var val in row)
                    if (val < min) min = val;
            return min;
        }

        // c. Tìm dòng có tổng lớn nhất
        public int DongCoTongLonNhat() {
            int chiSoDong = -1;
            int tongLonNhat = int.MinValue;

            for (int i = 0; i < rows; i++) {
                int tong = 0;
                for (int j = 0; j < cols; j++)
                    tong += data[i][j];

                if (tong > tongLonNhat) {
                    tongLonNhat = tong;
                    chiSoDong = i;
                }
            }
            return chiSoDong;
        }

        // d. Tính tổng các số không phải là số nguyên tố
        public int TongSoKhongNguyenTo() {
            int tong = 0;
            foreach (var row in data)
                foreach (var val in row)
                    if (!LaSoNguyenTo(val)) tong += val;

            return tong;
        }

        // e. Xóa dòng thứ k (chỉ số bắt đầu từ 0)
        public void XoaDongThuK(int k) {
            if (k >= 0 && k < rows) {
                data.RemoveAt(k);
                rows--;
            }
        }

        // f. Xóa cột chứa phần tử lớn nhất trong ma trận
        public void XoaCotChuaPhanTuLonNhat() {
            int maxVal = TimMax();
            int colToRemove = -1;

            // Tìm cột đầu tiên chứa phần tử lớn nhất
            for (int i = 0; i < rows && colToRemove == -1; i++) {
                for (int j = 0; j < cols; j++) {
                    if (data[i][j] == maxVal) {
                        colToRemove = j;
                        break;
                    }
                }
            }

            // Xóa cột đó khỏi tất cả các dòng
            if (colToRemove != -1) {
                foreach (var row in data) {
                    row.RemoveAt(colToRemove);
                }
                cols--;
            }
        }
    }

    class Program {
        static void Main(string[] args) {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Tạo ma trận ngẫu nhiên 3x5
            Matrix mat = new Matrix(3, 5);

            Console.WriteLine("=== Ma trận ban đầu ===");
            mat.XuatMaTran();

            // b. Tìm giá trị lớn nhất / nhỏ nhất
            Console.WriteLine($"\nGiá trị lớn nhất trong ma trận: {mat.TimMax()}");
            Console.WriteLine($"Giá trị nhỏ nhất trong ma trận: {mat.TimMin()}");

            // c. Dòng có tổng lớn nhất
            int dongMax = mat.DongCoTongLonNhat();
            Console.WriteLine($"\nDòng có tổng lớn nhất là dòng {dongMax}");

            // d. Tính tổng các số không nguyên tố
            Console.WriteLine($"Tổng các số không nguyên tố: {mat.TongSoKhongNguyenTo()}");

            // e. Xóa dòng có tổng lớn nhất
            Console.WriteLine($"\nXóa dòng {dongMax}...");
            mat.XoaDongThuK(dongMax);
            mat.XuatMaTran();

            // f. Xóa cột chứa phần tử lớn nhất
            Console.WriteLine("\nXóa cột chứa phần tử lớn nhất...");
            mat.XoaCotChuaPhanTuLonNhat();
            mat.XuatMaTran();

            Console.WriteLine("\n=== Hoàn thành ===");
        }
    }
}
