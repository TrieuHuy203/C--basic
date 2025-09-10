

/*
 
 BÀI 22-1 : HƯỚNG ĐỐI TƯỢNG OOP C#


1. khai báo lớp và đối tượng
 - đối tượng (object) trong lập trình hướng đối tượng giống như 1 đối tượng cụ thể trong thực tế
 - Mỗi đối tượng có thuọc tính và hành vi riêng
 + thuộc tính : đặc điểm cuả đối tượng
+ phương thức : hành vi của đối tượng
+ 1 con chó tên luccy : là 1 đối tượng cụ thể
 - Các đối tượng có các phương thức giống nhau được gom lại thành 1 lớp để dễ quản lý

2. quy tác khai bao tên lớp
 - nên viết hoa chữ cái đầu
vd : SinhVien  ; GiaoVien

3. Tạo class :
cấu trúc chung
public class SinhVien
{

// khai báo biến lớp (thuộc tính )
kieubientenbien1;
kieubientenbien2 ;



// khai báo phương thức
PhuongThuc1();
PhuongThuc2();

}
 
 
 
 
 */




/*
 
 BÀI 22-2 : OOP IN C#

1.  method c#
2.  service method & support method
3. overloading method
4. parametter list method
 */


/*
 
 1. khái niệm phương thức
- phương thức được xây dựng sẳn trong C#
vd: chuyển đổi char sang viết hoa

  Console.WriteLine(char.ToUpper(Ký ));

vd2: kiểm tra xem ký tự có phải là chữ số hay không
console.WriteLine(char.IsDiget(haha));





2. bản chất của phương thức trong lặp trình hướng đối tượng :
- các hàm bên trong lớp ( hay nói cách khác nó là các khối lệnh thực hiện 1 công việc hoàn chỉnh)
ví dụ:
1. tính điểm trung bình của sinh viên
2. tính lương cho giảng viên
3. Tính học phí miễn giảm cho sinh viên vùng khó khăn
4. Tính học bỏng cho sinh viên theo ngành



3. Truy xuất phương thức
cú pháp :
tenDoiTuong.tenPhuongThuc();


10. phường thức Tostring :
- dùng phương thức Tostring để xuất 1 đoạn văn bản mong muốn



		// 11. làm gọn gom nhóm code lại thành 1 khối #region - #endregion


12. service method & support method.
- một lớp có nhiều phương thức , có những phương thức public ra  (service method)
-còn những phương thức chỉ sử dụng trong lớp (support metho)

12.1 support method : dùng để hổ trợ bên trong phương . không truy xuất được bên  => dùng từ khoá .
12.2 service  method : Truy xuất được bên ngoài => dùng từ khoá public


13. overloading method : xem ảnh video phút 18:21

14. parmatter list method :
- 1. Trong trường hợp ta không thể nắm được đối số , hoặc số lượng đối số quá , C# cung cấp thêm lựa chọn paramatter


15. auto - implemented properties
 - thuộc tính triển khai tự động

 
 */






using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai22_1_OOP_Cshap
{
    internal class Program
    {
       

        static void Main(string[] args)
        {

            // 4. Tạo 1 đối tượng mới
            // cú pháp : TenLop tendoituong = new TenLop()
            SinhVien sinhVien1 = new SinhVien(); //[SinhVien] tên của class SinhVien
            SinhVien sinhVien2 = new SinhVien();


            // xuất thông tin của sinhvien 1 và 2
            Console.WriteLine(sinhVien1.MaSV); 
            Console.WriteLine(sinhVien2.MaSV);
            Console.WriteLine(sinhVien1.TenSV);
            Console.WriteLine(sinhVien2.TenSV);
            Console.WriteLine("Tên sinh viên là : " + sinhVien1.TenSV);
           



            // 4.1 tạo 1 đối tượng có truyền vào luôn giá trị ban đầu
            SinhVien sinhVien3 = new SinhVien(3, "NGuyễn văn ba,",8);
            Console.WriteLine("Tên sinh viên 3 là : "+ sinhVien3.TenSV);


            // 10. sửa dữ liệu đối tượng    
            sinhVien3.MaSV = 12345;
            sinhVien3.TenSV = " Obama";
            Console.WriteLine("Mã sinh viên số 3 là : " + sinhVien3.MaSV);
            Console.WriteLine("Tên sinh viên số 3 là : "+sinhVien3.TenSV);



            // 10.1 xuất phương thức Tostring
            Console.WriteLine(sinhVien1.ToString());
            Console.WriteLine(sinhVien2.ToString());
            // hoặc
            Console.WriteLine(sinhVien1);
            Console.WriteLine(sinhVien2);
            Console.WriteLine(sinhVien3);




            // xuất 12
            // service method & support method
            SinhVien sinhVien4 = new SinhVien(3,"Nguyên văn ba",21);

            sinhVien4.XuatThongTin();

            // truy xuất 13
            SinhVien sinhVien5 = new SinhVien();
            Console.WriteLine(sinhVien5.Tong(1, 2));
            Console.WriteLine(sinhVien5.Tong(1,2,3));


            // truy xuất
            // 14. paramatter list method

            Console.WriteLine(sinhVien1.DiemTBKetThucHK(1,2,3,3,4,5,6,9,9,9,9,9,9,7,7));


            // truy xuất 15 auto implemented properties

            HocSinh hocSinh1 = new HocSinh();
            hocSinh1.Name = "Tèo";
            hocSinh1.Email = "teo123@gmail.com";
            hocSinh1.Phone = "0284758765";
            Console.WriteLine(hocSinh1);

            Console.ReadKey();
        }


    }
}
