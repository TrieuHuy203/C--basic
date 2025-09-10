/*
 
 bài tập 28:
Viết chương trình in ra số lớn thứ 2 và số nhỏ thứ 2 trong list
 2. in ra vị trí index số đó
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

            List<int> ds = new List<int>() { 1,2,3,4,5,6};
            Console.WriteLine(" Giá trị max của list là :"+ ds.Max());
            Console.WriteLine(" Giá trị min của list là :" + ds.Min());

            // hướng dẫn cách giải (mẹo)
            /*
             tạo ra 1 list mới giống như list cũ và xoá 2 thằng min và max của list mới đi
            sau đố tìm min max của list mới thì sẽ ra đưuocj số lớn thứ 2 và số nhỏ thứ 2.
             
             */
            List<int> ds2 = new List<int>();
            ds2.AddRange(ds);
            Console.WriteLine("Ds2 sau khi copy là:");

            // xoá giá trị lớn nhất và nhỏ nhất
            ds2.Remove(ds2.Min());
            ds2.Remove(ds2.Max());
            for (int i = 0; i < ds2.Count; i++)
            {

                Console.Write(ds2[i] + " ");

            }
            Console.WriteLine();

            Console.WriteLine("Phần tử lớn thứ 2 trong ds là:"+ds2.Max());
            Console.WriteLine("Phần tử  thứ 2 trong ds là:" + ds2.Min());

            // 2. kiểm tra vị trí index của số lớn thứ 2 và số nhỏ thứ 2
            for (int i = 0; i < ds.Count; i++)
            {

                if (ds[i] == ds2.Min())
                {
                    Console.WriteLine("Vị trí của số nhỏ thứ 2 trong ds là:" + i);

                }
                else if (ds[i] == ds2.Max()) {

                    Console.WriteLine("Vị trí của số lớn thứ 2 trong ds là:" + i);

                }

            }
            Console.ReadKey();


        }

    }
}
