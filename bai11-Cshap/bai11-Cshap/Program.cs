/*
 

BÀI 11: : for C# - foreach C# - continue C# - break C#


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
            // 1. for  :  dùng khi biết trước số lần
            for (int i=0; i <= 5; i++) {
                Console.WriteLine(" i = " + i);
            }

            // ví dụ: in ra màn hình các số chẳn
            for (int  m =0;m<=10; m+=2) {
                Console.WriteLine("m ="+m);

            }

            // tính tổng các số chẳn từ 0-10
            int tong = 0;
            for (int k = 0; k <= 10; k += 2) {


                tong += k;
                Console.WriteLine("tong = "+tong);

            }
            Console.WriteLine("-------------------=");
            //2. foreach : Dùng để duyệt qua từng phần tử trong mảng, list, collection…,Không cần chỉ số, tự lặp hết các phần tử

            string[] fruits = { "Táo", "Cam", "Chuối" };
            foreach (string fruit in fruits) {
                Console.WriteLine(fruit);
            }

            // ví dụ : Nhập vào số tháng và in ra số ngày trong tháng
            Console.WriteLine("Nhập vào số tháng");
            int thang;
            thang = int.Parse(Console.ReadLine());
            int[] list = { 1, 3, 5, 7, 8, 10, 12 };
            foreach (int i in list) {

                if (thang == i)
                {
                    Console.WriteLine(" tháng {0} có 31 ngày", thang);
                    break;
                }
               
            }



            // 3. continue,break :
            /*
             
             1. break : thường đùng để thoát khỏi 1 dòng
            2. continue: dùng để bỏ qua 1 giá trị trong vòng lặp
             
             
             */
            // ví dụ : tính tổng từ 1 đến 5 trừ số 3
                int sum = 0;
                for (int w=1; w <= 5; w++)
                {
                    if (w == 3)
                    {
                        continue;

                    }
                    else {

                        sum += w;
                        Console.WriteLine("sum  = "+sum);
                    }

                }

                Console.ReadKey();
            }
        }
    }



