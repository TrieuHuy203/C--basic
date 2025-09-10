/*
 
 bài tập 27 :
Viết chương trình nhập vào 1 list
1. in ra có bao nhiêu sô nhỏ hơn 5
2. và in ra vị trí index của các số đó
 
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


            Console.WriteLine(" Mời nhập vào số phần tử n:");
            int n = int.Parse(Console.ReadLine());
            List<int> ds = new List<int>();
            for (int i = 0; i < n; i++)
            {

                Console.WriteLine("Nhập vào phần tử thứ {0} của dãy",i+1);
                ds.Add(int.Parse(Console.ReadLine()));

            }
            // xuất ds
            Console.WriteLine("Ds mà bạn vừa nhập là:");
            foreach (int i in ds)
            {
                Console.Write(i + " ");

            }
            Console.WriteLine();

            // 1. in ra có bao nhiêu số nhỏ hơn 5
            int dem = 0;
            foreach(int j in ds)
            {

                if (j < 5)
                {

                    dem++;
                }
            }
            Console.WriteLine("Có {0} phần tử nhỏ hơn 5", dem);

            //2 in ra vị trí index của các số nhỏ hơn 5
            Console.WriteLine(" vị trí index các số nhỏ hơn 5");
            for ( int  i = 0; i<ds.Count;i++) {

                //   Console.WriteLine(i);
                if (ds[i] < 5)
                {  // ds[i] là phần tửor chỉ đối với vòng lặp for

                    Console.Write(i + " "); // i là vị trí index chỉ đối với vòng lặp f
                }

            }
            Console.ReadKey();


        }

    }
}
