/*
 bài tập 1:
1. Viết chương trình cho người dùng nhập vào số nguyên a
2. Nhập a = 5.
thực hiện các phép tính sau và in ra kết
A) a+=3 ?
B) a-=5 ?
C) a*=2 ?
D) a/=9 ?
E) a%=5 ?
F) cho b=2 , rút gọn biểu th a=a-(b+7)

 
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bait1_Cshap
{
    internal class Program444
    {
        static void Main(string[] args)
        {
            int a;
            Console.WriteLine("Mời nhập vào 1 số nguyên a: ");
            a = int.Parse(Console.ReadLine());
            //a += 3; // a= a+3
            //Console.WriteLine("a = " +a);

            //a -= 5; 
            //Console.WriteLine("a = " + a);
            //a *= 2; 
            //Console.WriteLine("a = " + a);
            //a /= 9; // kết quả bị sai vì chia ra thập phân nó sẽ ra 0, do là để giá tị nhập  vào của a là int
            //Console.WriteLine("a = " + a);
            int b = 2;
            a -= b+7;
            Console.WriteLine("a = " + a);
            Console.ReadKey();

        }
    }
}

