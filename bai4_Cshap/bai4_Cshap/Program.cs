

// BÀI 4: TOÁN TỬ GÁN, CÁC PHÉP TOÁN SO SÁNH TRONG C#
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai4_Cshap
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. toán tử gán
            float x , y;
            x = 5;
            y = 4;

            Console.WriteLine("x = " +x);
            x += y; // x = x + y

            Console.WriteLine("x = " + x);

            x %= y; // x = x % y;
            Console.WriteLine("x = " + x);





            // 2. phép so sánh


            Console.WriteLine("Mời bạn nhập só nguyên n: ");
            int n;
            n = int.Parse(Console.ReadLine());
            Console.WriteLine("Bạn vừa nhập số n = "+n);
            if (n % 2 == 0)
            {
                Console.WriteLine(
                    "Số  n mà bạn vừa nhập là số chăn");
            }
            else {
                Console.WriteLine("Số n mà bạn vửa nhập là só lẻ");
            }
            Console.ReadKey();
        }
    }
}
