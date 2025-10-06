using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai3
{
    class Program
    {
        static bool IsLeapYear(int year) {
            return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
        }
        static bool check(int day, int month, int year) {
            if (year < 1 || month < 1 || month > 12 || day < 1)
                return false;

            int[] daysInMonth = { 31, 28, 31, 30, 31, 30,
                              31, 31, 30, 31, 30, 31 };

            if (month == 2 && IsLeapYear(year))
                daysInMonth[1] = 29; 

            return day <= daysInMonth[month - 1];
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Nhập ngày: ");
            int d = int.Parse(Console.ReadLine());
            Console.Write("Nhập tháng: ");
            int m = int.Parse(Console.ReadLine());
            Console.Write("Nhập năm: ");
            int y = int.Parse(Console.ReadLine());
            if (check(d, m, y))
                Console.WriteLine($"Ngày {d}/{m}/{y} hợp lệ.");
            else
                Console.WriteLine($"Ngày {d}/{m}/{y} không hợp lệ.");
        }
    }
}
