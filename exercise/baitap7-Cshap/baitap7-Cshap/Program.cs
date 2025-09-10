/*

bài tập 7:
Viết chương trình cho ngừoi dùng nhập vào 1 tháng bất kỳ
từ 1- 12
=> cho biét tháng đó có bao nhiêu ngày
- nếu tháng 2 thì yêu cầu nhập thêm năm
+ nếu năm nhuận thì tháng đó có 29 ngày
+_ nếu không phải là năm nhuận thì tháng đó có 28 
 
 */


    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace baitap7_Cshap
    {
        internal class Program
        {
            static void Main(string[] args)
            {

                int thang;
                Console.WriteLine("Mời nhập vào 1 tháng (1->12)");
                thang = int.Parse(Console.ReadLine());


                if (thang <1 || thang>12) {
                    Console.WriteLine("Tháng không hợp lệ . mới nhập lại");
                do
                {
                    Console.Write("Mời nhập vào 1 tháng (1->12): ");
                    thang = int.Parse(Console.ReadLine());

                    if (thang < 1 || thang > 12)
                    {
                        Console.WriteLine("Tháng không hợp lệ. Mời nhập lại!");
                    }

                } while (thang < 1 || thang > 12);


            }
            if (thang == 2)
            {
                Console.WriteLine("Bạn đã nhập tháng : {0}", thang);
                Console.WriteLine("Mời bạn nhập năm để kiểm tra năm nhuận:");
                int nam;
                nam = int.Parse(Console.ReadLine());
                if ((nam % 4 == 0) && (nam % 100 != 0) || (nam % 400 == 0))
                {

                    Console.WriteLine("Là năm nhuận , vậy tháng 2 có 29 ngày ");
                }
                else
                {
                    Console.WriteLine("Không phải là năm nhuận, vậy tháng 2 có 28 ");

                }

            }
            else if (thang == 4 || thang == 6 || thang == 9 || thang == 11)
            {
                Console.WriteLine("Có 30 ngày");
            }
            else {
                Console.WriteLine("Có 31  ");
            }
            

                Console.ReadKey();
            }
        }
    }




