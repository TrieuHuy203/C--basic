/*
 
 BÀI 8 : TOÁN TỬ 3 NGÔI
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
          

            Console.OutputEncoding = Encoding.UTF8;
            // nhập vào bàn phím 1 số kiểm tra số đó chẳn hay lẻ
            int n;
            Console.WriteLine("Nhập vào giá trị n để kiểm tra tính chẳn lẻ: ");
            n = int.Parse(Console.ReadLine());
            string ketQua = (n % 2 == 0) ? "chẳn" : "lẻ";
            Console.WriteLine(ketQua);
            Console.ReadKey();
        }
    }
}
