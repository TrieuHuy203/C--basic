/*
 
BÀI 19 : DICTIONARY

khái niệm : dictionary là 1 collections lưu trữ dữ liệu dứoi dạng cặp key - value.
dictionary : dùng để chứa một bảng biến đổi 1-1 giữa 2 tập hợp:
 Tập nguồn (hay tập khoá (key)): chưa các thông tin cần tra cứu
Tập đích (hay tập giá trị (value)): chứa thông tin của mỗi key từ tập nguồn
Chú ý : key là duy nhất không trùng lập.


Cú pháp:
Dictionary <int,string> dic = new Dictionary<int,string>();
trong đó:
int là kiểu dữ liệu của key
string là kiểu dữ liệu của value
 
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

// 2. khai bá
Dictionary<int,string> dic = new Dictionary<int, string>();


            // 3. khởi tạo ds có sẳn 1 số phần tử
            // các phần tử liệt kê sau {}

            Dictionary<int, string> dic2 = new Dictionary<int, string>() { { 1, "obama" }, { 2, "jackma" } };
            Dictionary<string, int> dic3 = new Dictionary<string, int>() { { "20H11234",0934780394},{"235Y8734",834756934 } };
            // 4 . add (Thêm phần tử vào dic)
            Dictionary<int, string> dic4 = new Dictionary<int, string>();
            dic4.Add(1, "Lò vi sóng");
            dic4.Add(2, "Nồi cơm điện");
            dic4.Add(3, "Bếp điện tử");


            // 5. duyệt dic và show ra
            foreach (KeyValuePair<int, string> kq in dic4)
            {
                //Console.WriteLine();

                // xuất riêng từng cái
                Console.WriteLine(kq.Key);
                Console.WriteLine(kq.Value);

               
            }


            // 6. dic.ContainsKey ()
            // kiểm tra xem 1 key có tồn tại trong dic hay không
            // true : nếu có tồn tại
            // false : nếu không tồn tại
            bool kq1 = dic4.ContainsKey(1); // kiểm tra xem có key 1 trong dic4 hay không
            Console.WriteLine("Kết quả kiểm tra :"+kq1);




            // 7. dic.ContainsValue()
            // kiểm tra xem 1 value có tồn tại trong dic hay không
            /*
             true : nếu có tồn tại
            false: nếu không có tồn tại
             
             */
            bool kq3 = dic4.ContainsValue("Hahahaha");
            Console.WriteLine("Kết quả kiểm tra value: "+kq3 );


            // 8. dic[key]: lấy value từ key
            string name = dic4[1];
            Console.WriteLine(name);
            // 8.1 gán giá trị
            dic4[2] = "ĐỔi Văn Mới";
            Console.WriteLine(dic4[2]);



            // 9. dic.Remove(key);: xoá phần tử theo key
            dic4.Remove(1);
            Console.WriteLine("Dic4 sau khi xoá:");
            foreach (KeyValuePair<int, string> kq4 in dic4)
            {

                Console.WriteLine(kq4);

            }


            // 10. dic.Clear(): xoá toàn bộ phần tử
            dic4.Clear();
            Console.WriteLine("dic4 sau khi xoá");
            foreach (KeyValuePair<int, string> kq5 in dic4)
            {
                Console.WriteLine(kq5);


            }
            Console.WriteLine();

            // 11. chuyển Values dic => list (bê hết value sang 1 ds mới)
            Dictionary<string, int> dic5 = new Dictionary<string, int>() { { "20H67247",6787982},{"32Y567348",47955237 } };

            List<int> ds7 = new List<int>();
            ds7 = dic5.Values.ToList();
            Console.WriteLine("Ds value là:");
            foreach (int s in ds7)
            {

                Console.WriteLine(s+" ");

            }


            Console.WriteLine();

            // 12. chuyển key dic => list
            List<string> ds8 = new List<string>();
            ds8 = dic5.Keys.ToList();
            Console.WriteLine("Ds Key là:");

            foreach (string y in ds8)
            {

                Console.WriteLine(y+" ");
            }


            // 13. Dic.Coun() : Đếm số phần  tử

            Console.WriteLine("Số phần tử của dic5 là:"+ dic5.Count());

            Console.ReadKey();


        }

    }
}
