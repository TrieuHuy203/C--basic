/*
 
 BÀI 15 PHẦN 1: STRING  & CÁC HÀM XỬ LÝ  STRING

 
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
            //1. khai báo chuỗi
            string chuoi = " một cộng một bằng hai";
            Console.WriteLine(" chuỗi vừa nhập là :"+ chuoi);


            // 2. khai báo nguyên văn : thêm dấu @
            // khai báo dữ nguyên định dạng
            string chuoi2 = @"D:\galaixapxin";
            Console.WriteLine(chuoi2);
            string chuoi3 = "có ngừoi nói :\"abc\"";
            Console.WriteLine(chuoi3);

            // 3. chuyển đổi sang chuỗi
            int i = 123;
            string chuyenDoi = i.ToString(); // cách 1
            Console.WriteLine("kiểu của i:" + chuyenDoi.GetType().ToString());


            string chuoi6 = i + "";

            Console.WriteLine("kiểu của i:" + chuoi6.GetType().ToString());

            string chuoi11 = Convert.ToString(i);
            Console.WriteLine(chuoi11.GetType().ToString());



            //4. tách chuỗi ra thành các ký tự lẻ cho vào

            string tach = "Xinchao";
            char[] lst = tach.ToCharArray();
            Console.WriteLine();
            Console.WriteLine(lst.GetType().ToString());


            //     5. lenght : trả về độ dài cùa 1 chuỗi

            string doDai = "Test haha";
            int j = doDai.Length;
            Console.WriteLine(j); // trả về 9
            Console.WriteLine(" Ký tự đầu tiên của chuỗi là: " + doDai[0]);


            // 6. ví dụ vận dụng
            /*

            Nhập vào 1 chuỗi
            1. đếm xem có bao nhiêu ký tư thường
            2. bao nhiêu in hoa
            3. bao nhiêu số
            4. bao nhiêu space

             
             */
            int demSo = 0, demThuong = 0, demInHoa = 0, DemSpage = 0;
            string text = "tôi là number zero";
            char[] list = text.ToCharArray();
            foreach (char c in text)
            {

                //  Console.WriteLine(  );
                if (char.IsDigit(c))
                {

                    demSo++;


                }
                else if (char.IsLower(c)) {

                    demThuong++;
                } else if (char.IsUpper(c)) {
                    demInHoa++;

                }
                else if(char.IsWhiteSpace(c)){ DemSpage++;  }

            }
            Console.WriteLine(" chuỗi có ký tự viết thường : "+ demThuong);
            Console.WriteLine(" chuỗi có ký tự viết in hoa :"+ demInHoa);
            Console.WriteLine(" chuỗi có ký tự số:  "+ demSo);
            Console.WriteLine(" chuỗi có ký tự spage: " + DemSpage);



            // 7. so sánh chuỗi (so sánh 2 chuỗi giống nhau thì nó trả về là 0) [so sánh text1< text2 =-1, ngược  text1 > text2 =1, giống nhau = 0]

            string text1 = " 123456a";
            string text2 = " 123456o";
            int soSanh = text1.CompareTo(text2);
            Console.WriteLine(soSanh);


            // 8. kiểm tra chuỗi con
            string cha = "abcdef";
            string con = "def";
            bool l = cha.Contains(con);
            Console.WriteLine();

            // 9. hàm copyto

            string chuoi14 = "123456";
            char[] lst2 = new char[6]; // tạo 1 mảng các ký tự có tên biến là lst2 , có độ dài  = 6

            /*
             lst2[0] 👉 truy cập phần tử ở vị trí số 0 (phần tử đầu tiên trong mảng/danh sách). Sau đó gán nó bằng ký tự 'a'.
lst2[1] 👉 truy cập phần tử ở vị trí số 1 (phần tử thứ hai). Sau đó gán nó bằng ký tự 'b'.
             */
            lst2[0] = 'a';
            lst2[1] = 'b';
            Console.WriteLine(lst2);
            chuoi14.CopyTo(1, lst2, 2, 4); // copy đọan cùa chuoi14 và0 lst2
            // vị trí = 1, ký tự  =4, vị trí đặt copy trong mảng lst2 =2
            Console.WriteLine(lst2);



            // 10. hàm EndsWith (string value)
            // kiểm tra xem chuỗi có kết thúc bằng chuỗi con hay không (sau này có thể dùng duyệt file)
            string kiemTra = " hahaha.mp3";
            bool kt = kiemTra.EndsWith(".mp3");
            Console.WriteLine(kt); // tr


            //11. gán chuỗi theo string.format
            int n = 14;
          string  dagan = string.Format("n = {0}, có năn bậc 2 là {1}", n, Math.Sqrt(n));
            Console.WriteLine();



            // 12. hàm equa
            // kiểm tra xem 2 chuỗi có giống nhau hay không
            string one = "haha";
            string tow = "haha";
            bool kt2 = one.Equals(tow);
            Console.WriteLine(kt2); // true

            //13.  chèn thêm vào chuỗi
            string three = " 123";
            string chuoi19 = " onana";
            three = three.Insert(3,chuoi19); // 3= thứ tự vị trí thứ  3 tính từ 0

            Console.WriteLine();



            Console.ReadKey();



        }

    }
}
