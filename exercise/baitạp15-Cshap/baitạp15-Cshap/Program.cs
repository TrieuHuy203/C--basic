/*
 
baì tập 15:
Viết chương trình
tìm những số chia hết cho 3 từ 10 đến 50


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

            for (int i = 10; i <= 50; i++)
            {

                if (i % 3 == 0) {

                    Console.WriteLine("số chia hết cho 3 từ [10;50] là :" + i);
                }

            }

            Console.ReadLine();

        }
    }
}



