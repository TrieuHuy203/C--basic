/*

BÀI 16: MẢNG 1 CHIỀU

 */

// mảng là tập hợp các đối tượng có cùng kiểu dữ liệu _ chúng có kích thước cố định không  đổi

/*
  tại sao phải dùng mảng
- chúng ta có khoản 50 điểm của học sinh cần lưu , nếu không dùng mảng thì chúng ta phải khai báo 50 biến Float
=> gom nhóm các đối tượng có chung tính chất lại với nhau giúp code gọn gàng 
 
 */

/*
 
 1. cú pháp khai báo mảng:
kiểu_dữ_liệu[] <tên mảng>
2. cú pháp khởi tạo mảng:
 <tên mảng> = new kieudulieu[ số phần ]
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



            //chat gpt

            // 1.1  khai báo mảng

            // khai báo mảng 5 phần tử kiểu int
            int[] arr = new int[5];

            // khởi tạo giá trị sẳn
            int[] arr2 = { 1, 2, 3, 4, 5 };

            // 1.2 truy cập phần tử
            Console.WriteLine(arr2[0]);  // in ra 1
            Console.WriteLine(arr2[4]); // in ra 5


            // 1.3 duyệt mảng

            // 1.3.1 duyệt bằng for
            for (int i = 0; i < arr2.Length; i++)
            {

                Console.WriteLine("Phàn tử "+ i + " = " + arr2[i]);

            }

            //1.3.2 duyệt bằng foreach

            foreach (int x in arr2)
            {
                Console.WriteLine();

            }

            /*
             
             👉 Bài tập nhỏ 1:
Viết chương trình nhập 5 số từ bàn phím, lưu vào mảng, sau đó in ra các số đó.
             
             */

            int[] arr3 = new int[5];

            for (int i = 0; i < arr3.Length; i++)
            {

                Console.WriteLine("Mời nhập vào số để lưu");

                arr3[i] = int.Parse(Console.ReadLine());


            }

            // xuất
            Console.WriteLine(" Các số bạn  đã nhâp là:");
            foreach (int x in arr3)
            {
                Console.Write(x + " ");

            }




            /*================================================================================================================*/
           
            Console.ReadKey();


        }

    }
}
