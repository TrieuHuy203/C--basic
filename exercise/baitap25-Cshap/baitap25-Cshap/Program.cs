/*
 bài tập 25 : Viết chương trình nhập vào 1 ds list sau đó
1. tạo ra 1 líst với bình phưuong các phần tử
2. xác định bao nhiêu phần tử lớn hơn 50
 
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

            Console.WriteLine("Mời nhập vào số phần tử của ds");
            int n = int.Parse(Console.ReadLine());
            List<int> ds = new List<int>();
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Mời nhập vào phần tử thứ {0} của ds:", i+1);
                ds.Add(int.Parse(Console.ReadLine()));

            }

            // 0, xuất cái list sau khi người dùng nhập
            Console.Write("List bạn vừa nhập là:");
            foreach (int i in ds)
            {

                Console.Write(i + " ");
            }
            Console.WriteLine();



            // 1. tạo ra 1 list mới = bình phương các phần tử

            List<double> ds2 = new List<double>();


            foreach (int i in ds)
            {
                // duyệt phần tử i trong ds cũ , rồi bình phương sau đó add nó vào ds mới
                ds2.Add(Math.Pow(i, 2)); 

            }
            Console.WriteLine("List bình phương là ");
            foreach (int i in ds2)
            {

                Console.Write(i+" ");

            }

            //2. xác định bao nhiêu phần tử lớn hơn 50
            Console.WriteLine();

            int dem = 0;
            foreach (int i in ds2)
            {
                if (i > 50) {

                    dem++;

                }


            }
            Console.WriteLine(" Có {0} phần tử lớn hơn 50", dem);

            Console.ReadKey();


        }

    }
}
