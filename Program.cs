using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bài_tập_C__cơ_bản___Ngân_Huệ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a;
            int b;
            int c = 0;
            Console.WriteLine("Nhap a: ");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nhap b: ");
            b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Truoc khi hoan doi: a = {0}, b = {1}", a, b);
            c = a;
            a = b;
            b = c;
            Console.WriteLine("Sau khi hoan doi: a = {0}, b = {1}", a, b);
            Console.ReadLine();
        }
    }
}
