/*

bài tập 8:
Giải phương trình bậc 2

 
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai1_Cshap
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float a, b, c, delta;
            Console.WriteLine("Mời nhập vào giá trị của a:");
            a = float.Parse(Console.ReadLine());
            Console.WriteLine("Mời nhập vào gái trị của b:");
            b = float.Parse(Console.ReadLine());
            Console.WriteLine("Mời nhập vào giá trị của c: ");
            c = float.Parse(Console.ReadLine());
            delta = (b * b) - 4 * a * c;

            if (delta < 0) {
                Console.WriteLine("Phưuong trình vô nghiệm");
            } else if (delta ==0) {
                float x = -b / (2 * a);
                Console.WriteLine("Phương trình có nghiệm kép là x1 = x2 =  {0}",x);

            }
            else
            {
                float x1 =(float) (-b + Math.Sqrt(delta)) / (2 * a);
                float x2 = (float)(-b - Math.Sqrt(delta)) / (2 * a);
                Console.WriteLine("Phương trình có 2 nghiệm pb ");
                Console.WriteLine("X1 = {0}, x2 = {1}",x1,x2);

            }
            Console.ReadKey();

        }
    }
}



