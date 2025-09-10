/*
 
 BÀI 17: MẢNG 2 CHIỀU

  là tập hợp của mảng 1 chiều

khởi tạo mang3 2 chiều
kieudulieu [,] arr = new kieudulieu [so_hang, so_c]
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

            // 1. mảng 2 chiều

            int[,] arr = new int[3, 5]; // 3 hàng 5 cột

            // 3. khởi tạo và gán gía trị cho mảng:
            int[,] arr2 = new int[2, 3] { { 1, 2, 3 }, { 4, 5, 6 } };
            // rút ngắn
            int[,] arr3 = { { 1, 2, 3 }, { 4, 5, 6 } };


            // 4. khởi tạo mảnh ngẫu nhiên
            Random r = new Random();
            int dong = 3;
                int cot = 4;
            int[,] arr4 = new int[dong,cot];

            for (int i  = 0; i< dong; i++) {
                for (int j = 0; j < cot; j++) {

                    arr4[i, j] = r.Next(51);

                }

                Console.WriteLine();

            }
            Console.WriteLine(arr4[0,0]);
            Console.WriteLine(arr4[0,1]);


            // 4. xuất cả mảng đó ra luôn
            // GetLenght (0) getdong của mảng
            // GetLenght (1) get số cột

            for (int i = 0; i < arr4.GetLength(0); i++)
            {
                for (int j = 0; j < arr4.GetLength(1); j++)
                {

                    Console.Write(arr4[i, j] + "\t");

                }
                Console.WriteLine();
            }

            Console.ReadKey();
        }

    }
}



