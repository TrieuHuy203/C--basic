/*
 Viết chương trình khai báo các biến sau:
1. họ tên
2. điểm toán
3. điểm văn
Cho người dùng nhập vào tên, điểm toán, điểm văn
Xuất ra màn hình:
Học sinh tên Toàn có điểm toán là 9.5, điểm văn là 8.0

 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai2_Cshap
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            string hoTen;
            float diemToan, diemVan;
            Console.WriteLine("Mời nhập vào họ : ");
            //Console.ReadLine() đọc dữ liệu
            hoTen = Console.ReadLine(); // đây là code để người dùng nhập vào [mặc định là kiểu string , nếu kiểu khác thì cần phải ép ]


            Console.WriteLine("Mời nhập vào điểm toán: ");
            diemToan = float.Parse(Console.ReadLine());

            Console.WriteLine("Mời nhập vào điểm v: ");
            diemVan = float.Parse(Console.ReadLine());
            Console.WriteLine("Học sinh {0}, có điểm toán là {1}, điểm văn là {2}", hoTen, diemToan, diemVan);
            Console.ReadLine();


        }
    }
}
