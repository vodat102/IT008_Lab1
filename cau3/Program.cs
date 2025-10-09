using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Viết chương trình nhập ngày tháng năm, cho biết ngày tháng năm đó có hợp lệ không ?
namespace cau3
{
    internal class Program
    {
        bool KiemTraNamNhuan(int year)
        {
            if (year % 400 == 0 || (year % 4 == 0 && year % 100 != 0))
                return true;
            return false;
        }
        bool KiemTraNgayThang(int day, int month, int year)
        {
            if (year < 0 || month < 1 || month > 12 || day < 1 || day > 31)
                return false;
            int[] ngayTrongThang = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            if (KiemTraNamNhuan(year))
                ngayTrongThang[1] = 29;
            if (day > ngayTrongThang[month - 1])
                return false;
            return true;
        }

        static void Main(string[] args)
        {
            Console.WriteLine( "Nhap vao ngay, thang, nam ban can kiem tra: ");
            string ngay, thang, nam;
            Console.Write("Nhap ngay: ");
            ngay = Console.ReadLine();
            int day;
            while (!int.TryParse(ngay, out day) || day < 1 || day > 31)
            {
                Console.WriteLine("Dau vao chua hop le. Vui long nhap lai.");
                Console.Write("Nhap lai ngay: ");
                ngay =  Console.ReadLine();

            }
            Console.Write("Nhap thang: ");
            thang = Console.ReadLine();
            int month;
            while (!int.TryParse(thang, out month) || month < 1 || month > 12)
            {
                Console.WriteLine("Dau vao chua hop le. Vui long nhap lai.");
                Console.Write("Nhap lai thang: ");
                thang = Console.ReadLine();
            }
            Console.Write("Nhap nam: ");
            nam = Console.ReadLine();
            int year;
            while (!int.TryParse(nam, out year) || year < 0)
            {
                Console.WriteLine("Dau vao chua hop le. Vui long nhap lai.");
                Console.Write("Nhap lai nam: ");
                nam = Console.ReadLine();
            }
            Program p = new Program();
            if (p.KiemTraNgayThang(day, month, year))
                Console.WriteLine("{0}/{1}/{2} la ngay thang nam hop le", ngay, thang, nam);
            else
                Console.WriteLine("{0}/{1}/{2} la ngay thang nam KHONG hop le", ngay, thang, nam);
        }
    }
}
