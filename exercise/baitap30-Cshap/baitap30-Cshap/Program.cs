/*
 bài tập 30:


Dictionary<string, int> dic = new Dictionary<string, int>(){ {"A",1},{"B",2},{ "C",3},
{ "D",2},{ "E",1},{ "F",4},{ "G",2},{ "H",4},{ "I",1},{ "J",8},{ "K",5},{ "L",1},
{ "M",3},{ "N",1},{ "O",1},{ "P",3},{ "Q",10},{ "R",1},{ "S",1},{ "T",1},{ "U",1},
{ "V",4},{ "W",4},{ "X",8},{ "Y",4},{ "Z",10} };


1. tách số và chữ , hiển thị lên màn hình
2. tính tổng các số
3. chuyển đổi chuỗi :"University of Technology and Eduction " sang số
 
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
            Dictionary<string, int> dic = new Dictionary<string, int>(){ {"A",1},{"B",2},{ "C",3},
{ "D",2},{ "E",1},{ "F",4},{ "G",2},{ "H",4},{ "I",1},{ "J",8},{ "K",5},{ "L",1},
{ "M",3},{ "N",1},{ "O",1},{ "P",3},{ "Q",10},{ "R",1},{ "S",1},{ "T",1},{ "U",1},
{ "V",4},{ "W",4},{ "X",8},{ "Y",4},{ "Z",10} };

            foreach (KeyValuePair<string, int> pair in dic)
            {
                Console.WriteLine(pair);

            }

            // 1. tách chữ : ToLisst()
            List<string> ds = new List<string>();
            ds = dic.Keys.ToList();
            Console.WriteLine("Chữ cái sau khi được ");
            foreach (string key in ds)
            {

                Console.Write(key.PadRight(3)); // PadRight(3) căn phải 3 ký t

            }
            Console.WriteLine();

            // tách số: Tolist

            List<int> ds2 = new List<int>();
            ds2 = dic.Values.ToList();
            Console.WriteLine("Chữ số sau khi tách là: ");
            foreach (int i in ds2)
            {
                // i là kiểu nguyên muốn căn giữa phải chuyển sang kiểu string mới căn được
                Console.Write(i.ToString().PadRight(3));

            }

            Console.WriteLine();

            // 2.  tính tổng của các số
            int tong = ds2.Sum();
            Console.WriteLine("Tổng = "+tong);


            // chuyển đổi chuỗi :"University of Technology and Eduction " sang số

            
            string s = "University of Technology and Eduction";

            // chuyển hết chuỗi đó sang chữ hoa
            string s2 = "";
            foreach (char c in s)
            {
                s2 += char.ToUpper(c);

            }
            Console.WriteLine("Chuỗi sau khi viết hoa là:");
            Console.WriteLine(s2);

            // chuyển đổi sang số
            string so = "";
            foreach (char c in s2)
            {

                // Console.WriteLine(c);

                if (c == ' ')
                {
                    so += c;

                }
                else {

                    so += dic[c.ToString()];

                }
                



            }
            Console.WriteLine(so);

            Console.ReadKey();


        }

    }
}
