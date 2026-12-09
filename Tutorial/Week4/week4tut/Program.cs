// =====================================================================
// WEEK 4 TUTORIAL : Class, Object, Method, Constructor, Enum, Record, Debugging
// =====================================================================

public class Week4Tutorial
{
    public static void Main(string[] args)
    {
        ClassAndObject();
        MethodsAndReturnTypes();
        ParameterTypes();
        Constructors();
        EnumExample();
        RecordExample();
        DebuggingExample();
    }

    // =================================================================
    // 1. CLASS, OBJECT & FIELDS
    // =================================================================
    //
    // CLASS
    // - A class is a blueprint (template).
    // - It keeps data (fields) and actions (methods) together.
    // - Example: "Mobile" is a class. It describes what every mobile has.
    //
    // OBJECT
    // - An object is a real thing made from the class.
    // - One class can make many objects.
    // - We use the "new" keyword:
    // Mobile mobile1 = new Mobile();
    //
    // FIELDS
    // - A field is a variable written inside a class.
    //
    // Instance field -> every object has its OWN copy.
    // Use object name: mobile1.brand
    //
    // Static field -> only ONE copy, SHARED by all objects.
    // Use class name: Mobile.shopName
    //
    // QUESTION
    // Create a class Mobile with 3 instance fields (brand, model, price)
    // and 1 static field (shopName). Create two objects, give them
    // different values and print everything.
    // =================================================================

    static void ClassAndObject()
    {
        Console.WriteLine("===== 1. Class, Object & Fields =====");

        Car car1 = new Car();
        car1.brand = "Toyota";
        car1.model = "Corolla";
        car1.price = 4500000;

        Car car2 = new Car();
        car2.brand = "Hyundai";
        car2.model = "Creta";
        car2.price = 5556000;

        Car car3 = new Car();
        car3.brand = "Suzuki";
        car3.model = "Swift";
        car3.price = 3899000;

        Console.WriteLine("Compare car: " + (car2==car3));

        Console.WriteLine($"Shop: {Car.shopName}");
        Console.WriteLine($"Car 1: {car1.brand}, {car1.model}, Rs. {car1.price}");
        Console.WriteLine($"Car 2: {car2.brand}, {car2.model}, Rs. {car2.price}");
        Console.WriteLine();
    }

    // =================================================================
    // 2. METHODS & RETURN TYPES
    // =================================================================
    //
    // METHOD
    // - A method is a block of code that does one job.
    // - We write it once and can call (use) it many times.
    //
    // Syntax:
    // public returnType MethodName(parameters)
    // {
    // code
    // }
    //
    // RETURN TYPE
    // - void -> method gives nothing back. It just does something (like print).
    // - int / double / string -> method MUST give back a value using "return".
    //
    // OPTIONAL PARAMETER
    // - A parameter with a default value: int width = 5
    // - If we do not pass it, the default value is used.
    // - Optional parameters must come at the END.
    //
    // NAMED PARAMETER
    // - Pass values using the parameter name: Area(width: 2, length: 8)
    // - Order does not matter.
    //
    // QUESTION
    // Create a class Shapes with:
    // - void PrintTitle() -> prints "Welcome to Shape Calculator"
    // - int Subtract(int num1, int num2) -> returns num1 - num2
    // - int Area(int length, int width = 5) -> returns length * width
    // Create an object and call all methods.
    // =================================================================

    static void MethodsAndReturnTypes()
    {
        Console.WriteLine("===== 2. Methods & Return Types =====");

        Shapes shapes = new Shapes();

        shapes.PrintTitle();
        int difference = shapes.Subtract(10, 4);
        Console.WriteLine($"Subtract: {difference}");

        Console.WriteLine($"Area(4): {shapes.Area(4)}");
        Console.WriteLine($"Area(4, 3): {shapes.Area(4, 3)}");
        Console.WriteLine($"Area(width: 2, length: 8): {shapes.Area(width: 2, length: 8)}");
        Console.WriteLine();
    }

    // =================================================================
    // 3. PARAMETER TYPES (value, ref, out, params)
    // =================================================================
    //
    // VALUE (normal, no keyword)
    // - A COPY is sent to the method.
    // - Original variable does NOT change.
    //
    // ref
    // - The ORIGINAL variable is sent.
    // - Original variable DOES change.
    // - Variable must have a value before sending.
    // - Write "ref" in the method AND when calling.
    //
    // out
    // - Used to get a value OUT of a method.
    // - Variable does not need a value before sending.
    // - Method MUST give it a value.
    //
    // params
    // - Lets us send ANY number of values.
    // - Must be the LAST parameter.
    //
    // QUESTION
    // Create a class ParameterPractice with:
    // - AddFiveByValue(int number)
    // - AddFiveByRef(ref int number)
    // - GetCollegeName(out string collegeName)
    // - Total(params int[] numbers) -> returns the sum
    // Call them and see which one changes the original value.
    // =================================================================

