using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Viết chương trình nhập số nguyên dương n, tính tổng các số nguyên tố < n và xuất kết quả ra màn hình. 
namespace cau2
{
    internal class Program
    {
        static bool laSoNguyenTo(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0) return false;
            }
            return true;
        }
        static void Main(string[] args)
        {
            string n;
            Console.Write("Nhap n: ");
            n = Console.ReadLine();
            int result;
            while (!int.TryParse(n, out result))
            {
                Console.WriteLine("Dau vao chua hop le. Vui long nhap lai.");
                Console.Write("Nhap n: ");
                n = Console.ReadLine();

            }
            long tongNguyenTo = 0;
         
                for (int i = 2; i < result; i++)
                {
                    if (laSoNguyenTo(i))
                    {
                        tongNguyenTo += i;
                    }
                }
            Console.WriteLine("Tong cac so nguyen to nho hon {0} la: {1}", n, tongNguyenTo);
        }
    }
}
