
/*
 
 bài tập 18:

Viết chương trình nhập vào số nguyên a > 0 nhập  từ bàn phím
và cho biết số đó có phải là số nguyên tố hay không
        (Số nguyên tố là số >1 , và chỉ chia hết cho 1 và chính )

- kết thúc chương trình hỏi nguời dùng là bạn có muốn tiếp tục sử dụng chương trình ?
nếu chọn không thì thoát chương trình

 */

using System;

class Program
{
    static void Main()
    {
        int a;
        Console.WriteLine("Nhập vào số nguyên a > 0 :");
        a = int.Parse(Console.ReadLine());

        while (a <= 0) // chỉ nhận số dương
        {
            Console.WriteLine("Bạn đã nhập sai, hãy nhập lại:");
            a = int.Parse(Console.ReadLine());
        }

        bool laNguyenTo = true;

        if (a < 2) // loại các số 0,1
        {
            laNguyenTo = false;
        }
        else
        {
            for (int i = 2; i <= Math.Sqrt(a); i++) // chỉ cần kiểm tra tới căn bậc 2 của a
            {
                if (a % i == 0)
                {
                    laNguyenTo = false;
                    break;
                }
            }
        }

        if (laNguyenTo)
            Console.WriteLine("Số {0} là số nguyên tố", a);
        else
            Console.WriteLine("Số {0} không phải là số nguyên tố", a);

        Console.ReadLine();
    }
}
