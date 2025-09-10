

// BÀI 2: BIẾN VÀ KIỂU DỮ LIỆU TRONG C#



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai2_Cshap
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // khởi tạo biến
            int soluong = 0;
            float diemTB = 8.9f;
            string name = "Thanh Trieu";


            // khai báo biến
            int a;
            byte tuoi;


            // xuất biến ra màn hình
            Console.WriteLine("Số lượng là : {0}",soluong);
            Console.WriteLine("Số lượng là: {0}, điểm trung bình là: {1}",soluong,diemTB);




            // ép kiểu dữ liệu [để tính toán chính xác hơn]
            int d = 1;
            int c = 2;
            float n = d / c;
            Console.WriteLine("Giá trị của n là :" + n); // kết quả của bài toán này là nó ra bằng 0 (sai)

            int r = 1;
            int w = 2;
            float t = (float)r / w;
            Console.WriteLine("Giá trị của t là:" + t); ;// khi ép kiểu vào thì tính toán đúng hơn kêts quả là 0.5


            // gán giá trị
            byte o = 255;
            int p = o; // bây giờ giá trị của p là 255


            //khi ép thằng lớn hơn xuống kiểu bé hơn thì sẽ báo lỗi
            //vd
            int l = 6000;
            //   byte u = l; // báo lỗi vì byte tối là 255
            //ép tường minh
            byte u = (byte)l;
            Console.WriteLine(p);





            //kiểm tra kiểu dữ liệu
            var j = 113;
            Console.WriteLine("Kiểu dữ liệu của y là: {0}" , j.GetType().ToString()); //Kiểu dữ liệu của y là: System.Int32 ]
            var s = "Toàn";
            Console.WriteLine("Kiểu dữ liệu của s là :{0}",s.GetType().ToString());
            var m = 17.9;
            Console.WriteLine("Kiểu dữ liệu của m là:"+m.GetType().ToString());
            Console.ReadLine();


            
        }
    }
}


