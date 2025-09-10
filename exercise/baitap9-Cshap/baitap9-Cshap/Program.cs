/*
 
 
 bài tập 9: Viết chương trình nhập vào tháng trong năm , cho biết tháng đó thuộc quý  
 
 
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
            int thang;
            Console.WriteLine("Mời nhập 1 tháng để kiểm tra:");
            thang = int.Parse(Console.ReadLine());
            if (thang == 1 || thang == 2 || thang == 3)
            {
                Console.WriteLine(" Tháng bạn vừa nhập thuộc quý 1");
            }
            else if (thang == 4 || thang == 5 || thang == 6)
            {
                Console.WriteLine(" Tháng bạn vừa nhập thuộc quý 2");
            }
            else if (thang == 7 || thang == 8 || thang == 9)
            {
                Console.WriteLine(" Tháng bạn vừa nhập thuộc quý 3");
            }
            else {
                Console.WriteLine(" Tháng bạn vừa nhập thuộc quý 4");
            }

            Console.ReadKey()
;        }
    }
}



