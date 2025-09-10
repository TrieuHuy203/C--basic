
/*

bài tập 3:
1. Viết chương trình nhập vào 2 số thực dương a , b từ bàn phím
a,b là chiều dài và chiều rộng của hình chữ nhật
      
2. In ra màn hình diện tích và chu vi của hình chữ nhật đó



 */




using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitap3_Cshap
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a, b;
            Console.WriteLine("Nhập vào chiều dài a  của hình chữ nhật: ");
            a = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập vào chiều rộng b của hình chữ nhật");
            b = double.Parse(Console.ReadLine());
            double dienTich = a * b;
            double chuVi = (a + b) * 2;
            Console.WriteLine("Diện tích của hình chữ nhật là :"+dienTich);
            Console.WriteLine("Chu vi của hình chữ nhật là: "+chuVi);
            Console.ReadLine();

        }
    }
}
