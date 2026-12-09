//tsk 1
Console.WriteLine("---task1---");

Student student1= new Student(); //tow obj
Student student2 = new Student();

student1.name = "Asmi";
student1.age = 21;
student1.course = "BIT";

student2.name = "Sudeshna";
student2.age = 22;
student2.course = "Information Technology";

Console.WriteLine("\nStudent1:");
Console.WriteLine("Name: " + student1.name);
Console.WriteLine("Age: " + student1.age);
Console.WriteLine("Course: " + student1.course);

Console.WriteLine("\nStudent2:");
Console.WriteLine("Name: " + student2.name);
Console.WriteLine("Age: " + student2.age);
Console.WriteLine("Course: " + student2.course);

Console.WriteLine("\nCollage: " + Student.collage);

//task 2

Console.WriteLine("\n---task2---");
Calculator calculator = new Calculator();

int sum  = calculator.Add(10, 5);
Console.WriteLine("Addition: " + sum);

int product = calculator.Multiply(5, 2);
Console.WriteLine("Multiplication: " + product);


int product2 = calculator.Multiply(5);
Console.WriteLine("Multiplication with default value:: " + product2);

//task 3 

Console.WriteLine("\n---task3---");
ParameterDemo demo = new ParameterDemo();

int number = 20;
demo.Increase(ref number); //pass by reference
Console.WriteLine("After Increase: " + number);

demo.GetFullName(out string fullName); //pass by output
Console.WriteLine("Full Name: " + fullName);

//params example 
int total = demo.SumAll(10,20,30,40);
Console.WriteLine("Total Sum: " + total);

//task 4 

Console.WriteLine("\n---task4---");
Player player1 = new Player(); //create obj using default constructor

Player player2 = new Player("Asmi", 8, 100); //create obj using parameterized constructor   

Console.WriteLine("\nPlayer1:");
Console.WriteLine("Name: " + player1.playerName);
Console.WriteLine("Level: " + player1.level);
Console.WriteLine("Health: " + player1.health);

Console.WriteLine("\nPlayer2:");
Console.WriteLine("Name: " + player2.playerName);
Console.WriteLine("Level: " + player2.level);
Console.WriteLine("Health: " + player2.health);

//task 5 
Console.WriteLine("\n---task5---");
Console.WriteLine("Enter a day:");
string day = Console.ReadLine() ??"";

DayType dayType;


if (day.Equals("Saturday", StringComparison.OrdinalIgnoreCase)||
day.Equals("Sunday", StringComparison.OrdinalIgnoreCase))
{
   dayType =DayType.Weekend;
}
else
{
    dayType = DayType.Weekday;
}
Console.WriteLine("Day Type: " + dayType);


class Student
{
    public string name; //instance field 
    public  int age;
    public string course;

    public static string collage = "Informatics College Pokhara"; //static field

}

class Calculator
{
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the Calculator!");
    }

    public int Add(int numOne, int numTwo)
    {
        return numOne + numTwo;
    }

    public int Multiply(int numOne, int numTwo = 1) //default value
    {
        return numOne * numTwo;
    }
}

class ParameterDemo
{
    public void Increase(ref int number) //pass by reference
    {
        number = number + 10;
    }

    public void GetFullName(out string fullName) //pass by output
    {
        fullName = "Asmi Thapa";
    }
    public int SumAll(params int[] numbers) //params example
    {
        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }
        return sum;
    }
}

class Player
{
    public string playerName="";
    public int level;
    public int health;

    public Player()
    {
        Console.WriteLine("Default constructor called.");
    }

    public Player(string name, int playerLevel, int playerHealth)
    {
        playerName = name;
        level = playerLevel;
        health = playerHealth;
    }
}
enum DayType
{
    Weekday,
    Weekend
}