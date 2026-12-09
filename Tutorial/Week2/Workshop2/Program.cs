using System;
using System.Collections.Generic;

public class Circle
{
    public const double PI = 3.14;

    public static double CalculateArea(double radius)
    {
        return PI * radius * radius;
    }

    public static double CalculatePerimeter(double radius)
    {
        return 2 * PI * radius;
    }
}

public class Program
{
    public static void Main()
    {
        // Task 1
        string userName = "Asmi";
        int luckyNumber = 7;

        Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}.");


        // Task 2
        Console.WriteLine($"PI = {Circle.PI}");

        double radius = 5;

        Console.WriteLine($"Area = {Circle.CalculateArea(radius)}");
        Console.WriteLine($"Perimeter = {Circle.CalculatePerimeter(radius)}");
    }
}