    static void ParameterTypes()
    {
        Console.WriteLine("===== 3. Parameter Types =====");

        ParameterPractice practice = new ParameterPractice();

        int score = 10;
        Console.WriteLine($"Start: {score}");

        practice.AddFiveByValue(score);
        Console.WriteLine($"After value: {score}");

        practice.AddFiveByRef(ref score);
        Console.WriteLine($"After ref: {score}");

        practice.GetCollegeName(out string college, out string university);
        Console.WriteLine($"College: {college}");
        Console.WriteLine($"University: {university}");

        Console.WriteLine($"Total of 10, 20: {practice.Total(10, 20)}");
        Console.WriteLine($"Total of 5, 10, 15, 20: {practice.Total(5, 10, 15, 20)}");
        Console.WriteLine();
    }

    // =================================================================
    // 4. CONSTRUCTORS
    // =================================================================
    //
    // CONSTRUCTOR
    // - A special method that runs AUTOMATICALLY when we use "new".
    // - Used to give starting values to an object.
    //
    // RULES
    // - Same name as the class.
    // - No return type (not even void).
    //
    // TYPES
    // Default constructor -> no parameters: Laptop()
    // Parameterized constructor -> takes values: Laptop(string brand, int ram)
    //
    // NOTE
    // - "this.brand" = field of the class, "brand" = parameter.
    // - If no value is given, int = 0 and string = empty (null).
    //
    // QUESTION
    // Create a class Laptop with fields brand and ram.
    // - Default constructor prints "Default constructor called".
    // - Parameterized constructor sets brand and ram.
    // Create one object with each constructor and print their values.
    // =================================================================

    static void Constructors()
    {
        Console.WriteLine("===== 4. Constructors =====");

        Laptop laptop1 = new Laptop();
        Laptop laptop2 = new Laptop("Dell", 16);
        Laptop laptop3 = new Laptop("Apple", 16, 512);

        Console.WriteLine($"Laptop 1: {laptop1.brand}, {laptop1.ram} GB");
        Console.WriteLine($"Laptop 2: {laptop2.brand}, {laptop2.ram} GB");
        Console.WriteLine();
    }

    // =================================================================
    // 5. ENUM
    // =================================================================
    //
    // ENUM
    // - A list of fixed named values.
    // enum Result { Pass, Fail }
    // - Behind the scenes: Pass = 0, Fail = 1.
    // - Makes code easy to read: Result.Pass is clearer than 0.
    // - Used for fixed choices: days, status, colours, user roles.
    //
    // QUESTION
    // Create an enum Result with Pass and Fail.
    // Ask the user for marks. If marks >= 40 print Pass, else Fail.
    // =================================================================

    static void EnumExample()
    {
        Console.WriteLine("===== 5. Enum =====");

        Console.Write("Enter your marks: ");
        int marks = Convert.ToInt32(Console.ReadLine());

        Result result;

        if (marks >= 40)
        {
            result = Result.Pass;
        }
        else
        {
            result = Result.Fail;
        }

        Console.WriteLine($"Result: {result}");
        Console.WriteLine();
    }

    // =================================================================
    // 6. RECORD
    // =================================================================
    //
    // WHAT IS A RECORD?
    // - A record is a special type used to store related data together.
    // - It is similar to a class, but records are mainly made for
    // STORING DATA and COMPARING objects by their VALUES.
    // - Examples: Student, Product, Employee, Customer information.
    //
    // SIMPLE RECORD (one line)
    // public record Student(string Name, int Age);
    // - "record Student" creates a record named Student.
    // - Name and Age become properties.
    // - new Student("Ram", 20) creates a new Student object.
    // - We read values using s1.Name and s1.Age.
    // - This one-line record is immutable (values cannot be changed).
    // - Printing a record shows all its values automatically.
    //
    // RECORD USING OBJECT INITIALIZER
    // - We can also write properties inside { } like a class:
    // public record StudentInfo
    // {
    // public string Name { get; set; }
    // public int Age { get; set; }
    // }
    // StudentInfo s1 = new StudentInfo { Name = "Ram", Age = 20 };
    //
    // CLASS vs RECORD (most important difference: comparing objects)
    // - Class : s1 == s2 -> False, even if values are the same.
    // Both are separate objects at different places (references)
    // in memory.
    // - Record : s1 == s2 -> True, because records compare VALUES.
    //
    // "with"
    // - We cannot change a record directly.
    // - "with" makes a COPY with some values changed:
    // Movie movie2 = movie1 with { Title = "New" };
    //
    // DECONSTRUCT
    // - Break a record into separate variables:
    // var (title, year) = movie2;
    //
    // QUESTION
    // Create a record Movie(string Title, int Year).
    // Make movie1, then make movie2 using "with" and change the Title.
    // Print movie1, then deconstruct movie2 and print its values.
    // =================================================================

