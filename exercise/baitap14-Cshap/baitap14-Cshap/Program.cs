/*
 
baì tập 14:
Viết chương trình tính tổng các số lẻ từ 1 đến n, n nhập từ bàn
- Nhập n  = 7 bỏ qua kkông  tổng với số 3 => in ra kết quả
- thửa break khi n chạy đến giá trị  n= 3.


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

            int n;
            int tong = 0;
            Console.WriteLine("Mời nhập vào số ");
            n = int.Parse(Console.ReadLine());
            if (n % 2 != 0) {
                for (int i = 1; i <= n; i++) {

                    if ( i== 3)
                    {
                        continue;
                    }
                    tong += i;
                }
             Console.WriteLine(  " tổng của số {0} = {1}", n,tong);
            }
            Console.ReadLine();
        }

    }
}



