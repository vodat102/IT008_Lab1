using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//tao ma tran n dong, m cot thuc hien cac thao tac theo yeu cau
namespace cau6
{
    internal class Program
    {
        //ham tim so lon nhat trong mang 2 chieu
         static int timSoLonNhat(int[,] a, int hang, int cot)
        {
            int max = a[0, 0];
            for (int i = 0; i < hang; i++)
            {
                for (int j = 0; j < cot; j++)
                {
                    if (a[i, j] > max)
                    {
                        max = a[i, j];
                    }
                }
            }
            return max;
        }
        //ham tim so nho nhat trong mang 2 chieu
        static int timSoNhoNhat(int[,] a, int hang, int cot)
        {
            int min =a[0, 0];
            for (int i = 0; i < hang; i++)
            {
                for (int j = 0; j < cot; j++)
                {
                    if (a[i,j] < min)
                    {
                        min = a[i, j];
                    }
                }
            }
            return min;
        }
        //ham xac dinh vi tri cac cot chua phan tu lon nhat
        static List<int> timCotChuaPhanTuLonNhat(int[,] a, int hang, int cot)
        {       
            int max = timSoLonNhat(a, hang, cot);
            List<int> danhSachViTri = new List<int>();
            for (int j = 0; j < cot; j++)
            {
                for (int i = 0; i < hang; i++)
                {
                    if (a[i, j] == max)
                    {
                        if (!danhSachViTri.Contains(j)) // Check if the column index is already in the list
                        {
                            danhSachViTri.Add(j);
                        }
                        break; // No need to check further in this column
                    }
                }
            }
            return danhSachViTri;
        }

        //ham tim dong co tong lon nhat
        static List<int> timDongCoTongLonNhat(int[,] a, int hang, int cot)
        {
            int maxSum = int.MinValue;
            List<int> danhSachViTri = new List<int>(); // Initialize the list
            int rowIndex = -1;
            for (int i = 0; i < hang; i++)
            {
                int sum = 0;
                for (int j = 0; j < cot; j++)
                {
                    sum += a[i, j];
                }
                if (sum > maxSum)
                {
                    maxSum = sum;
                    rowIndex = i;
                }
            }
            for (int i = 0; i < hang; i++)
            {
                int tong = 0;
                for (int j = 0; j < cot; j++)
                {
                    tong += a[i, j];
                }
                if (tong == maxSum)
                {
                    danhSachViTri.Add(i);
                }
            }
            return danhSachViTri;
        }
        //ham kiem tra so nguyen to
        static bool soNguyenTo(int n)
        {
            if (n < 2) return false;
            for(int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n%i == 0)
                {
                    return false;
                }
            }
            return true;
        }
        static void Main(string[] args)
        {
            string n, m;
            Console.Write("Nhap so dong: ");
            int hang;
            n = Console.ReadLine();
            while (!int.TryParse(n, out hang) || hang <= 0)
            {
                Console.WriteLine("Dau vao chua hop le. Vui long nhap lai.");
                Console.Write("Nhap lai so dong: ");
                n = Console.ReadLine();
            }
            Console.Write("Nhap so cot: ");
            int cot;
            m = Console.ReadLine();
            while (!int.TryParse(m, out cot) || cot <= 0)
            {
                Console.WriteLine("Dau vao chua hop le. Vui long nhap lai.");
                Console.Write("Nhap lai so cot: ");
                m = Console.ReadLine();
            }
           
            int[,] a = new int[hang, cot];
            Random random = new Random();
            for (int i = 0; i < hang; i++)
            {
                for (int j = 0; j < cot; j++)
                {
                    a[i, j] = random.Next(1, 100);
                }
            }
            //a.Xuất ma trận
            for (int i = 0; i < hang; i++)
            {
               for (int j = 0; j < cot; j++)
                {
                    Console.Write(a[i, j] + " ");
                }
                Console.WriteLine();
            }
            //b.Tìm phần tử lớn nhất / nhỏ nhất
            int max = timSoLonNhat(a, hang, cot);
            Console.WriteLine("Phan tu lon nhat trong ma tran la: " + max);
            int min = timSoNhoNhat(a, hang, cot);
            Console.WriteLine("Phan tu nho nhat trong ma tran la: " + min);
            //c.Tìm dòng có tổng lớn nhất
            List<int> danhSachViTri = timDongCoTongLonNhat(a, hang, cot);
            Console.Write("Cac dong co tong lon nhat la: ");
            while(danhSachViTri.Count > 0)
            {
                Console.Write(danhSachViTri[0] + " ");
                danhSachViTri.RemoveAt(0);
            }
            //d.Tính tổng các số không phải là số nguyên tố
            int tongKhongNguyenTo = 0;
            for (int i = 0; i < hang; i++)
            {
                for (int j = 0; j < cot; j++)
                {
                    if (!soNguyenTo(a[i,j]))
                    {
                        tongKhongNguyenTo += a[i, j];
                    }
                }
            }
            Console.WriteLine("\nTong cac so khong phai la so nguyen to trong ma tran la: " + tongKhongNguyenTo);
            //e.Xóa dòng thứ k trong ma trận
            string k;
            Console.Write("Nhap dong k can xoa: ");
            int dongK;
            k = Console.ReadLine();
            while (!int.TryParse(k, out dongK) || dongK < 0 || dongK >= hang)
            {
                Console.WriteLine("Dau vao chua hop le. Vui long nhap lai.");
                Console.Write("Nhap dong k can xoa: ");
                k = Console.ReadLine();
            }
            int[,] newMatrix = new int[hang - 1, cot];
            int newRow = 0;
            for (int i = 0; i < hang; i++)
            {
                if (i != dongK)
                {
                    for (int j = 0; j < cot; j++)
                    {
                        newMatrix[newRow, j] = a[i, j];

                    }
                    newRow++;
                }
            }
            Console.WriteLine("Ma tran sau khi xoa dong thu " + dongK + " la: ");
            for (int i = 0; i < hang - 1; i++)
            {
                for (int j = 0; j < cot; j++)
                {
                    Console.Write(newMatrix[i, j] + " ");
                }
                Console.WriteLine();
            }
            //f.Xóa cột chứa phần tử lớn nhất trong ma trận
            //thuc hien xoa cot sau khi da co danh sach vi tri cot chua phan tu lon nhat
            List<int> danhSachCot = timCotChuaPhanTuLonNhat(a, hang, cot);
            int soCotCanXoa = danhSachCot.Count;
            int newCot = cot - soCotCanXoa;
            if (newCot <= 0)
            {
                Console.WriteLine("Ma tran da bi xoa sach tat ca cac cot!");
                return;
            }
            int[,] newMatrix2 = new int[hang, cot - soCotCanXoa];
            for (int i = 0; i < hang; i++)
            {
                int newCol = 0;
                for (int j = 0; j < cot; j++)
                {
                    if (!danhSachCot.Contains(j))
                    {
                        newMatrix2[i, newCol] = a[i, j];
                        newCol++;
                    }
                }
            }
            Console.WriteLine("Ma tran sau khi xoa cot chua phan tu lon nhat la: ");
            for (int i = 0; i < hang; i++)
            {
                for (int j = 0; j < newCot; j++)
                {
                    Console.Write(newMatrix2[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
