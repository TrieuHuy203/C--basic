
/*

bài tập 5:
Viết chương trình nhập vào chiều cao,
cân nặng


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
     

            Console.OutputEncoding = Encoding.UTF8;
            float chieuCao,canNang;

            Console.WriteLine("Nhập vào chiều cao: ");
            chieuCao = float.Parse(Console.ReadLine());
            Console.WriteLine("Nhập vào cân nặng: ");
            canNang = float.Parse(Console.ReadLine());

            float bmi= (float) (canNang / Math.Pow(chieuCao,2));   // Math.Pow(chieuCao,2) hàm mũ 2, và phải ép kiêu float  hàm Math.Pow() nó trả về giá trị là 

            Console.WriteLine("bmi = "+bmi);
            if (bmi < 15) {
                Console.WriteLine("Thân hình qúa gầy");

            } else if (bmi >= 15 && bmi < 16) {
                Console.WriteLine("Thân hình gầy");
            } else if (bmi >= 16 && bmi < 18.5) {
                Console.WriteLine("Thân hình hơi gầy");

            } else if (bmi >= 18.5 && bmi < 25) {
                Console.WriteLine("Thân hình bình thường");
            }
            else if (bmi>=25 && bmi<30) {
                Console.WriteLine("Thân hình hơi béo");
            }
            else if (bmi>=30 && bmi<35) { Console.WriteLine("Thân hình b "); } else { Console.WriteLine("Thân hình quá béo"); }


            Console.ReadKey();

        }
    }
}



