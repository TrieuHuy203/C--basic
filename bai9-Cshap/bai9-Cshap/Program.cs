/*

BÀI 9 : Switch Case C#
 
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
            // 1. switch c
            // nhập vào 1 số kiểm tra tính chẳn lẻ
            int n;
            Console.WriteLine("Nhập n để kiểm tra: ");
            n = int.Parse(Console.ReadLine());
            int div = n % 2;
            switch (div)
            {
                case 0: // case 0: => div ==0
                    Console.WriteLine("Số chẳn");
                    break; // thoát khổi câu lênnh switch case khi nó đã xong câu lệnh này rồi

                default: // dạng như tất cả các trường hợp còn lại
                    Console.WriteLine("số lẻ");
                    break;

            }




            // 2. Thay đổi màu chữ
            Console.ForegroundColor = ConsoleColor.Blue; // change màu ký 
            
            Console.WriteLine(" CHƯƠNG TRÌNH TÌM ");
            Console.ForegroundColor = ConsoleColor.Black; // change màu ký tự
            Console.BackgroundColor = ConsoleColor.Red; // change màu nền
            Console.WriteLine(" 1. Tìm theo tên");
            Console.WriteLine(" 2. Tìm theo tác giả");
            Console.WriteLine(" 3. Tìm theo nhà xuất ");
            Console.WriteLine(" 4. Tìm theo tiêu đề");
            Console.WriteLine("  Bấm phím để lựa chọn");
            


            Console.ReadLine();



        }
    }
}
