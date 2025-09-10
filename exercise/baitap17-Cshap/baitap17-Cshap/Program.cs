

/*
 bài tập 17: Số hoàn thiện (hay còn gọi là số hoàn , số hoàn hảo , số hoàn thành)
là một số nguyên dương  mà tổng các ướt nguyên  chính thức của nó (số nguyên  bị nó chia hết ngoại trừ nó) bằng chính nó
tìm tất cả số hoàn thiện trong phạm vi từ 1-1000
 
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
            /*
             Bước 1: Ý tưởng
Nhập vào một số nguyên n.
Duyệt từ 1 đến n.
Nếu n % i == 0 → thì i là ước số của n.
In ra tất cả các ước đó.
             
             */

            int n = int.Parse(Console.ReadLine());
            for (int i = 1; i<=n;i++) {

                if (n%i==0) {
                    Console.WriteLine("i = " + i);
                }


            }
            Console.ReadLine();
        }

    }
}

