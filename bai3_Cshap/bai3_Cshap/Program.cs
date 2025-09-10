

// BÀI 3 : HẰNG SỐ VÀ CÁC PHÉ TOÁN CƠ BẢN TRONG C#P

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai3_Cshap
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1 : Hằng só
            // là hằng số bắt buộc phải gán gía trị cho nó , hằng số là giá trị của nó không đổi
            // ví dụ:
            const int nhietDoSoi = 100;
            const int nhietDoDong = 0;
            const  double Pi = 3.14;
            Console.WriteLine("Nhiệt độ sôi của nước là "+ nhietDoSoi);
            Console.WriteLine("Nhiệt độ đông của nước là "+nhietDoDong);
            Console.WriteLine("PI có giá trị là "  + Pi);

            // 2. Các phép toán cơ
            // Vi dụ:
            /*
           1.  bài toán : cho ngừoi dùng nhập vào 2 số
            và thực hiện các phép toán cho nó
            2. cho ngừoi dùng nhập vào 1 con số nguyên bất kì và kiểm tra xem nó
            là số chẳn hay số lẻ.

             
             */
            // bài 1
            int a, b;

            Console.WriteLine("Mời nhập vào 2 số bất kỳ");
            Console.WriteLine("Mời nhập vào số thứ nhất: ");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("Mời nhập vào số thứ 2");
            b = int.Parse(Console.ReadLine());

            int z1 = a + b;
            int z2 = a - b;
            int z3 = a * b;
            int z4 = a / b;
            Console.WriteLine("Kết quả của z1 = "+z1);
            Console.WriteLine("Kết quả của z2 = " + z2);
            Console.WriteLine("Kết quả của z3 = " + z3);
            Console.WriteLine("Kết quả của z4 = " + z4);


            // bài 2
            Console.WriteLine("Mời bạn nhập vào 1 số để kiểm tra là số chẳn hay lẻ (Nhập vào số nguyên)");
            int soNguyen;
            soNguyen = int.Parse(Console.ReadLine());
            if (soNguyen % 2 == 0)
            {
                Console.WriteLine("Số " + soNguyen + " mà bạn vừa nhập là số chằn ");
            }
            else {
                Console.WriteLine("Số "+  soNguyen + "mà bạn vừa nhập là số   ");
            }
            Console.ReadKey();
        }
    }
}

