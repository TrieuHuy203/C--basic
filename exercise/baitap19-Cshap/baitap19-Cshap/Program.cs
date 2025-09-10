/*
 
 bài tập 19:
string str1 = "English = 78 Science = 83 Math = 68 History = 65";

- Tính tổng các số trong chuỗi trên.
- Tính trung bình cộng của các số đó.
 
 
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


            string str1 = "English = 78 Science = 83 Math = 68 History = 65";
            // tách chuỗi , theo dấu cách

            string[] lst = str1.Split(' '); // tách theo khoản trắng
            string strso = "";


            // sử dụng foreach để lặp in ra từng phần tử khôi phải viết dài dòng như này:
            //Console.WriteLine(lst[0]);
            //Console.WriteLine(lst[1]);
            //Console.WriteLine(lst[2]);
            //Console.WriteLine(lst[3]);
            //.....

            foreach (string x in lst) {
                // in phần tử sau khi tách

                Console.WriteLine(x);
                //Console.WriteLine(x.GetType().ToString());


                // duyệt từng ký tự 1 (char) coi nào là số
                foreach (char c in x) {

                    Console.WriteLine(  c); // show từng ký tự


                    // kiểm tra xem từng ký tự đó nào là số
                    if (char.IsDigit(c)) {

                        strso += x + " ";
                        break;

                    }

                }


            }
            Console.WriteLine(strso);
            strso = strso.Trim();

            //tách thành công rồi
            // bây giờ muốn tính tổng thì phải tách ra lần nữa để ép kiểu vì ban đầu nó là kiểu string
            // nên h phải ép kiểu nguyên
            string[] lst2 = strso.Split(' ');
            int tong = 0;

            foreach (string y in lst2) {

                Console.WriteLine(y);
                Console.WriteLine(y.GetType().ToString());
                tong += int.Parse(y);
            }

            Console.WriteLine(tong);


            float tbc = tong / (lst2.Length);
            Console.WriteLine(" tính trung bình cộng :"+tbc);
            
            Console.ReadKey();


        }

    }
}
