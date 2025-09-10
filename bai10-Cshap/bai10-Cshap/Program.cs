/*
 
 BÀI 10 : while C# - Do while C# - while true C#
 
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
            // 1.while : kiểm tra điều kiện trước rồi mới chạy
            int x = 0;
            while (x <= 5)
            {
                Console.WriteLine("x = " + x);
                x++;
            }
            Console.WriteLine("--------------------");


            // ví dụ thực hành vòng lặp while
            /*Viết chường trình nhập vào số n từ bàn phím 
             n phải nằm trong khoản từ 1 đến 99
            Nhập sai bắt nhập lại
             */

            int n;
            Console.WriteLine("Nhập n từ 1 đến 99");
            n = int.Parse(Console.ReadLine());
            // check điều 
            while (n < 1 || n > 99) {
                Console.WriteLine("Bạn đã nhập sai , mời nhập lại ");

                n = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Bạn đã nhập n = {0}", n);
            Console.WriteLine("--------------------");

            // 2. do while   : chạy trước 1 lần rồi mới kiểm tra diều kiện
            int a = 0;
            do {
                Console.WriteLine("a = " + a);
                a++;
            }
            while (a <= 5);


            // ví dụ: tính tổng từ 1 đến 5
            int m = 1;
            int tong = 0;
            do
            {
                tong += m;
                m++;
            }
            while (m <= 5);
            Console.WriteLine("Tong = " + tong);

            // while(true)
            int p = 0;
            while (true) { p++; Console.WriteLine("p = "+p); }


            Console.ReadLine();       }
    }
}



