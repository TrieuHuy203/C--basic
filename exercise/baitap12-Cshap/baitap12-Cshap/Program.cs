/*
 
bài tập 12: VIết chương trình nhập vào số nguyên n
in ra kết quả n!
- dùng vòng lặp for
- dùng vòng lặp  while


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



            /*
             
            Giai thừa (n!) là tích các số từ 1 → n.
Ví dụ:
5! = 1 × 2 × 3 × 4 × 5 = 120
0! = 1 (theo quy ước toán học). 
             
             */
            // 1. dùng for 

            int n;
            Console.WriteLine("Mời bạn nhập vào số nguyên n để tính giai thừa:");
            n = int.Parse(Console.ReadLine());
            // kiểm tra điều kiện số đẻ tính !
            while (n < 0)
            {

                Console.WriteLine("bạn đã nhập sai (n > 0 ) mời nhập lại:");
                n = int.Parse(Console.ReadLine());

            }
            int gt = 1;
            for (int i = 1; i <= n; i++)
            {
                gt *= i;
                Console.WriteLine("Kết quả cúa {0}! = {1}",n,gt);

            }





            // 2. while


            int m;
            int giaithua = 1;
            int i = 1;
            m = int.Parse(Console.ReadLine());
            while (i<=m) {
                giaithua *= i;
                i++;
                Console.WriteLine("{0}! = {1}",m,giaithua);
            }
            Console.ReadKey();
            }

        }
    }




