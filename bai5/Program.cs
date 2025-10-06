using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai5 {
    class Program {
        static void Main(string[] args) {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Nhập ngày: ");
            int d = int.Parse(Console.ReadLine());

            Console.Write("Nhập tháng: ");
            int m = int.Parse(Console.ReadLine());

            Console.Write("Nhập năm: ");
            int y = int.Parse(Console.ReadLine());
            try {
                DateTime currentDate = new DateTime(y, m, d);
                Console.WriteLine($"Ngày {d}/{m}/{y} là {currentDate.DayOfWeek}");
            }
            catch (Exception err) {
                Console.WriteLine(err.Message);
            }
        }
    }
}
