using System.Data;
using System.Runtime.InteropServices;

Console.WriteLine("Week 3 Tut");
Console.WriteLine("Arthimetic Operatios");

int a =5;
int b=3;

Console.WriteLine(a+b);
Console.WriteLine(a-b);
Console.WriteLine(a*b);
Console.WriteLine("Divide" + a/b);
Console.WriteLine(a % b);
Console.WriteLine(5.0/3);

Console.WriteLine("Assignment Operators");
int score = 50;
score +=10;
score -=5;
score *=2;
Console.WriteLine("THe score is" + score);


Console.WriteLine("INcrement and Decrement OPerators");
int x =5;
Console.WriteLine("Post INcrement:"+ x++);
Console.WriteLine("PReicrement:"+ ++x);

Console.WriteLine("Post Decrement:"+ x--);
Console.WriteLine("pre decrement:"+ --x);

Console.WriteLine("Realtional Operators");
int age = 17;
Console.WriteLine(age==20);
Console.WriteLine(age >=18);
Console.WriteLine(age<18);

Console.WriteLine("LOfical OPerators");

int userAge= 30;
bool userID= true;

Console.WriteLine(userAge>=18 && userID);
Console.WriteLine(userAge <18 || userID);
Console.WriteLine(!userID);

Console.WriteLine("TErnary Operatory");
