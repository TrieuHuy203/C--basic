/*
 
 bài tập 26:
VIét chương trình trả lời kết quả của các phép tính
quest ={"2+5+7=""5*10 = "" sqrt(16) = ""12%2=""5//2 = "}
 
 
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

            List<string> quest = new List<string>() { "2+5+7=","5*10 = ","sqrt(16) = ","12%2=","5//2 = " };
            List<int> traLoi = new List<int>() { 14,50,4,0,4};

            for (int i = 0; i < quest.Count; i++)
            {

                Console.WriteLine(quest[i]);
              
                int ans = int.Parse(Console.ReadLine());
                if (ans == traLoi[i])
                {
                    Console.WriteLine("Contrct");


                }
                else {

                    Console.WriteLine("Wrong, the answer is" + traLoi[i]);
                }

            }    

            Console.ReadKey();


        }

    }
}
