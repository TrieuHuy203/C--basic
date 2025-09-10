/*
 
 bài tập 29:
Viết chương tình sử dụng dic chưa 5 user name và password
chương trình yêu cầu nhập vào username và pass
1. Nếu username không có trong dic, chương trình báo username không tồn tại
2. nếu username đúng mà pass sai thì báo : password sai
3. nếu user, pass đúng thì bạn đã login thành công

 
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


            Dictionary<string, string> dic = new Dictionary<string, string>();
            dic.Add("user1","123456");
            dic.Add("user2", "123456");
            dic.Add("user3", "123456");
            dic.Add("user4", "123456");
            dic.Add("user5", "123456");

            // duyet dic
            foreach (KeyValuePair<string, string> pair in dic)
            {

                Console.WriteLine(pair);

            }

            // 0. chương trình yêu cầu nhập vào username và password
            Console.WriteLine(" mời nhập vào userame: ");
            string username = Console.ReadLine();
            Console.WriteLine( "Mời nhập vào password");
            string mk = Console.ReadLine();

            // check user có tồn tại
            if (dic.ContainsKey(username) == false)
            {

                Console.WriteLine("User không tồn tại");

            }
            else {
                if (dic[username] == mk) {

                    Console.WriteLine(" đăng nhập thành công");
                }
                else {

                    Console.WriteLine("sai mật khẩu");

                }

            }



            Console.ReadKey();


        }

    }
}
