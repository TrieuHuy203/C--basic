using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace bai22_1_OOP_Cshap
{
	public class SinhVien
	{


        // 5. Biến lớp
        /*

		 1. quy tắc khai báo
		 - giống như khai báo biến
		2. mức độ truy xuất
		  + public : truy xuất được mọi nơi
		  + private : truy xuất trong class
		  + protected : truy xuất ở trong class họăc class kế thưà
		chú ý : quy tắc khai báo thuộc tính , nếu chỉ truy xuất trong class thì dùng private
		Nếu dùng cần gọi lại trong class con thì khai báo dùng protected 

		 */

        #region khai báo biến lớp
        // bước 1. khai  báo biến l
        private int maSV;
		private string tenSV;
		private float diemThiDH;

        #endregion

        // 6 hàm tạo : là hàm dùng để khởi tạo giá trị cho đối tượng , khi đối tượng được sinh ra
        // có 2 cách khởi tạo :
        /*
		 c1 : giá trị cố định
		c2: giá trị do ngừoi dùng truyền vào */

        #region contractor
        // 6.1 khai báo contractor dạng một, gán giá trị mặc định cho đối tượng


        // bước 2  : khai báo contractor để khởi tạo giá trị ban đầu cho đối tượn
        public SinhVien() { // tạo contractor giống với tên class SinhVien

			this.maSV = 0;
			this.tenSV = "No name  ";
			this.diemThiDH = 0;


		}

		// 6.2 : khai báo contractor cho ngừoi dùng nhập vào
		// do cho ngừoi dùng nhập vào nên phải khái báo 
		public SinhVien(int maSV, string tenSV,float diemThiDH) {

			this.maSV = maSV;
			this.tenSV = tenSV;
			this.diemThiDH = diemThiDH;


		}
        #endregion


        // 7. properties : khi ta viết là private ở số 5 thì phải khai báo properties thì mới xuất và lấy mã và tên sv được còn ở public thì không cần
        #region 
        // bước 3: khia báo properties để có thể can thiêp và sửa đổi dữ liệu
        // properties cho tenSV

        public string TenSV{ // tên properties nên để giống với tên biến, nhưng chữ cái đầu nên viết hoa

			get { return tenSV; } // get gía trị để đọc
			set { tenSV = value; } // gán giá trị để thay đổi gía trị cho nó

		}

		//properties cho maSV

		public int MaSV{

			get { return maSV; }
			set { maSV = value; }

		}
		public float DiemThiDH
		{
			get { return diemThiDH; }
			set { diemThiDH = value; }

		}
        #endregion

        // BÀI 22-2 - OOP
        // 10. phương thức Tostring
        // - dùng để xuất 1 đoạn văn bản mong muốn
        public override string ToString()
        {
            return this.MaSV+ "\t" + this.TenSV;
        }

				
		// 11. làm gọn gom nhóm code lại thành 1 khối #region - #endregion

		// 12 . suppport method & service themod

		// 12.1 support method
		private bool CheckDiemThiDheck()
		{

			return (this.diemThiDH -21>= 0);
		}

		//12.2 service method (xuất ra thông tin)
		public void XuatThongTin()
		{

			if (CheckDiemThiDheck() == false) {

				Console.WriteLine("Điểm thi đại học nhỏ hơn 21 và cần check lại hồ sơ");
			}
			else {
				Console.WriteLine(ToString());

			}

		}



		// 13 overloading : xem ảnh trong zl này là ví dụ về signature
		// tính tổng điểm của 2 môn
		public int Tong(int x, int y) {

			return x + y;

		}

		public int Tong(int x, int y, int z) {

			return x + y + z;
		}


		// 14. paramatter list method
		// tính tổng điểm Tb kết thúc học kỳ

		public float DiemTBKetThucHK(params float[] mang)
		{

			float s = 0;
			foreach (float i in mang)
			{

				s += i;

			}
			return (s / mang.Count());

		}

    }
}

	