
/*
 
BÀI 16 : MẢNG 1 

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
            // 1. khai báo mảng
            int[] stt;
            char[] ch;
            string[] ten;


            // 2. khởi tạo mảng
            stt = new int[5];
            // duyệt coi nó ra gì
            foreach (int x in stt)
            {

                Console.WriteLine(x);

            }

            // cách 2 vừa khai báo vừa khởi tạo luôn
            int[] stt2 = new int[7];
            foreach (int s in stt2)
            {

                Console.Write(s + " ");
            }

            // 5. khởi tạo và gán luôn giá trị cho mảng
            int[] mang = new int[2] { 1, 2 };
            // rút ngắn
            int[] mangrutgan = { 1, 23, 4, 5, 6 };


            foreach (int n in mangrutgan)
            {
                Console.WriteLine(n + " ");

            }

            // 6. Khởi tạo mảng ngẫu nhiên
            Random r = new Random();
            int[] mang3 = new int[2] { r.Next(51), r.Next(61) }; /*
                                                                 
                                                                 Phần tử thứ nhất r.next(51) : chạy từ 0 đến 50
                                                                 phần tử thứ 2 r.next(61) : chạy từ 0 đến 60
                                                                 
                                                                 */
            Console.WriteLine("Mảng 3 là : ");
            foreach (int i in mang3)
            {

                Console.Write(i + " ");

            }

            Console.WriteLine(); // xuống dòng
            //7. Lenght : trả về số phần tử cuả mảng.
            int doDai = mang3.Length;
            Console.WriteLine("Chiều dài mang3 là: ", +doDai); // out 2 và mảng 3 có 2 phầ tử


            // 8. truy xuất phần tử qua index:

            int[] mang4 = new int[5] { 1, 2, 3, 4, 5 };

            Console.WriteLine(mang4[0]);
            Console.WriteLine(mang4[1]);
            Console.WriteLine(mang4[2]);
            Console.WriteLine(mang4[3]);
            Console.WriteLine(mang4[4]); // out là 5
            Console.WriteLine(mang4[mang4.Length - 1]); // cách khác để xuất phần tử cuối cùng : out là : 5


            // 9. thay đổi giá trị phần tử của mảng bằng cách gọi index

            int[] mang5 = new int[] { 1, 3, 5 };
            Console.WriteLine("Giá trị trước khi đổi = " + mang5[1]);
            mang5[1] = 9;
            Console.WriteLine("Giá trị sau khi đổi = " + mang5[1]);




            // 10 . duyệt mảng for (duyệt theo i)ndex

            int[] mang6 = new int[3] { 1, 2, 3 };
            for (int i = 0; i < mang6.Length; i++) {
                // Console.WriteLine(i); // out là 0 1  2
                Console.WriteLine(mang6[i]); // chú ý viết vậy mới xuất ra đúng gía trị của mảng được
            }

            Console.WriteLine();


            // 11 . Duyệt mảng dùng foreach (duyệt theo phần tử)
            int[] mang7 = { 1, 2, 3, 4, 5, 8 };
            foreach (int h in mang7)
            {
                Console.WriteLine(h);

            }

            // 12. Phép gan mảng
            int[] mang8 = { 1, 2, 3, 4, 5, 6 };
            int[] mang9 = mang8;
            mang8[0] = 100;
            Console.WriteLine(" Mảng 8 sau đổi tại vị trí index 0 là : " + mang8[0]);
            Console.WriteLine("Mảng 9 sau đổi tại giá trị index 0 là :" + mang9[0]);
            Console.WriteLine();


            // 13. CopyTo (copy ra mảng mới trên vùng nhớ mới) và đè lên mảng cũ

            int[] mang10 = { 100, 200, 300, 400, 500 };
            int[] mang11 = { 1, 2, 3, 4, 5, 6, 7 };
            // copy thằng 10 vào thằng 11 và copy đè vào vị trí 2 cuả thằng 11
            mang10.CopyTo(mang11, 2);

            foreach (int y in mang11)
            {

                Console.Write(y + " ");
            }

            Console.WriteLine();


            // 14. copy (gán vào mảng mớ

            int[] mang12 = { 1, 2, 3, 4, 5, 6, 7 };
            int[] mang13 = new int[5];
            Array.Copy(mang12, mang13, 4); // copy 4 phần tử của mảng 12 vào mảng 13
            Console.Write("Kết quả của mảng 13 là:");
            for (int o = 0; o < mang13.Length; o++)
            {

                Console.WriteLine(mang13[o]);

            }


            // 15. clone (tạo 1 mảng mới giống hệt mảng cũ) nằm trên vùng nhớ mới (khi thây đổi mảng gốc thì không ảnh hưởng gì mảng mờ)

            int[] mang14 = { 1, 2, 3, 4, 54 };
            int[] mang15 = (int[])mang14.Clone();

            for (int i = 0; i < mang15.Length; i++)
            {

                Console.Write(mang15[i]);

            }
            Console.WriteLine();
            // 16. array.reverse() : Đảo ngược mảng

            int[] mang16 = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            Array.Reverse(mang16); // mảng sẽ bị đổi thành {9,8,7,6,5,4,3,2,1}
            foreach (int w in mang16)
            {

                Console.Write(w + " ");

            }

            Console.WriteLine();

            // 17. array.sort () : sắp xếp tăng dần
            int[] mang17 = { 1, 7, 6, 9, 10 };
            Array.Sort(mang17);
            foreach (int q in mang17) {

                Console.Write(q + " ");
            }



            // 18. ví dụ vận dụng
            Console.WriteLine(" Ví dụ vận dụng");

            /*
             1. Viết chương trình tạo 1 mảng 1 chiều gồm các phần tử là số nguyên , có n phần tử ngẫu nhiên, n do ngừoi dùng nhập từ bàn phím
            2. xuất các giá trị trong mảng
            3. đảo ngược mảng và xuất mảng sau khi đão ngược
            4. sắp xếp mảng tăng dần
            5. tính tổng các phần tử trong mảng
            6. cho ngừoi dùng nhập vào 1 số bất kỳ , kiểm tra số đó có tồn tại trong mảng hay không , nếu có xuất ra vị trí index của số đó trong mảng

             
             */

            Console.WriteLine("Mời nhập vào số phần tử của mảng :");
            int j = int.Parse(Console.ReadLine());
            int[] Mang = new int[j];
            for (int i = 0; i < Mang.Length; i++) {

                Console.Write(Mang[i] + " "); // out 0000...
            }
            Console.WriteLine();

            // 1. Nhập gía trị ngẫu nhiên
            Random f = new Random();
            for (int i = 0; i < Mang.Length; i++)
            {

                Mang[i] = r.Next(101);

            }
            // xuất mảng Random
            Console.WriteLine(" Xuất mảng ngẫu nhiên là:");
            for (int i = 0; i < Mang.Length; i++)
            {

                Console.Write(Mang[i] + " ");
            }
            //3. đảo ngược mảng
            Console.WriteLine();
            Array.Reverse(Mang);
            Console.WriteLine("Mảng sau khi đảo ngược");
            for (int i = 0; i<Mang.Length;i++)
            {

                Console.Write(Mang[i] + " ");

            }
            Console.WriteLine();

            // 4. sắp xếp giá trị mảng tăng dần
            Array.Sort(Mang);
            foreach (int l in Mang) {

                Console.Write(l + " ");

            }
            Console.WriteLine();

            // 5. tính tổng các phần tử trong mảng
            int tong = 0;
            for (int i = 0; i < Mang.Length; i++)
            {
                tong += Mang[i];

                
            }
            Console.WriteLine("Tổng các phần tử trong mảng là : " + tong);

            // 6. cho ngừoi dùng nhập vào 1 số bất kỳ , kiểm tra số đó có tồn tại trong mảng hay không , nếu có xuất ra vị trí index của số đó trong mảng
            Console.WriteLine(" Ngừoi dùng nhập vào 1 số cần tìm:");
            int so = int.Parse(Console.ReadLine());
            int kq = Array.BinarySearch(Mang, so); // binarySearch(tìm kiếm) chỉ dùng được khi ta đã sort Mảng mà thôi
            if (kq == -1) {

                Console.WriteLine(" Không tìm thấy rồi !!");

            }
            else {
                Console.WriteLine("TÌm thấy số {0} ở vị trí {1}",so ,kq);

            }

            Console.ReadKey();

        }

    }
}
