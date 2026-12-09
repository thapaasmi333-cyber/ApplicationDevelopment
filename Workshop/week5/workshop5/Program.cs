BankAccount account = new BankAccount("Asmi Thapa", 1000);
Console.WriteLine("-----Task 1------");

Console.WriteLine("Account Number:"+ account.AccountNumber);

account.Deposit(2000);
account.Withdraw(500);


Console.WriteLine("Remaining Balance: " + account.Balance);

Console.WriteLine("-----Task 2------");

Car car = new Car ("Toyota", 180, 5);
Motorcycle motorcycle = new Motorcycle("Yamaha", 120, "Petrol");

car.Start();
car.DisplayInfo();
car.Stop();

Console.WriteLine();

motorcycle.Start();
motorcycle.DisplayInfo();
motorcycle.Stop();

Console.WriteLine("-----task 3------");
Printer printer = new Printer();
printer.Print("Hello, World!");
printer.Print(100);
printer.Print("Welcome",1);

Teacher teacher1 = new AsmiTeacher();
Teacher teacher2 = new EmeldaTeacher();

teacher1.Name = "Asmi Thapa";
teacher1.Teaching();
teacher1.SalaryInfo();


teacher2.Name = "Emelda Teacher";
teacher2.Teaching();
teacher2.SalaryInfo();

Console.WriteLine("-----Task 4------");


class BankAccount
{
    private string accountNumber;
    private double balance;
    public string AccountNumber
    {
        get { return accountNumber; }
    }
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
            {
                balance = value;
            }
        }
    }
    public BankAccount(string accountNumber, double balance)
    {
        this.accountNumber = accountNumber;
        Balance = balance;
    }
    public void Deposit (double amount)
    {
        if (amount > 0)
        {
            Balance = balance + amount;
        }
    }
    public void Withdraw(double amount)
    {
        if (amount > 0 && amount < balance)
        {
            Balance = balance - amount;
        }
    }
}
class Vehicle
{
    public string Brand { get; set; }
    public int Speed { get; set; }

    public Vehicle(string brand, int speed)
    {
        Brand = brand;
        Speed = speed;
    }
    public void Start()
    {
        Console.WriteLine(Brand+ " is starting.");
    }
    public void Stop()
    {
        Console.WriteLine(Brand + "is stopping.");
    }
    public virtual void DisplayInfo()
    {
        Console.WriteLine("Brand: " + Brand);
        Console.WriteLine("Speed: " + Speed + " km/h");
    }
}
class Car : Vehicle
{
    public int Seats;
    public Car (string brand, int speed, int seats): base(brand, speed){
        Seats = seats;
    }
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("Seats: " + Seats);
    }
}
class Motorcycle: Vehicle
{
    public string EngineType;
    public Motorcycle(string brand, int speed, string engineType) : base(brand, speed)
    {
        EngineType = engineType;
    }
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("Engine Type: " + EngineType);
    }
}

class Printer
{
    public void Print(string message)
    {
        Console.WriteLine(message);
    }
    public void Print(int number)
    {
        Console.WriteLine(number);
    }
    public void Print(string message, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(message);
        }
    }
}
class Teacher
{
    public string Name {get; set;}

    public virtual void Teaching()
    {
        Console.WriteLine("Emelda teaches in English");
    }
    public void SalaryInfo()
    {
        Console.WriteLine("Teacher salary information");
    }
}
class AsmiTeacher : Teacher
{
    public override void Teaching()
    {
        Console.WriteLine("Asmi teaches in Nepali");
    }
}
class EmeldaTeacher : Teacher
{

}
