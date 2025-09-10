

/*
 

BÀI 14: CHAR# VÀ CHAR meth  */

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
            // char (viết tắt của character) là kiểu dữ liệu lưu trữ một ký tự duy nhất.
            //Nó được đặt trong dấu nháy đơn ' ' (khác với string dùng nháy kép " ").
            char c1 = 'A';
            char c2 = '5';
            char c3 = '$';

            Console.WriteLine(c1); // In ra: A
            Console.WriteLine(c2); // In ra: 5
            Console.WriteLine(c3); // In ra: $


            // cách 2 :
            char ch2 = (char)64; // 66 là sô thứ tự của ký tự đặt biệt trong bảngý
            Console.WriteLine(" ký tự đặt biệt là: " + ch2);
            Console.WriteLine(" kiểu k tự đặt biệt là: "+ch2.GetType().ToString());



            // ép kiểu cha cho dữ liêu nhập vào
            Console.WriteLine(" nhập đi: ");
            char ch3;
            ch3 = char.Parse(Console.ReadLine());
            Console.WriteLine(ch3);
            Console.WriteLine(" kiểu dữ liệu sau khi ép kiểu :"+ch3.GetType().ToString());
            // chuyển đổi kiểu dữ liệu
            char ch4 = Convert.ToChar("c");
            Console.WriteLine("kiẻu:"+ch3.GetType().ToString());

            // ứng dụng thực tế :
            // kiểm tra xem ngừoi dùng nhập vào ký tự gì / hoặc xây dựng ứng dụng nhập mật khẩu
            Console.Write("Nhập 1 ký tự: ");
            char input = char.Parse(Console.ReadLine());

            if (char.IsDigit(input))
                Console.WriteLine("Bạn nhập số.");
            else if (char.IsLetter(input))
                Console.WriteLine("Bạn nhập chữ cái.");
            else
                Console.WriteLine("Bạn nhập ký tự đặc biệt.");
            /*
             2. Xây dựng chương trình nhập mật khẩu
Khi nhập mật khẩu, ta có thể kiểm tra:
Có ít nhất 1 chữ in hoa (char.IsUpper)
Có ít nhất 1 chữ thường (char.IsLower)
Có ít nhất 1 số (char.IsDigit)
Có ít nhất 1 ký tự đặc biệt (char.IsSymbol hoặc char.IsPunctuation)
             
             */


            // so sánh 3 ký tự (compare) => trả về 1 số nguyên
            char ch6 = 'a'; // bảng mã hoá ASCII = 97
            char ch9 = 'b'; // bảng mã hoá ASCII = 98
            char ch10 = 'a';

            Console.WriteLine(ch6.CompareTo(ch9)); // kết quả ra -1 (97-98 = -1)



            // so sánh 2 ký tự sử dụng (equals) : trả về true or false (kiểm tra xem 2 ký tự có bằng nhau không sử dụng bảng )
            Console.WriteLine(ch6.Equals(ch9)); // flase
            Console.WriteLine(ch6.Equals(ch10));  //




            // các phương thức
            char c = 'a';


            // kiểm tra có phải chữ cái không
            Console.WriteLine(char.IsLetter(c)); // true

            // kiểm tra có phải số không
            Console.WriteLine(char.IsDigit(c)); // flase

            // kiểm tra có phải khoản trắng space không
            Console.WriteLine(char.IsWhiteSpace(' ')); // true

            // Đổi sang chử hoa
            Console.WriteLine(char.ToUpper(c)); // A

            // đổi sang chữ thường
            Console.WriteLine(char.ToLower(c)); // c


            Console.ReadKey();

        }

    }
}
