using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai4
{
    class Program
    {
        static bool IsLeapYear(int y) {
            
            return (y % 4 == 0 && y % 100 != 0) || (y % 400 == 0);
        }

        static int GetDaysInMonth(int m, int y) {
            List<int> daysInMonth = new List<int>{ 31, 28, 31, 30, 31, 30,
                              31, 31, 30, 31, 30, 31 };

            if (m == 2 && IsLeapYear(y))
                return 29; 
            return daysInMonth[m - 1];
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Nhập tháng: ");
            int m = int.Parse(Console.ReadLine());

            Console.Write("Nhập năm: ");
            int y = int.Parse(Console.ReadLine());

            if (m < 1 || m > 12 || y < 1) {
                Console.WriteLine("Dữ liệu không hợp lệ.");
                return;
            }

            int res = GetDaysInMonth(m, y);
            Console.WriteLine($"Tháng {m}/{y} có {res} ngày.");
        }
    }
}
