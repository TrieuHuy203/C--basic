/*
 
 BÀI 21: xử lý ngoại lệ
  xử lý ngoại lệ : là xử lý thông báo l
 
 */


/*
 
 1. khái quát:
khi  chạy chương trình ta có thể gặp thông báo lỗi , sử lý ngoại lệ giúp:
1. xuất thông báo lỗi
2. tiếp tục chạy chương trình và không làm gián đoạn , treo phần mềm
    
 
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
        // 1. sử  dụng try-catch-finally
        static void ngoaiLe()
        {

            try // bỏ code có khả năng ngừoi dùng nhập sai thông tin
            {

                Console.WriteLine("Mời nhập vào ngày tháng năm sinh: ");
                string s = Console.ReadLine();

                DateTime bitthday = DateTime.Parse(s);
                Console.WriteLine("Ngày sinh của bạn là : " + bitthday.ToString("dd/MM/"));

            }
            catch (Exception ex) // đoạn code xuất thôg bao lỗi nếu ngừoi dùng nhập sai thông tin
            {

                Console.WriteLine(ex.Message);

            }
            finally { // khối luôn được thực thi , dù ngừoi dùng có nhập đúng hay sai di 

                Console.WriteLine(" cảm ơn bạn đã sử dụng chương trình này!!");


            }

        }


        //2. sử dụng throw statement
        /*
         
         cho ngừoi dùng nhập vào mẫu số và tử số ,
        thông báo lỗi khi ngừoi dùng nhập vào mẫu số bằng 0
         
         */

        static void ngoaiLe2()
        {
            Console.WriteLine("Mời nhập vào tử số: ");
            int tu = int.Parse(Console.ReadLine());
            Console.WriteLine("Mời nhập vào mẫu số");
            int mau = int.Parse(Console.ReadLine());
            if (mau == 0 ) {
                throw new ArithmeticException("Lỗi mẫu bằng 0 rồi!!!!");


            }



        }

        static void Main(string[] args)
        {



            // 1. gọi hàm xử lý ngoại lệ try-catch-finally
            ngoaiLe();

            // 2 . gọi hàm xử lý ngoại lệ throw statement
            try {

                ngoaiLe2();
            }
            catch (ArithmeticException ex) {

                Console.WriteLine(ex.Message);

            }


            Console.ReadKey();


        }

    }
}
