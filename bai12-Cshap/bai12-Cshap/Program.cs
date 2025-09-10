
/*
 
 BÀI 12: MỘT SỐ THƯ VIỆN TRONG C#

 math.pi
math.sqrt() : căn bật 2
math.pow()  : mũ/luỹ thừa
math.max()  : tìm giá tri lớn nhất
math.min()  : tìm giá trị nhỏ nhất
math.round(1.2334445,2) : làm tròn
math.sin() : tính sin
math.cos() : tính c
......
 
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
            Console.WriteLine("PI = "+ Math.PI); // ví dụ tính chu vi hình tròn thì lấy math.pi*r^2 là đdược
            Console.WriteLine("kiểu dữ liêu của amth.pi = "+Math.PI.GetType().ToString());


            // căn bậc 2

            int a = 4;
            Console.WriteLine("Căn bật h của {0} = {1} : ",a,Math.Sqrt(a));

            Console.WriteLine("Kiểu loại của math.sqrt() là : " + Math.Sqrt(a).GetType().ToString());


            // luỹ thừa
            Console.WriteLine(" 2 mũ 3 = "+Math.Pow(2,3));


            // tìm max
            Console.WriteLine(" tìm  2 với 3 số nào lớn nhất : max = "+Math.Max(2,3));
            // tìm min

            Console.WriteLine(" tìm  2 với 3 số nào  nhất : min = " + Math.Min(2, 3));


            // làm tròn
            float c = 1.233455f;
            Console.WriteLine(" Số c sau khi làm tròn 2 chữ số là : "+ Math.Round(c,2));

            Console.ReadKey();
        }

    }
}
