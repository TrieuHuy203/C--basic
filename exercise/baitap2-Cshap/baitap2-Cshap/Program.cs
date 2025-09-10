
/*
 bài tâp 2:
Viết chương trình nhâp từ bàn phím bán kính r của đường , in ra kết  (cho pi=3.14)
a. Chu vi =?
b. diện tích =?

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
            double r;
            Console.WriteLine("Mời nhập vào bán kình của đường tròn ");
            r = double.Parse(Console.ReadLine());
            Console.WriteLine("Bạn đã nhập bán kính r = "+r);
            double chuVi = 2 * r * 3.14;
            double dienTich = 3.14 * (r * r);
            Console.WriteLine("Chu vi  = "+chuVi);
            Console.WriteLine("Diện tích = "+dienTich);
            Console.ReadLine();
        }
    }
}

