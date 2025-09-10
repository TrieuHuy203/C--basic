

/*
 
 BÀI 13: DATATIME VÀ Radom  */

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
            // hàm random : tạo số ngẫu nhiên

            Random random = new Random();
            int soNguyen = random.Next(50,1000);
            Console.WriteLine("số được random là: " + soNguyen);


            // hàm datatime : làm việc với ngày và giờ


            // lấy thời gian hiện tại
            DateTime gioHienTai = DateTime.Now;
            DateTime now = DateTime.Now;
            Console.WriteLine("Thời gian hiện tại: "+ gioHienTai);

            // lấy ngày hiện tại (chỉ lấy ngày bỏ giờ)
            DateTime toDay = DateTime.Today;
            Console.WriteLine(" ngày hôm nay là :"+ toDay.ToLongDateString());

            // tạo 1 datatime cụ thể (năm , tháng ,ngày)
            DateTime myBirthday = new DateTime(2000, 12, 15);
            Console.WriteLine("Sinh nhật của tôi là :"+myBirthday.ToLongDateString());

            // cộng thêm ngày và giờ 
            DateTime ngayMai = DateTime.Now.AddDays(2);
            Console.WriteLine("Ngày ngày mai:"+ngayMai);


       
            // Định dạng ngày giờ (format)
            Console.WriteLine("Định dạng dd/MM/yyyy: " + now.ToString("dd/MM/yyyy"));
            Console.WriteLine("Định dạng HH:mm:ss: " + now.ToString("HH:mm:ss"));



            // ví dụ viết chương trình nhập vào ngày tháng năm sinh

                Console.WriteLine("Mời nhập vào ngày tháng năm sinh của bạn:");
                string date;
                date = Console.ReadLine();
                DateTime sn = DateTime.Parse(date);
                Console.WriteLine("ngày sinh :"+sn.ToString("dd"));
                Console.WriteLine("tháng sinh: "+sn.ToString("MM"));
                Console.WriteLine("năm sinh: "+sn.ToString("yy"));

            Console.ReadKey();

        }

    }
}
