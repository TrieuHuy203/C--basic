/*
 BÀI 15.2 : CÁC HÀM XỬ LÝ STRING PART2 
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
            // 14. indexOf
            // kiểm tra vị trí xuất hiện đầu tiên của các ký tự hoặc , trả về -1 nếu không tìm thấy
            string chuoi = "1abcda";
            int kiemTra = chuoi.IndexOf("a");

            Console.WriteLine(chuoi.Length);
            Console.WriteLine(  " kết quả của từ a xuát hiện là : "+kiemTra); // trả về 1 vì từ a xuất hiện đầu tiên ở vị trí số 1

            // 15. LastIndexOf
            // giống như indexOF   nhưng trả về vị trí index xuất hiện cuối cùng
            string chuoi1 = "1abcda";
            int ktlast = chuoi1.LastIndexOf("a");
            Console.WriteLine(ktlast);



            // 16 . remove (index,count)
            // xoá đi count phần tử , từ vị trí start

            string chuoi2 = "123456789";
            chuoi2 = chuoi2.Remove(1, 2);  
            Console.WriteLine("chuỗi sau khi được xoá là:" + chuoi2);


            // 17. replace ("str old","str new")
            string chuoi3 = "123456789";
            chuoi3 = chuoi3.Replace("89", "AA");
            Console.WriteLine("chuỗi sau khi được thay thế :"+chuoi3);


            // 18. bool startswith
            // kiểm tra xem chuỗi có bắt đầu bằng chuỗi con hay không
            string chuoi4 = "ditimtinnhyeu.mp3";
            bool kt;
            kt = chuoi4.StartsWith("ditim");
            Console.WriteLine(kt); // trả về true vì xhuoi4 có bắt đầu bằng "d"itim


            // 19. subString
            // trích lọc chuỗi con từ chuỗi ban đầu
            string chuoi5 = "123456";
            string lay = chuoi5.Substring(1, 2);
            // lấy từ vị trí index 1, và lấy 2 ký tự
            Console.WriteLine("sau khi đã lấy:"+lay);



            // 20. ToLower: trả về chữ thường , ToUpper : trả về chữ hoa
            // trả về chữ thường , chữ hoa
            string chuoi6 = "AAAA";
        string    chuoi7 = chuoi6.ToLower();
            Console.WriteLine(chuoi7);



            string chuoi8 = "aaaaa";
            string chuoi9 = chuoi8.ToUpper();
            Console.WriteLine(chuoi9);




            // 21. trim()
            // xoá toàn bộ khoản trắng ở đầu và

            string chuoi10 = "    abc     ";
            Console.WriteLine(chuoi10);
            Console.WriteLine(" độ dài của chuỗi : "+chuoi10.Length);
            string chuoi11 = chuoi10.Trim();
            Console.WriteLine(chuoi11);
            Console.WriteLine(" độ dài cùa chuỗi :"+chuoi11.Length);


            // 22. trimend ()
            // xoá toàn bộ khoản trắng ở cuối chuỗi
            string chuoi12 = "     bac    ";
            chuoi12 = chuoi12.TrimEnd();
            Console.WriteLine(chuoi12);

            // 23. trimstart()
            string chuoi13 = "     bac   ";
            chuoi13 = chuoi13.TrimStart();
            Console.WriteLine(chuoi13);
            // xoá toàn bộ khảon trắng ở đầu chuỗi




            // 24.  split
            // tách chuỗi về mảng
            string chuoi14 = "mot,hai,ba,bon";
            string[] lst = chuoi14.Split(',');
            // tách chuỗi ban đầu theo dấu ','
            Console.WriteLine(lst[0]);
            Console.WriteLine(lst[1]);
            Console.WriteLine(lst[2]);
            Console.WriteLine(lst[3]);


            // 25. joinString
            // nối c phần tử cảu mảng thành chuỗi
            string[] lst1 = new string[3]; // tối đa 3 phàn 

            lst1[0] = "2";
             lst1[1] = "3";
            lst1[2] = "4";
            // gán thành 1 chuỗi
            string chuoi15 = string.Join(",", lst1);
            Console.WriteLine(chuoi15);




            Console.ReadKey();


        }

    }
}
