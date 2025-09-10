/*
 viết chương trình tách số và chữ thành 2 chuỗi riêng biệt

 
 */


Console.WriteLine("Mời nhập vào 1 chuỗi:");
string s = Console.ReadLine();
string so = "";
string chu = "";

foreach (char c in s) {
    Console.WriteLine();
    if (char.IsDigit(c))
    {

        so += c;

    }
    else if (char.IsLetter(c)){
        chu += c;

    }
}
Console.WriteLine(so);
Console.WriteLine(chu);

Console.ReadKey();


    