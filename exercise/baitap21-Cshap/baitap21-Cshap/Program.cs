/*
 
 Csharp 21 :
Viết chương trình chuyển tin nhắn sang mật mã theo bảng :
	#a="abcdefghijklmnopqrstuvwxyz"   
	#b="zxcvbnmasdfghjklqwertyuiop“  
 
 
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
            string a = "abcdefghijklmnopqrstuvwxyz";
            string b = "zxcvbnmasdfghjklqwertyuiop";
            //Console.WriteLine(a[2]);

            //int indexKytu = a.IndexOf("a");
            //Console.WriteLine(indexKytu);
            //Console.WriteLine(b[indexKytu]);

            Console.WriteLine(" Mời nhập vào chuỗi cần mã hoá: ");
            string chuoiInput = Console.ReadLine();// abc
            string chuoiOutput = "";


            // duyệt qua từng ký tự 1 và tách chúng ra  để kiểm tra xem nó nằm ở vị trí index nào trong thằng a
            foreach (char c in chuoiInput)
            {

                Console.WriteLine(c);

                // kiểm tra vị trí index của nó
               int   indexKytu = a.IndexOf(c); // từng ký tự c đó nằm vi trí thứ bao nhiêu trong chuỗi a và trả về trong indexKytu
                Console.WriteLine(indexKytu);
                Console.WriteLine(b[indexKytu]);
                chuoiOutput += b[indexKytu];
            }
            Console.WriteLine(chuoiOutput);


            Console.ReadKey();

        }

    }
}
