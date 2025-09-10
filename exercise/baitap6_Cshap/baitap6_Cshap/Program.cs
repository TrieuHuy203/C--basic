/*
 
bài tập 6:
Viết chương trình nhập vào 1 năm dương lịch , kiểm tra năm đó có phải là năm nhuận hay khôgn


 */



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitap6_Cshap
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Nhập vào 1 năm để kiểm tra xem năm đó có phải là năm nhuận không:");
            int nam;
            nam = int.Parse(Console.ReadLine());
            Console.WriteLine("Bạn đã nhập năm {0}",nam);
            if ((nam % 4 == 0) && (nam % 100 != 0) || (nam % 400 == 0))
            {
                Console.WriteLine("Năm {0} là năm nhuận", nam);
            }
            else {
                Console.WriteLine("Năm {0} không phải là năm nhuận",nam);
            }
            Console.ReadLine()
            ;        }
    }
}



