/*

BÀI 18: LIST
 
 */


// cú pháp khởi tạo list
// list<int> ds3 = new list <int>(){1,2,3,4,5}



/*
 
3. Một số phương thức hay dùng
Add(value) : thêm 1 phần tử vào cuối list.
Insert(index, value) : chèn vào vị trí nào đó.
Remove(value) : xóa theo giá trị.
RemoveAt(index) : xóa theo vị trí.
Count : đếm số phần tử trong list.
Contains(value) : kiểm tra có tồn tại giá trị đó không.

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



            // 1. Lời nói đầu
            /*

             do hạn chế của mảng : không thể thêm , xoá phần tử
            c# cung cấp List , chúng ta có thể thêm xoá và thay đổi kích cỡ của list!
             */

            // 2. khởi tạo List
            List<int> ds1 = new List<int>(); // ds cách số nguyên
            List<float> ds2 = new List<float>(); // ds các số thập phân
            List<string> ds3 = new List<string>(); // ds các chuỗi


            // 3. khởi  tạo danh sách có sẳn 1 số phần tử
            // các phần tử liệt kê sau {}

            List<int> ds4 = new List<int>() { 1, 2, 3, 4, 5 };
            // duyệt và xuất ds này ra ta có thể dủng for hoặc foreach

            foreach (int i in ds4)
            {

                Console.Write(i);

            }
            Console.WriteLine();

            // 4. add ( thêm phần tử vào chuỗi list)
            List<int> ds5 = new List<int>() { 1,2,3};
            ds5.Add(100);
            ds5.Add(200);
            ds5.Add(300);
            for (int i = 0; i<ds5.Count;i++)
            {
                Console.Write(ds5[i]+"\t");
            }

            Console.WriteLine();


            // 5. remove (oject) (xoá phần tử đầu tiên (kiểu phần tử trùng ) nếu tìm thấy trong list)

            List<int> ds6 = new List<int>() { 1, 2, 3, 4, 5, 6, 7 };
            ds6.Remove(2); //  số 2 là só cần xoá chứ không phải vị trí index (xoá phần tử số 2 lần đầu tiên tìm thấy trong d)
            foreach (int j in ds6)
            {

                Console.Write(j+" ");

            }
            Console.WriteLine();


            //6. Count: đếm số phần tử trong ds (giống Lenght trong mảng 1 chiều)s
            List<int> ds7 = new List<int>() { 1, 2, 3, 4, 5, 6, 7 };
            Console.WriteLine(ds7.Count); // trả về là 7


            Console.WriteLine();



            // 7. clear (xoá toàn bộ phần tử)
            List<int> ds8 = new List<int>() { 1, 2, 3, 4, 5 };
            ds8.Clear();
            foreach (int u in ds8)
            {
                Console.WriteLine(u);

            }
            Console.WriteLine();

            // 8. ds8.AddRange(ds9) : thêm toàn bộ ds9 vào cuối ds8
            List<int> ds9 = new List<int>() { 1,2,3};
            List<int> ds10 = new List<int>() { 100, 120 };
            ds9.AddRange(ds10);

            foreach (int y in ds9)
            {
                Console.Write(y+" ");

            }
            Console.WriteLine();
            // 9. bool biến = <ds>.Contains(<value>) : kiểm tra có tồn tại value trong list không
            // có trả về true , không trả về false

            List<int> ds11 = new List<int>() { 4,5,6};
            bool kq = ds11.Contains(5);
            Console.WriteLine(kq); // true
            Console.WriteLine();


            // 10. GetRange (int index, int cout)
            // trả về 1 list con , lấy từ vị trí index, và count ký tự của list nguồn

            List<int> ds12 = new List<int>() { 1, 2, 3, 4, 5, 6, 76 };
            List<int> ds13 = ds12.GetRange(1, 2); // bắt đầu từ vị trí số 1 và lấy đi 2 phần tử;
            foreach (int h in ds13) {
                Console.Write(h+" ");

            }


            Console.WriteLine(
                );

            // 11. inthec biến = ds.IndexOf(<value>)
            // trả về vị trí index tìm thấy, nếu không thấy trả về -1
            List<int> ds14 = new List<int>() { 1, 2, 3, 4, 5, 6, 7 };
            int checkIndex = ds14.IndexOf(1); // trả về 0 vì số 1 nằm ở vị trí 0
            Console.WriteLine(checkIndex);
            Console.WriteLine();



            // 12. Insert (int index, value)
            // chèn thêm value vào vị trí index chỉ định
            List<int> ds15 = new List<int>() { 1, 2, 3, 4, 5 };
            ds15.Insert(0, 1000);
            foreach (int t in ds15)
            {

                Console.Write(t+" ");

            }

            Console.WriteLine();
            // 13. InsertRange (Iindex , <ds chèn thêm>)
            // chèn thêm cả 1 ds vào vị trí index của list gốc

            List<int> ds16 = new List<int>() { 1, 2, 3 };
            List<int> ds17 = new List<int>() { 4, 5, 6, 7, 8, 9, 10, 100 };
            ds16.InsertRange(2, ds17);// chèn  tất cả các phần tử của ds17 vào vị trí thứ 2 của ds16
            for (int i = 0; i < ds16.Count; i++)
            {

                Console.Write(ds16[i]+"\t");

            }

            Console.WriteLine();

            // 14. RemoveAt (int index);
            // xoá phần tử tại vị trí index chỉ định
            List<int> ds18 = new List<int>() { 1, 2, 3, 4, 5 };
            ds18.RemoveAt(2); // xoá số nằm ở vị trí số index số 2
            foreach (int l in ds18)
            {
                Console.Write(l + " ");

            }

            // 15. RemoveRange (int index , int count)
            // Xoá từ index và xoá đi count phần tử
            List<int> ds19 = new List<int>() { 1,2,3,4,5,6,7};
            ds19.RemoveRange(0, 2); // xoá từ vị trí sô 0 và xoá đi 2 phần tử
            for (int i = 0; i < ds19.Count; i++)
            {
                Console.Write(ds19[i]);

            }

            Console.WriteLine();
            // 16 . <ds>.Reverse(); Đảo ngược ds
            List<int> ds20 = new List<int>() { 1, 2, 3, 4, 5 }
            ;
            ds20.Reverse();
            foreach (int g in ds20)
            {
                Console.Write( g+" " );

            }
            Console.WriteLine();


            // 17.  ds.Sourt(); sắp xếp tăng dần
            List<int> ds21 = new List<int>() { 2, 3, 5, 21, 43, 56, 5 };
            ds21.Sort();
            foreach (int r in ds21)
            {
                Console.Write(r + " ");

            }
            Console.WriteLine();

            // 18. BinarySearch
            // tìm kiếm nhị phân , chỉ dùng sau khi đã sắp xếp mảng

            List<int> ds22 = new List<int>() { 4, 65, 34,54, 543, 42365, 232, 1 };
            ds22.Sort();
            int timKiem = ds22.BinarySearch(34);
            Console.WriteLine(timKiem); // trả về 2 vì vị trí 34 là nằm ở vị trí index 2


            // 19. TÌm max, min
            int kq1 = ds22.Max();
            Console.WriteLine("gía trị max là: "+kq1);
            Console.WriteLine(" giá trị min là: "+ds22.Min());


            Console.ReadKey();
            

        }

    }
}