    static void RecordExample()
    {
        Console.WriteLine("===== 6. Record =====");

        // Simple record
        Student s1 = new Student("Ram", 20);
        Console.WriteLine(s1.Name); // Ram
        Console.WriteLine(s1.Age); // 20

        // Record using object initializer
        StudentInfo info = new StudentInfo
        {
            Name = "Ram",
            Age = 20
        };
        Console.WriteLine(info.Name); // Ram
        Console.WriteLine(info.Age); // 20

        // Class vs Record comparison
        StudentClass c1 = new StudentClass { Name = "Ram", Age = 20 };
        StudentClass c2 = new StudentClass { Name = "Ram", Age = 20 };
        Console.WriteLine($"Class c1 == c2: {c1 == c2}"); // False

        Student r1 = new Student("Ram", 20);
        Student r2 = new Student("Ram", 20);
        Console.WriteLine($"Record r1 == r2: {r1 == r2}"); // True

        // "with" and deconstruct
        Movie movie1 = new Movie("Kabaddi", 2014);
        Movie movie2 = movie1 with { Title = "Kabaddi Kabaddi", Year = 2015 };

        Console.WriteLine(movie1);

        var (title, year) = movie2; //deconstruct
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Year: {year}");
        Console.WriteLine();
    }

    // =================================================================
    // 7. DEBUGGING
    // =================================================================
    //
    // DEBUGGING
    // - Finding and fixing mistakes (bugs) in our code.
    //
    // HOW TO DEBUG IN VS / VS CODE
    // - Breakpoint : click on the left side of a line (red dot).
    // The program will stop there.
    // - F5 : start debugging.
    // - F10 : go to the next line.
    // - Hover on a variable or check the Locals / Watch window
    // to see its value.
    //
    // int.TryParse
    // - Converts text to a number without crashing.
    // - Returns true if it worked, false if not.
    //
    // QUESTION
    // Ask the user for 3 subject marks.
    // Calculate: double average = (sub1 + sub2 + sub3) / 3;
    // Put a breakpoint on the average line and check the value.
    // Try 70, 80, 85. Answer should be 78.33 but we get 78. Why?
    //
    // ANSWER
    // - All values are int, so int / int removes the decimal part.
    // - 235 / 3 = 78 (not 78.33)
    // - FIX: divide by 3.0 instead of 3.
    // =================================================================

    static void DebuggingExample()
    {
        Console.WriteLine("===== 7. Debugging =====");

        Console.Write("Enter marks 1: ");
        int.TryParse(Console.ReadLine(), out int sub1);

        Console.Write("Enter marks 2: ");
        int.TryParse(Console.ReadLine(), out int sub2);

        Console.Write("Enter marks 3: ");
        int.TryParse(Console.ReadLine(), out int sub3);

        double wrongAverage = (sub1 + sub2 + sub3) / 3;
        Console.WriteLine($"Wrong average: {wrongAverage}");

        double correctAverage = (sub1 + sub2 + sub3) / 3.0;
        Console.WriteLine($"Correct average: {correctAverage:F2}");
        Console.WriteLine();
    }
}

// =====================================================================
// CLASSES, ENUM AND RECORD USED ABOVE
// =====================================================================

public class Car
{
    public string brand = "";
    public string model = "";
    public double price;

    public static string shopName = "Sabbai ko Car Store";
}

public class Shapes
{
    public void PrintTitle()
    {
        Console.WriteLine("Welcome to Shape Calculator");
    }

    public int Subtract(int num1, int num2)
    {
        return num1 - num2;
    }

    public int Area(int length, int width = 5)
    {
        return length * width;
    }
}

public class ParameterPractice
{
    public void AddFiveByValue(int number)
    {
        number = number + 5;
    }

    public void AddFiveByRef(ref int number)
    {
        number = number + 5;
    }

    public void GetCollegeName(out string collegeName, out string university)
    {
        collegeName = "Informatics College Pokhara";
        university = "London Metropolitan";
    }

    public int Total(params int[] numbers)
    {
        int sum = 0;

        foreach (int number in numbers)
        {
            sum = sum + number;
        }

        return sum;
    }
}

public class Laptop
{
    public string? brand;
    public int ram;
    public int storage;

    public Laptop()
    {
        Console.WriteLine("Default constructor called");
    }

    public Laptop(string brand, int ram)
    {
        this.brand = brand;
        this.ram = ram;
    }
    public Laptop(string brand, int ram, int storage)
    {
        this.brand = brand;
        this.ram = ram;
        this.storage = storage;
    }
}

public enum Result
{
    Pass,
    Fail
}

public record Movie(string Title, int Year);

public record Student(string Name, int Age);

public record StudentInfo
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
}

public class StudentClass
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
}
// https://securetext.cloud/dotnet