/*
 
 bài tập 22 :
cho chuỗi
a = "


tôi chăm học
tôi chiệu khó
tôi đẹp trai




"
 
 đếm có bao nhiêu từ 
 */

string a =@"
tôi chăm học
tôi chiệu khó
tôi đẹp trai";

// tách từ ra
string[] lst = a.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

int dem = 0;
foreach ( string s in lst)

{

   
    if ("tôi".Equals(s))
    {
        dem++;

    }
    
}
Console.WriteLine(dem);

Console.ReadKey();