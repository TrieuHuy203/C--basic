/*
 
 bài tập 10:
Viết chương trình nhập vào điểm trung bình và xếp loại theo tiêu chuẩn sau
- sử dụng toán tử 3 ngôi

 
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bait10_Cshap
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float dtb;
            Console.WriteLine("Nhập vào điểm trung bình để kiểm tra: ");
            Console.WriteLine(dtb = float.Parse(Console.ReadLine()));
            Console.WriteLine("Điểm Trung Bình: {0}",dtb);
      


            string xepLoai = (dtb >= 8) ? "Loại Giỏi" : (dtb < 8 && dtb >= 6.5) ? "Loại Khá" : (dtb < 6.5 && dtb >= 5) ? "Loại TB" : "Loại Yếu";

            Console.WriteLine(xepLoai);
            Console.ReadKey();
        }
    }
}

