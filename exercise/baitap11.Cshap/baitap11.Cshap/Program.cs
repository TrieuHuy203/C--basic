/*
 
 bài tập 11: sử dụng switch case
Viết chương trình khung tìm kiếm , cho ngừoi dùng nhập vào lựa chọn
1. tìm kiếm theo tên
2. tìm kiếm theo tác giả
3. tìm kiếm theo nhà xuất bản
4. tìm kiếm theo tiêu đề
 thoát nếu phím bấm không hợp l
 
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
            int a;
            Console.WriteLine("Bấm phím từ 1-4 để lựa chọn: ");
            a = int.Parse(Console.ReadLine());

            int phim = a;
            switch (phim)
            {
                case 1:
                    Console.WriteLine("tìm kiếm theo ");
                    break;
                case 2:
                    Console.WriteLine("tìm kiếm theo tác giả");
                    break;
                case 3:
                    Console.WriteLine("tìm kiếm theo nhà xuất bản");
                        break;
                case 4:
                    Console.WriteLine("tìm kiếm theo tiêu đề");
                    break;
                default:
                    Console.WriteLine(" Số nhập không hợp lệ");
                        break;
            }
            Console.ReadKey();
        }
    }
}



