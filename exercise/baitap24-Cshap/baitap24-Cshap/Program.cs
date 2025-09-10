

/*
 
 bài tập 24: Viết chương trình tạo ra 1 list có n phần tử, n nhập từ bàn phím
các phần tử là số ngẫu nhiên (1,100)
 
 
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

            Console.WriteLine("Mơì nhập vào số phần tử  n : ");
            int n = int.Parse(Console.ReadLine());
            Random r = new Random();
            List<int> ds = new List<int>();

            for (int i = 0; i < n; i++)
            {

             
                ds.Add(r.Next(1,101));

            }

            Console.WriteLine(" Danh sách ngẫu nhiên vừa tạo ra là:");
            foreach (int i in ds)
            {
                Console.Write(i + " ")
;
            }
           
            Console.ReadKey();


        }

    }
}
