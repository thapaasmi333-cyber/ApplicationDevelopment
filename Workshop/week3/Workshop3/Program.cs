
using System;
using System.Data;
using System.Linq.Expressions;

class Program
{
    static void Main(string[] args)
    {
        // Creating object
        Operators op = new Operators();

        // Calling methods
        op.Add(10, 5);
        op.Subtract(10, 5);
        op.Multiply(10, 5);
        op.Divide(10, 5);

        op.OddEvenFinder(8);
        op.OddEvenFinder(7);


    //task 2 
    Console.WriteLine("\n--TAsk2---");
        NullOperations nullOp = new NullOperations();
    nullOp.PerformNullChecks();

    //task 3 
    Console.WriteLine("\n--TAsk3---");
    Console.Write("ENter ur age:");
    int age = Convert.ToInt32(Console.ReadLine());

    if (age>13)
        {
            Console.WriteLine("Kid");
        }else if (age<=19)
        {
            Console.WriteLine("Teen");

        }else
        {
            Console.WriteLine("Adult");
        }
    //task 4 
    Console.WriteLine("\n--TAsk4---");
    Console.Write("ENter a number (1-7):");
    int day= Convert.ToInt32(Console.ReadLine());

    switch(day)
        {
            case 1:
            Console.WriteLine("Sunday");
            break;

            case 2:
            Console.WriteLine("Monday");
            break;

            case 3:
            Console.WriteLine("Tuesday");
            break;

            case 4:
            Console.WriteLine("Wednesday");
            break;

            case 5: 
            Console.WriteLine("THursaday");
            break;

            case 6:
            Console.WriteLine("Friday");
            break;

            case 7:
            Console.WriteLine("Saturday");
            break;

            default:
            Console.WriteLine("Invalid day number");
            break;
        }

    //task 5
    Console.WriteLine("\n-----task5.1:for loop---");

    Console.Write("Enter a numbeer N: ");
    int n = Convert.ToInt32(Console.ReadLine());

    int sum = 0;
    for (int i =1; i <=n; i ++)
        {
            sum = sum +i;
        }
        Console.WriteLine("Sum = "+ sum);    

    //task 5
    Console.WriteLine("\n-----task5.2:while loop---");
    int number= 1;
    while (number <= 20)
        {
            if (number == 15)
            {
                break;
            }
            if (number % 4 ==0)
            {
                number++;
                continue;
            }
            Console.WriteLine(number);

            number++;
        }

    //task 5 
    Console.WriteLine("\n-----task5.3:for each loop---");
    int[] numbers = {10,20,30,40,50};
    int arraySum = 0;
    foreach (int item in numbers)
        {
            arraySum = arraySum + item;
        }
        Console.WriteLine("Array Sum = "+ arraySum);


    //task 6 
    Console.WriteLine("\n-----task6.1:try catch finally---");
        try
        {
            Console.Write("Enter a number: ");
            string? input = Console.ReadLine();
            int convertedNumber = Convert.ToInt32(input);

            Console.WriteLine("Number: "+ convertedNumber);
            
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid number format");

        }
        finally
        {
            Console.WriteLine("Program Executed");
        }

    //task 6
    Console.WriteLine("\n-----task6.2:password validation---");
    



}

 


        
    }
    

class Operators
{
    public void Add(int a, int b)
    {
        Console.WriteLine("Addition: " + (a + b));
    }

    public void Subtract(int a, int b)
    {
        Console.WriteLine("Subtraction: " + (a - b));
    }

    public void Multiply(int a, int b)
    {
        Console.WriteLine("Multiplication: " + (a * b));
    }

    public void Divide(int a, int b)
    {
        Console.WriteLine("Division: " + ((double)a / b));
    }

    public void OddEvenFinder(int number)
    {
        string result = (number % 2 == 0)
            ? "Even Number"
            : "Odd Number";

        Console.WriteLine(result);
    }


    
}

class NullOperations
{
    public void PerformNullChecks()
    {
        string? username = null;

        // 1. Ternary Operator
        string result = (username == null)
            ? "Username is not available"
            : username;

        Console.WriteLine(result);

        // 2. Null-Coalescing Operator (??)
        string displayName = username ?? "Username is not available";

        Console.WriteLine(displayName);

        // 3. Null-Coalescing Assignment Operator (??=)
        username ??= "Asmi";

        Console.WriteLine("Updated username: " + username);
    }
}

