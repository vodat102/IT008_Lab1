using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//nhap vao ngay, thang, nam cho biet ngay do la thu may trong tuan
namespace cau5
{ 
    public class WeekdayCalculator
    {
        /// Sử dụng Công thức Đồng dư Zeller để tính thứ trong tuần.
        public static int CalculateWeekday(int day, int month, int year)
        {
            // 1. Xử lý tháng 1 và tháng 2
            // Theo công thức Zeller, tháng 1 và tháng 2 được coi là tháng 13 và 14 của năm trước đó.
            if (month <= 2)
            {
                month += 12;
                year--;
            }

            // 2. Phân tách năm điều chỉnh thành Thế kỷ (J) và Năm trong thế kỷ (K)
            int q = day;
            int m = month; // Tháng đã điều chỉnh (3-14)
            int J = year / 100; // Thế kỷ (ví dụ: 2024 -> 20)
            int K = year % 100; // Năm trong thế kỷ (ví dụ: 2024 -> 24)

            // 3. Áp dụng Công thức Đồng dư Zeller
            // h = (q + [13(m+1)/5] + K + [K/4] + [J/4] + 5J) mod 7
            int h = (q + (13 * (m + 1)) / 5 + K + K / 4 + J / 4 - 2 * J);

            // 4. Tính Modulo 7
            int result = h % 7;

            if (result < 0)
            {
                result += 7; // Chỉnh sửa nếu kết quả là số âm vì trong C# toán tử % có thể trả về số âm.
            }

            return result;
        }

        public static string GetWeekdayName(int dayIndex)
        {
            string[] weekdays = { "Thứ Bảy", "Chủ Nhật", "Thứ Hai", "Thứ Ba", "Thứ Tư", "Thứ Năm", "Thứ Sáu" };
            return weekdays[dayIndex];
        }

        
    }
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
            Console.OutputEncoding = Encoding.UTF8;

            string ngay, thang, nam;
            Console.Write("Nhap ngay: ");
            ngay = Console.ReadLine();
            int day, month, year;
            while (!int.TryParse(ngay, out day) || day < 1 || day > 31)
            {
                Console.Write("Ngay nhap vao khong hop le. Vui long nhap lai ngay:");
                ngay = Console.ReadLine();
            }

            Console.Write("Nhap thang: ");
            thang = Console.ReadLine();
            while (!int.TryParse(thang, out month) || month < 1 || month > 12)
            {
                Console.Write("Thang nhap vao khong hop le. Vui long nhap lai thang:");
                thang = Console.ReadLine();
            }

            Console.Write("Nhap nam: ");
            nam = Console.ReadLine();
            while (!int.TryParse(nam, out year) || year < 0)
            {
                Console.Write("Nam nhap vao khong hop le. Vui long nhap lai nam:");
                nam = Console.ReadLine();
            } 
            Program p = new Program();
            if (!p.KiemTraNgayThang(day, month, year))
            {
                Console.WriteLine("Ngay thang nam khong ton tai");
                return;
            }
            int index = WeekdayCalculator.CalculateWeekday(day, month, year);
            Console.WriteLine($"Ngày {ngay}/{thang}/{nam} là : {WeekdayCalculator.GetWeekdayName(index)}");
        }
    }
}
