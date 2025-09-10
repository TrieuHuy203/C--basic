
// BÌA 6: TOÁN TỬ LOGIC ,  prefix postfix in c#

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai6_Cshap
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Toán tử logic
            // bool là kiểu chỉ trả về true hoặc false
            bool kq1,kq2,kq3;
            int a = 6, b = 10;
            kq1 = (a != b) || (a < 3); // out  -> true 
            Console.WriteLine("Giá trị của kết qủa là : "+kq1);
            kq2 = (a != b) && (a < 3); // out -> fa
            Console.WriteLine("Giá trị của kết qủa là : " + kq2);


            //2. Toán tử tiền tố hậu tố
            int x = 1, y = 2;
            int z = x++ - ++y +1;
            Console.WriteLine("x = "+ x);
            Console.WriteLine("y = " + y);

            Console.WriteLine("z = " + z);
            Console.ReadKey();


            Console.ReadKey();
        }
    }
}
