/*

BÀI 20 : HÀM TRONG C#
 
 */


/*
 1. khái quát về hàm
khi muốn thực hiện 1 đoạn code nào đó nhiều lần , thay vì phải copy đi copy lại đoạn code đó, dẫn đến
chương trình bị trùng lặp code nhiều lần => khi đó ta sử dụng hàm

- hàm là 1 khối lệnh thực thi công việc hoàn chỉnh (module)
hàm còn được gọi là chương trình con , phường thức, hành vi
- hàm có thể gọi từ chương trình chinh (hàm main ) hoặc từ 1 hàm khác
- hàm có 2 loại : trả về giá trị (có return)
                : không trả về giá trị : gọi là hàm thủ tục (procedure)


- công dụng:
1. chia nhỏ phân việc của dự án
2. tái sử dụng: khi cần chỉ gọi lại chương trình con mà không cần phải viết 
 
 */




// 2. khai báo hàm :
// cú pháp :
/*
  <kiểu trả về > <Tên hàm> (<kiểu biến 1><tham số 1>,....)
{

Nội dung hàm;
return <giá trị trả về>;

}
chú ý : nếu là hàm thủ tục thì dùng void thay cho kiểu trả về


hàm có return phải có kiểu trả về
hàm không có return thì thay thế kiểu trả về bằng void.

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
        // 1. hàm có kiểu trả về (r)eturn
        static int Tong(int x, int y, int z)
        {

            return x + y + z;

        }

        // 1.1 tính diẹn tích hình chữ nhật
        static double dienTichHCN(double dai, double rong)
        {
            return dai * rong;

        }

        // 1.2 hàm ghép họ và tên
        static string GhepHoTen(string ho, string ten)
        {

            return ho + " " + ten;

        }

        // 1.3 kiểu trả chẳn lẻ
        static int chanLe(int x)
        {

            if (x % 2 == 0) {

                return 1; // chẳn

            }
            else {

                return 0; // lẻ
            }


        }


        // 2. hàm không có kiểu trả về (void)
        // 2.1 hàm in ra lời chào
        static void chao()
        {

            Console.WriteLine("Xin chào");


        }


        // 2.2 hàm hiển thị thông tin đơn hàng
        static void IndonHang(string ten, int soLuong, double gia)
        {
            Console.WriteLine("Tên đơn hàng: "+ten);
            Console.WriteLine("Số lượn đơn hàng: "+soLuong);
            Console.WriteLine("Giá đơn hàng: "+gia);
        }


        // 2.3 hiển thị cảnh báo
        static void  noiDung(string nd)
        {
            Console.WriteLine("⚠️ Cảnh báo: " + nd);

        }

        static void Main(string[] args)
        {
            // 1. gọi hàm tính tổng
            int KetQua = Tong(1,2,3);
            Console.WriteLine("Kết quả tổng sau khi tính bằng = "+KetQua);
            Console.WriteLine();
            // 1.1 gọi hàm tính diện tích hình chữ nhật
            double dienTichhcn = dienTichHCN(2, 3);
            Console.WriteLine("Diện tích hình chữ nhật sau khi tính là : "+ dienTichhcn);

            // 1.2 gọi hàm ghép họ và tên
            string name = GhepHoTen("Triệu", "Thanh");
            Console.WriteLine(name);


            //1.3 gọi hàm chản lẻ
            int kq =  chanLe(5);  // kq sẽ bằng 0
            Console.WriteLine();
            // 1.3 gọi hàm theo kiểu in ra chẳn lẻ thì dùng if else trong hàm  main

            Console.WriteLine(" nhập vào 1 số để kiểm tra:");
            int n = int.Parse(Console.ReadLine());
            // gọi hàm chanle
            int kq1 = chanLe(n); // khi gọi như vậy tham số của n sẽ được chuyển vào
            /*Ví dụ từng bước
Giả sử người dùng nhập 8:
int n = int.Parse(Console.ReadLine());
→ bây giờ n = 8.
int kq = ChanLe(n);
→ tương đương int kq = ChanLe(8);.
Khi chạy hàm ChanLe(int x), C# sẽ gán x = 8.*/

            if (kq1 == 1) {

                Console.WriteLine(" số chẳn");
            }
            else if(kq1==0) {

                Console.WriteLine("số ");
            }

            //2.1 gọi hàm in ra lời chào
            chao();

            // 2.2 gọi hàm in ra đơn hàng
            IndonHang("Laptop",2,15000.5);

            // 2.3 gọi hàm cảnh báo
            noiDung("Bạn sắp hết pin");



            /*
             🔑 Quy tắc nhớ nhanh:
Nếu hàm chỉ làm việc gì đó (in ra, hiển thị, ghi log, gửi thông báo) → dùng void.
Nếu hàm cần tính toán, xử lý rồi trả kết quả để dùng tiếp → dùng kiểu dữ liệu (int, double, string, bool…).
             */

            Console.ReadKey();
        }

    }
}
