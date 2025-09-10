/*

bài tập 16 :
Viết chưong trình tính :
tính tổng S = 1!+2!+3!....10!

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
            int gt = 1;
            int tong = 0;
            for (int i  = 1; i <= 10; i++)
            {
                gt *= i;
                Console.WriteLine("{0}! = {1}",i,gt);
                tong += gt;
           

            }
                 Console.WriteLine("S = {0}",tong);
            Console.ReadLine();
        }

    }
}

