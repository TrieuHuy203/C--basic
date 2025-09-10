/*
 
 bài tập 20:
viết chương trình kiểm tra tính hợp lệ của mật khẩu: aaaaaAAAAAA1
* mật khẩu hợp lệ khi có ít nhất 6 ký  chứa ít nhất 1 chữ  (chữ cái thường hoặt hoa đều )
* * chứa ít nhất 1 chữ số
* cho người dùng nhập vào mật khẩu đẻ login / so sánh nếu đúng thông báo đăng nhập thành công, sai quá 5 lần khoá đăng nhập , thoát chương trình

 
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




            Console.WriteLine("Mời nhập vào mật khẩu (ít nhất 6 ký tự , 1 số, 1 chữ cái): ");
            string mk = Console.ReadLine();// 123456a
            bool check = true;

            int demSo = 0, demKyTu = 0;

            while (check)
            {
                foreach (char c in mk)
                {

                    if (char.IsDigit(c))
                    {

                        demSo++;
                    }
                    else if (char.IsLetter(c)) {

                        demKyTu++;
                    }

                }

                Console.WriteLine(demKyTu);
                Console.WriteLine(demSo);

                if (demSo * demKyTu != 0 && mk.Length >= 6)
                {
                    Console.WriteLine(" Nhập mk thành ");
                    check = false; // thoát vòng lặp vì nãy để là true nên h flase là thoát vòng lặp 

                }
                else {

                    Console.WriteLine(" mật khẩu không hợp lệ , nhập lại mật khẩu (mật khẩu ít nhất có 6 ký tự)");
                    mk = Console.ReadLine();
                    check = true; // để cho chạy lại vòng 
                }
            }

            Console.WriteLine("bạn đã đăng ký mk thàng công, mk của bạn là: "+mk);

            // 2. cho người dùng nhập vào mk đẻ login
            // so sánh , nếu đúng mở cửa, sai qúa 5 lần khoá đăng nhập , thoát chương trình
            string login;
            Console.WriteLine(" Mời nhập vào mk đăng nhập :");
            login = Console.ReadLine();
            // đếm login (vì đề bài yêu cầu là quá 5 lần nên phải đếm)
            int demLogin = 0;

            while (true)
            {

                bool kq = mk.Equals(login);
                if (kq == true)
                {

                    Console.WriteLine("Đăng nhập thành công");
                    break;


                }
                else {

                    demLogin++;
                    if (demLogin <= 5) {


                        Console.WriteLine(" nhập lại mk, nhập sai {0}/5:", demLogin);

                        login = Console.ReadLine();
                    }
                    else {

                        Console.WriteLine(" bạn đã nhập mk sai 5 lần, khoá đăng ");
                        break;
                    }
                  
                }

            }


            Console.ReadKey();
        }
    }
}



