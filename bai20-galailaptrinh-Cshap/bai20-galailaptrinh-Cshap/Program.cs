/*
 
BÀI 20 : 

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
        // 1. tính tổng
        static int Tong(int x, int y, int z)
        {

            return x + y + z;

        }

        // 2. tính gia thừa
        static int giaiThua(int n) {

            int gt = 1;
            for (int i = 1; i <= n; i++)
            {

                gt *= i;
               

            }
            return gt;


        }


        // 3. dùng void
        static void xinChao(string m)
        {

            if (m == "nam") {

                Console.WriteLine(" xin chào mình là nam");


            }else if (m == "nu") {

                Console.WriteLine(" xin chào mình là ");

            }
        }


        // 7. chuyền tham trị
        // chuyền tham trị không thay đổi giá trị biến sau khi gọi hàm
        static void thamTri(int a)
        {

            a = a + 1;
            Console.WriteLine("Giá trị a trong hàm là: "+a);

        }


        // 8. chuyền tham  : Có thay giá trị của biến sau khi gọi hàm
        // c1: chuyền tham chiếu (chuyền tham biến) -
        // ref - khởi tạo giá trị cho biến trước khi gọi hàm

        static void thamchieuRef(ref int c)
        {

            c++;
            Console.WriteLine("c trong hàm tham chiếu ref là: "+c);

        }



        // out: Phải gán gía trị cho biến trước khi rời khỏi


        static void thamchieuOut(out int h)
        {
             h = 5; // gán giá trị cho biến trước khi thoát khỏi hàm (bắt buộc khi dùng out)
            Console.WriteLine("e trong hàm tham chiếu out là: "+h );

        }

        static void Main(string[] args)
        {

            // 1. gọi hàm tính tổng
            // khởi tạo biến để nhận giá trị của rreturn
            int kq = Tong(2, 3, 4); 
            Console.WriteLine(kq);

            // 2. gọi hàm giai thừa
            Console.WriteLine("Mời nhập vào số cần tính giai thừa cần tính : ");
                int n = int.Parse(Console.ReadLine());
            // gọi hàm
            int kq2 = giaiThua(n);
            Console.WriteLine("kết quả tính gia thừa là: " + kq2);

            // 3. gọi hàm xin chào
            xinChao("nam");


            // 7. test truyền tham trị
           int b = 1;
            Console.WriteLine(" gía trị a trước khi gọi hàm : "+b);
            // gọi hàm
            thamTri(b); // khi viết như này giá trị a ở hàm chính được gán vào a ở hàm thamtri // out bằng 2
            Console.WriteLine(" giá trị a sau khi gọi hàm: "+ b);

            // 8. gọi hàm tham chiếu ref
            int d = 2; // khởi tạo giá trị trước khi gọi hàm (bắt buộc khi dùng ref)
            Console.WriteLine(" d trước khi gọi hàm truyền tham chiếu ref: "+d);
            thamchieuRef(ref d);
            Console.WriteLine(" d sau khi gọi hàm tham chiếu ref: "+ d);

            // gọi hàm tham chiếu out
            int g;
            thamchieuOut(out g);
            Console.WriteLine("g sau khi gọi hàm truyền tham chiéu out: "+);


            Console.ReadKey();
        }

    }
}
