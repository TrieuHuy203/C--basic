/*
 
baì tập 13:
Viết c trình nhập số a từ bàn phím,
- nếu a chẳn thì tính tổng các số chẳn từ 0 đến
- nếu a lẻ thì in ra dòng chữ "Tôi không tính dòng lẻ", và thoát chương trình.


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
             int tong = 0;
            int i = 0;
            Console.WriteLine("mời  nhập a:");
            a = int.Parse(Console.ReadLine());
            if (a % 2 == 0) {

                while (i <= a)
                {
                    tong += i;
                    i += 2;
                    Console.WriteLine(" tổng của a = " +tong);
                  

                }
            }
            else
            {

                Console.WriteLine("Mình không tính số lẻ");
            }
            Console.ReadKey();

        }

    }
}



