using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cau1
{
   
    internal class Program
    {
        static bool soNguyenTo(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0) return false;
            }
            return true;
        }
        static bool soChinhPhuong(int n)
        {
            int sqr = (int)Math.Sqrt(n);
            return (sqr * sqr == n);
        }


        static void Main(string[] args)
        {
            //sinh so ngau nhien
            string  n;
            Console.Write("Nhap n: ");
            n = Console.ReadLine();
            int result;
            while (!int.TryParse(n, out result) || result <= 0)
            {
                Console.WriteLine("Dau vao chua hop le. Vui long nhap lai.");
                Console.Write("Nhap n: ");
                n = Console.ReadLine();

            }

                int[] arr = new int[result];
            Random random = new Random();
            for (int i = 0; i < result; i++)
            {
                arr[i] = random.Next(1, 100);
            }
            //a.Tính tổng các số lẻ trong mảng
            long sum = 0;
            for (int i = 0; i < result; i++)
            {
                if (arr[i]%2 != 0)
                {
                    sum+= arr[i];
                }
            }
            //*thuc hien in mang để dễ kiểm tra
            for (int i = 0; i < result; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine("Tong cac so le trong mang la: " + sum);
            //b.Đếm số nguyên tố trong mảng
            int cnt = 0;
            for (int i = 0; i < result; i++)
            {
                if (soNguyenTo(arr[i]) == true)
                {
                    cnt++;
                }
            }
            Console.WriteLine("So nguyen to trong mang la: " + cnt);
            //c.Tìm số chính phương nhỏ nhất(nếu không có hàm trả về -1)
            int minChinhPhuong = 1000001;
            for (int i = 0; i < result; i++)
            {
                if (soChinhPhuong(arr[i]) && arr[i]<minChinhPhuong)
                {
                    minChinhPhuong = arr[i];
                }
            }
            if (minChinhPhuong == 1000001)
            {
                minChinhPhuong = -1;
            }
            Console.WriteLine("So chinh phuong nho nhat trong mang la: " + minChinhPhuong);
        }
    }
}
