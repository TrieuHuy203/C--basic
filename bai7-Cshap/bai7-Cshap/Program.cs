
// BÀI 7 : IF - ELSE IF - ELSE
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai7_Cshap
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. if - e
            float diemTotNghiep;
            Console.WriteLine("Mời nhập vào điểm tốt nghiệp để kiểm ");
            diemTotNghiep = float.Parse(Console.ReadLine());
            // check điều kiện
            if (diemTotNghiep > 7.0)
            {
                Console.WriteLine("Điểm tốt nghiệp của bạn là {0} bạn đã đỗ", diemTotNghiep);

            }
            else
            {
                Console.WriteLine("Diểm tốt nghiệp của bạn là {0} bạn đã trượt", diemTotNghiep);

            }

            // 2. if- else if - else
            /*
             
            Nhập vào điểm trung bình và cho biết xếp loại của hoc sinh theo tiêu chuẩn sau
            - giỏi : dtb >=8
            - khá : 8 > dtb >=6.5
            - TB : 6.5>dtb>=5
            -Yếu : dtb <5

             */




            float diemTB;
            Console.WriteLine("Mời nhập vào điểm trung bình để kiểm tra xếp loại");
            diemTB = float.Parse(Console.ReadLine());
            if (diemTB >= 8)
            {
                Console.WriteLine("Bạn là học sinh giỏi");
            }
            else if (8 > diemTB && diemTB >= 6.5)
            {
                Console.WriteLine("Bạn là học sinh khá");
            }
            else if (6.5 > diemTB && diemTB >= 5)
            {
                Console.WriteLine("Bạn là học sinh trung bình");
            }
            else
            {
                Console.WriteLine("Bạn là học sinh yếu ");
            }
            Console.ReadLine();

        }
    }
}



