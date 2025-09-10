

/*
bài tâp 4 :
Tìm x , y khi biết tổng và hiệu của chún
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
            double tong, hieu;
            Console.WriteLine("Mời nhập vào tổng: ");
            tong = double.Parse(Console.ReadLine());
            Console.WriteLine("Mời nhập hiệu");
            hieu = double.Parse(Console.ReadLine());
            double x,y;
            y = (hieu - tong) / 2;
            x = tong -y ;
            
            Console.WriteLine("x = {0}, y = {1}", x, y);
            Console.ReadLine();
        }
    }
}



