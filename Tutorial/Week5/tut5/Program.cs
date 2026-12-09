

public class Student

{

    private string studentId;

    private double marks;



    public string StudentId

    {

        get { return studentId; }          // read-only: no set

    }



    public double Marks

    {

        get { return marks; }

        private set

        {

            if (value < 0 || value > 100)

                throw new ArgumentException("Marks must be between 0 and 100.");

            marks = value;

        }

    }



    public Student(string studentId)

    {

        this.studentId = studentId;

    }



    public void AddMarks(double extra)

    {

        if (extra <= 0)

        {

            Console.WriteLine("Extra marks must be positive.");

            return;

        }

        if (marks + extra > 100)

        {

            Console.WriteLine("Cannot exceed 100. Marks unchanged.");

            return;

        }

        Marks = marks + extra;              // goes through the private setter

    }



    public void DeductMarks(double penalty)

    {

        if (penalty <= 0 || penalty > marks)

        {

            Console.WriteLine("Invalid penalty.");

            return;

        }

        Marks = marks - penalty;

    }

}


public class Thermostat

{

    public string Room { get; }                 // read-only auto-property

    public double Temperature { get; private set; } = 22;



    public Thermostat(string room) { Room = room; }



    public void SetTemperature(double target)

    {

        if (target < 16 || target > 30)

        {

            Console.WriteLine($"{target}°C is outside the safe range 16–30°C.");

            return;

        }

        Temperature = target;

        Console.WriteLine($"{Room} set to {Temperature}°C");

    }

}




public class LibraryBook

{

    public string Isbn { get; }

    public bool IsBorrowed { get; private set; }



    public LibraryBook(string isbn) { Isbn = isbn; }



    public void Borrow()

    {

        if (IsBorrowed) { Console.WriteLine("Already borrowed."); return; }

        IsBorrowed = true;

        Console.WriteLine($"Book {Isbn} borrowed.");

    }



    public void Return()

    {

        if (!IsBorrowed) { Console.WriteLine("Book was not borrowed."); return; }

        IsBorrowed = false;

        Console.WriteLine($"Book {Isbn} returned.");

    }

}


public class Employee

{

    public string Name { get; set; }

    public double BaseSalary { get; set; }



    public Employee(string name, double baseSalary)

    {

        Name = name;

        BaseSalary = baseSalary;

    }



    public void CheckIn()  => Console.WriteLine($"{Name} checked in at 9:00.");

    public void CheckOut() => Console.WriteLine($"{Name} checked out at 17:00.");



    public virtual void DisplayInfo()

    {

        Console.WriteLine($"Name: {Name}, Base salary: Rs. {BaseSalary}");

    }

}



public class Developer : Employee

{

    public string PrimaryLanguage { get; set; }      // unique field



    public Developer(string name, double salary, string language)

        : base(name, salary)

    {

        PrimaryLanguage = language;

    }



    public override void DisplayInfo()

    {

        base.DisplayInfo();                          // reuse parent output

        Console.WriteLine($"Primary language: {PrimaryLanguage}");

    }

}



public class Manager : Employee

{

    public int TeamSize { get; set; }                // unique field



    public Manager(string name, double salary, int teamSize)

        : base(name, salary)

    {

        TeamSize = teamSize;

    }



    public override void DisplayInfo()

    {

        base.DisplayInfo();

        Console.WriteLine($"Manages a team of {TeamSize}");

    }

}





public class Animal

{

    public string Name { get; }

    public Animal(string name)

    {

        Name = name;

        Console.WriteLine("Animal constructor ran");

    }

    public void Eat() => Console.WriteLine($"{Name} is eating.");

    public virtual void MakeSound() => Console.WriteLine("Some generic sound");

}



public class Dog : Animal

{

    public string Breed { get; }

    public Dog(string name, string breed) : base(name)

    {

        Breed = breed;

        Console.WriteLine("Dog constructor ran");

    }

    public override void MakeSound() => Console.WriteLine($"{Name} the {Breed} barks.");

}



// Program.cs

Dog d = new Dog("Tiger", "Tibetan Mastiff");

// Output: Animal constructor ran, then Dog constructor ran

d.Eat();

d.MakeSound();

```



### Common mistakes



- Forgetting `virtual` on the base method, then getting a warning that the child method *hides* it.

- Not calling `: base(...)` when the base class has no parameterless constructor. This is a compile error.

- Copying the base fields (`Name`, `Salary`) into the child again. The child already has them.

- Using inheritance for "has a" relationships. A Car *has an* Engine; it is not an Engine.



### Practice 2



Create a base class `Account` with `Owner` and `Balance` and a method `ShowSummary()`. Derive `SavingsAccount` (unique field `InterestRate`) and `CurrentAccount` (unique field `OverdraftLimit`). Override `ShowSummary()` in both and call `base.ShowSummary()` inside each override.



## 3. Polymorphism



Polymorphism means one name, many behaviours. C# has two kinds, and Task 3 tests both.



| Kind | Also called | Decided at | How | Example |

| --- | --- | --- | --- | --- |

| Method overloading | Compile-time (static) | Compile time | Same method name, different parameter list | `Add(int, int)` and `Add(double, double)` |

| Method overriding | Run-time (dynamic) | Run time | `virtual` in base, `override` in child | `Notification.Send()` behaves differently for Email and SMS |



### Example 3.1: Overloading with a calculator



The compiler chooses the method from the number and types of arguments. A different return type alone is **not** enough to overload.



```csharp

public class Calculator

{

    public int Add(int a, int b) => a + b;

    public int Add(int a, int b, int c) => a + b + c;

    public double Add(double a, double b) => a + b;

    public string Add(string a, string b) => a + " " + b;

}



// Program.cs

Calculator calc = new Calculator();

Console.WriteLine(calc.Add(2, 3));            // 5

Console.WriteLine(calc.Add(2, 3, 4));         // 9

Console.WriteLine(calc.Add(2.5, 3.1));        // 5.6

Console.WriteLine(calc.Add("Hello", "Pokhara")); // Hello Pokhara

```



A second quick overloading scenario students like: a `Logger` with `Log(string message)`, `Log(string message, int level)` and `Log(Exception ex)`.



### Example 3.2: Overriding with notifications



The real power of overriding appears when a **base-class reference** points to a child object. The method that runs depends on the actual object, not the variable type.



```csharp

public class Notification

{

    public string Recipient { get; set; }



    public virtual void Send(string message)

    {

        Console.WriteLine($"Notification to {Recipient}: {message}");

    }



    // Not virtual: no child can override it

    public void LogDelivery()

    {

        Console.WriteLine($"Delivery logged for {Recipient} at {DateTime.Now:HH:mm}");

    }

}



public class EmailNotification : Notification

{

    public override void Send(string message)

    {

        Console.WriteLine($"Email to {Recipient}: Subject: Alert | {message}");

    }

}



public class SmsNotification : Notification

{

    public override void Send(string message)

    {

        Console.WriteLine($"SMS to {Recipient}: {message.Substring(0, Math.Min(160, message.Length))}");

    }

}



public class InAppNotification : Notification

{

    // No override: it uses the base Send(). Overriding is optional.

}



// Program.cs

List<Notification> outbox = new List<Notification>

{

    new EmailNotification { Recipient = "ram@example.com" },

    new SmsNotification   { Recipient = "9800000000" },

    new InAppNotification { Recipient = "user_42" }

};



foreach (Notification n in outbox)

{

    n.Send("Your exam result is published.");   // each runs its own version

    n.LogDelivery();

}


public class Shape

{

    public virtual void Draw() => Console.WriteLine("Drawing a shape");

}



public class Circle : Shape

{

    public sealed override void Draw() => Console.WriteLine("Drawing a circle");

}







public class Parent { public virtual void Show() => Console.WriteLine("Parent"); }

public class ChildA : Parent { public override void Show() => Console.WriteLine("ChildA"); }

public class ChildB : Parent { public new void Show() => Console.WriteLine("ChildB"); }



Parent a = new ChildA();

Parent b = new ChildB();

a.Show();   // ChildA  (overriding follows the object)

b.Show();   // Parent  (hiding follows the variable type)








public abstract class PaymentGateway

{

    public string GatewayName { get; }



    protected PaymentGateway(string name) { GatewayName = name; }



    // What every gateway must do

    public abstract bool Connect();

    public abstract void Pay(double amount);



    // Shared behaviour, written once

    public void PrintReceipt(double amount)

    {

        Console.WriteLine($"Receipt: Rs. {amount} paid via {GatewayName}");

    }

}



public class EsewaGateway : PaymentGateway

{

    public EsewaGateway() : base("eSewa") { }



    public override bool Connect()

    {

        Console.WriteLine("Connecting to eSewa API...");

        return true;

    }



    public override void Pay(double amount)

    {

        Console.WriteLine($"eSewa: verifying wallet PIN and deducting Rs. {amount}");

    }

}



public class CardGateway : PaymentGateway

{

    public CardGateway() : base("Visa Card") { }



    public override bool Connect()

    {

        Console.WriteLine("Opening secure card session...");

        return true;

    }



    public override void Pay(double amount)

    {

        Console.WriteLine($"Card: sending OTP and charging Rs. {amount}");

    }

}


\

public abstract class StaffMember

{

    private string name;

    private double salary;



    public string Name

    {

        get { return name; }

        set

        {

            if (string.IsNullOrWhiteSpace(value))

                throw new ArgumentException("Name is required.");

            name = value;

        }

    }



    public double Salary

    {

        get { return salary; }

        set

        {

            if (value <= 0)

                throw new ArgumentException("Salary must be positive.");

            salary = value;

        }

    }



    protected StaffMember(string name, double salary)

    {

        Name = name;       // use properties so validation runs

        Salary = salary;

    }



    public abstract void ShowInfo();

}


public class Doctor : StaffMember

{

    public string Specialization { get; }



    public Doctor(string name, double salary, string specialization)

        : base(name, salary)

    {

        Specialization = specialization;

    }



    public void Diagnose(string patient)

    {

        Console.WriteLine($"  Dr. {Name} is diagnosing {patient}.");

    }



    public override void ShowInfo()

    {

        Console.WriteLine($"Doctor: {Name} | {Specialization} | Rs. {Salary}");

    }

}



public class Nurse : StaffMember

{

    public string Ward { get; }



    public Nurse(string name, double salary, string ward) : base(name, salary)

    {

        Ward = ward;

    }



    public void AdministerMedicine(string medicine)

    {

        Console.WriteLine($"  Nurse {Name} is giving {medicine} in {Ward} ward.");

    }



    public override void ShowInfo()

    {

        Console.WriteLine($"Nurse: {Name} | Ward: {Ward} | Rs. {Salary}");

    }

}


public class Hospital

{

    private List<StaffMember> staff = new List<StaffMember>();



    public void AddStaff(StaffMember member)

    {

        staff.Add(member);

        Console.WriteLine($"Added {member.Name}");

    }



    public void RemoveStaff(StaffMember member)

    {

        if (staff.Remove(member))

            Console.WriteLine($"Removed {member.Name}");

        else

            Console.WriteLine($"{member.Name} not found");

    }



    public void ShowAllStaffDetails()

    {

        foreach (StaffMember member in staff)

        {

            member.ShowInfo();                 // polymorphism: correct version runs



            // Downcasting to reach child-only methods

            if (member is Doctor doctor)

            {

                doctor.Diagnose("Patient #101");

            }

            else if (member is Nurse nurse)

            {

                nurse.AdministerMedicine("Paracetamol");

            }

        }

    }

}



// Program.cs

Hospital hospital = new Hospital();



Doctor d1 = new Doctor("Anita Gurung", 150000, "Cardiology");

Nurse n1  = new Nurse("Bikash Thapa", 55000, "ICU");

Doctor d2 = new Doctor("Ramesh KC", 140000, "Orthopedics");



hospital.AddStaff(d1);   // upcasting: Doctor stored as StaffMember

hospital.AddStaff(n1);

hospital.AddStaff(d2);



hospital.ShowAllStaffDetails();

hospital.RemoveStaff(d2);

hospital.ShowAllStaffDetails();








## 6. Extra practice scenarios and quick quiz



These scenarios are for fast finishers or homework. Each one needs all four pillars, in the same pattern as Task 5.



| Scenario | Abstract base | Derived classes and unique methods | Container class |

| --- | --- | --- | --- |

| Food delivery app | `MenuItem` (Name, Price, abstract `Describe()`) | `Pizza.ChooseCrust()`, `Momo.SelectFilling()` | `Order` with `AddItem`, `RemoveItem`, `PrintBill` |

| College library | `LibraryItem` (Title, Year, abstract `ShowDetails()`) | `Book.ReadChapter()`, `DVD.PlayTrailer()` | `Library` with `AddItem`, `RemoveItem`, `ListAll` |

| Hotel booking | `Room` (RoomNo, Rate, abstract `CalculateBill(int nights)`) | `DeluxeRoom.OrderRoomService()`, `SuiteRoom.BookSpa()` | `Hotel` with `AddRoom`, `RemoveRoom`, `ShowAllRooms` |

| Ride sharing | `Ride` (Driver, DistanceKm, abstract `Fare()`) | `BikeRide.ProvideHelmet()`, `CarRide.SetAC()` | `RideHistory` with totals |

| School@Web style system | `SchoolUser` (Id, Name, abstract `Dashboard()`) | `Student.SubmitAssignment()`, `Teacher.PublishResult()` | `School` with `Register`, `Remove`, `ShowAll` |



**Checklist for every scenario**



- [ ] Base fields are private with validated properties

- [ ] Base class is abstract with at least one abstract method

- [ ] Each child calls `: base(...)` and overrides the abstract method

- [ ] Each child has one method the other child does not have

- [ ] The container stores a `List<BaseType>`

- [ ] The display loop uses `is` pattern matching to call child-only methods

- [ ] `Program.cs` shows adding, removing and displaying



### Quick quiz (answers below)



1. Which access modifier lets a derived class use a member while hiding it from `Program.cs`?

2. Will `public int Area()` and `public double Area()` in the same class compile? Why?

3. Can you write `new Shape()` if `Shape` is abstract?

4. What happens if a child class does not override an abstract method?

5. A method in the base class has no `virtual` keyword. Can a child override it?

6. Where is `sealed` allowed on a method?

7. What does `m as Doctor` return when `m` holds a Nurse?

8. In `Parent p = new Child(); p.Show();`, which `Show()` runs if Child uses `override`? And if Child uses `new`?

9. Why should a setter assign to the field `balance` and not the property `Balance`?

10. Which pillar is shown by storing Laptops and Smartphones in one `List<ElectronicDevice>`?



**Answers:** 1) `protected`. 2) No; overloads must differ in parameters, not return type alone. 3) No; abstract classes cannot be instantiated. 4) Compile error, unless the child is also abstract. 5) No; only `virtual`, `abstract` or `override` methods can be overridden. 6) Only together with `override`. 7) `null`. 8) Child's version with `override`; Parent's version with `new`. 9) Assigning the property calls the setter again, causing infinite recursion. 10) Polymorphism (with inheritance and upcasting).



## 7. Simple final example: all four pillars in one program



This one short program shows encapsulation, inheritance, polymorphism and abstraction together. Paste it into `Program.cs` and run it with `dotnet run`.



```csharp

// ABSTRACTION: Animal is incomplete, so it cannot be created

public abstract class Animal

{

    // ENCAPSULATION: private field, safe public property

    private int age;



    public string Name { get; }



    public int Age

    {

        get { return age; }

        set

        {

            if (value < 0) Console.WriteLine("Age cannot be negative.");

            else age = value;

        }

    }



    public Animal(string name, int age)

    {

        Name = name;

        Age = age;

    }



    public abstract void MakeSound();        // every child must write this



    public void Sleep()                      // shared by all children

    {

        Console.WriteLine($"{Name} is sleeping.");

    }



    // POLYMORPHISM (overloading): same name, different parameters

    public void Eat() => Console.WriteLine($"{Name} is eating.");

    public void Eat(string food) => Console.WriteLine($"{Name} is eating {food}.");

}



// INHERITANCE: Dog and Cat reuse Name, Age, Sleep() and Eat()

public class Dog : Animal

{

    public Dog(string name, int age) : base(name, age) { }



    // POLYMORPHISM (overriding)

    public override void MakeSound() => Console.WriteLine($"{Name} says Woof!");



    public void Fetch() => Console.WriteLine($"{Name} fetches the ball.");

}



public class Cat : Animal

{

    public Cat(string name, int age) : base(name, age) { }



    public override void MakeSound() => Console.WriteLine($"{Name} says Meow!");



    public void Climb() => Console.WriteLine($"{Name} climbs the tree.");

}

```



```csharp

// Program.cs (top of the file, above the classes)

List<Animal> animals = new List<Animal>

{

    new Dog("Tommy", 3),

    new Cat("Kitty", 2)

};



foreach (Animal a in animals)

{

    a.MakeSound();          // overriding: each animal's own sound

    a.Eat();                // overloading: version 1

    a.Eat("rice");          // overloading: version 2

    a.Sleep();              // inherited from Animal



    // Downcasting to call child-only methods

    if (a is Dog d) d.Fetch();

    if (a is Cat c) c.Climb();

}



animals[0].Age = -5;        // encapsulation blocks bad data

// Animal x = new Animal("X", 1);   // error: Animal is abstract

```



**Output**



```

Tommy says Woof!

Tommy is eating.

Tommy is eating rice.

Tommy is sleeping.

Tommy fetches the ball.

Kitty says Meow!

Kitty is eating.

Kitty is eating rice.

Kitty is sleeping.

Kitty climbs the tree.

Age cannot be negative.

```



| Pillar | Where to point in the code |

| --- | --- |

| Encapsulation | Private `age` with a checked `Age` property |

| Inheritance | `Dog : Animal` and `Cat : Animal` reuse `Sleep()` and `Eat()` |

| Polymorphism | Two `Eat()` overloads; `MakeSound()` overridden in each child |

| Abstraction | `abstract class Animal` with `abstract void MakeSound()` |



## Instructor appendix: reference solutions for Tasks 1–5



These are compact model answers for the task review. Remove this section before sharing the tutorial with students.



### Task 1: BankAccount



The slide says Balance must not allow negative or zero values. Withdrawing the full balance would then be rejected, so the check below keeps at least Rs. 1. Mention this edge case in the review.



```csharp

public class BankAccount

{

    private string accountNumber;

    private double balance;



    public string AccountNumber { get { return accountNumber; } }



    public double Balance

    {

        get { return balance; }

        private set

        {

            if (value <= 0)

            {

                Console.WriteLine("Balance must stay above zero.");

                return;

            }

            balance = value;

        }

    }



    public BankAccount(string accountNumber, double openingBalance)

    {

        this.accountNumber = accountNumber;

        Balance = openingBalance;

    }



    public void Deposit(double amount)

    {

        if (amount <= 0) { Console.WriteLine("Deposit must be positive."); return; }

        Balance = balance + amount;

        Console.WriteLine($"Deposited {amount}");

    }



    public void Withdraw(double amount)

    {

        if (amount <= 0 || amount >= balance)

        {

            Console.WriteLine("Invalid withdrawal amount.");

            return;

        }

        Balance = balance - amount;

        Console.WriteLine($"Withdrew {amount}");

    }

}



// Program.cs

BankAccount acc = new BankAccount("ACC-1001", 5000);

Console.WriteLine($"Account: {acc.AccountNumber}");

acc.Deposit(2000);

acc.Withdraw(1500);

Console.WriteLine($"Remaining balance: {acc.Balance}");   // 5500

```



### Task 2: Vehicle, Car, Motorcycle



```csharp

public class Vehicle

{

    public string Brand { get; set; }

    public int Speed { get; set; }



    public Vehicle(string brand, int speed) { Brand = brand; Speed = speed; }



    public void Start() => Console.WriteLine($"{Brand} started.");

    public void Stop()  => Console.WriteLine($"{Brand} stopped.");

    public virtual void DisplayInfo() => Console.WriteLine($"Brand: {Brand}, Speed: {Speed} km/h");

}



public class Car : Vehicle

{

    public int Seats { get; set; }

    public Car(string brand, int speed, int seats) : base(brand, speed) { Seats = seats; }

    public override void DisplayInfo() { base.DisplayInfo(); Console.WriteLine($"Seats: {Seats}"); }

}



public class Motorcycle : Vehicle

{

    public bool HasCarrier { get; set; }

    public Motorcycle(string brand, int speed, bool hasCarrier) : base(brand, speed) { HasCarrier = hasCarrier; }

    public override void DisplayInfo() { base.DisplayInfo(); Console.WriteLine($"Has carrier: {HasCarrier}"); }

}



// Program.cs

Car car = new Car("Hyundai", 180, 5);

Motorcycle bike = new Motorcycle("Bajaj", 120, true);

car.Start();  car.DisplayInfo();  car.Stop();

bike.Start(); bike.DisplayInfo(); bike.Stop();

```



### Task 3a: Printer overloading



```csharp

public class Printer

{

    public void Print(string message) => Console.WriteLine(message);

    public void Print(int number) => Console.WriteLine($"Number: {number}");

    public void Print(string message, int count)

    {

        for (int i = 0; i < count; i++) Console.WriteLine(message);

    }

}



// Program.cs

Printer p = new Printer();

p.Print("Hello");

p.Print(42);

p.Print("Repeat", 3);

```



### Task 3b: Teacher overriding



`SalaryInfo()` is left non-virtual, which is the correct C# way to stop overriding. `sealed` would only be valid on an `override`.



```csharp

public class Teacher

{

    public string Name { get; set; }

    public virtual void Teaching() => Console.WriteLine("Teacher teaches in English");

    public void SalaryInfo() => Console.WriteLine($"{Name}'s salary is paid monthly.");

}



public class NepaliTeacher : Teacher

{

    public override void Teaching() => Console.WriteLine("Teacher teaches in Nepali");

}



public class EnglishTeacher : Teacher { }   // no override needed



// Program.cs

NepaliTeacher nt = new NepaliTeacher { Name = "Hari" };

EnglishTeacher et = new EnglishTeacher { Name = "Laura" };

nt.Teaching(); nt.SalaryInfo();

et.Teaching(); et.SalaryInfo();

```



### Task 4: Abstract Vehicle



```csharp

public abstract class Vehicle

{

    public abstract void StartEngine();

    public abstract void StopEngine();

    public void Display() => Console.WriteLine("This is a vehicle");

}



public class Car : Vehicle

{

    public override void StartEngine() => Console.WriteLine("Car engine started with key.");

    public override void StopEngine()  => Console.WriteLine("Car engine stopped.");

}



public class Bike : Vehicle

{

    public override void StartEngine() => Console.WriteLine("Bike engine started with self-start.");

    public override void StopEngine()  => Console.WriteLine("Bike engine stopped.");

}



// Program.cs

Vehicle[] vehicles = { new Car(), new Bike() };

foreach (Vehicle v in vehicles) { v.Display(); v.StartEngine(); v.StopEngine(); }

```



If students also keep Task 2's `Vehicle` in the same project, they need a different namespace or folder, otherwise the names clash.



### Task 5: ElectronicsStore



```csharp

public abstract class ElectronicDevice

{

    private string brand;

    private double price;



    public string Brand

    {

        get { return brand; }

        set { brand = string.IsNullOrWhiteSpace(value) ? "Unknown" : value; }

    }



    public double Price

    {

        get { return price; }

        set

        {

            if (value <= 0) throw new ArgumentException("Price must be positive.");

            price = value;

        }

    }



    protected ElectronicDevice(string brand, double price) { Brand = brand; Price = price; }



    public abstract void ShowInfo();

}



public class Laptop : ElectronicDevice

{

    public Laptop(string brand, double price) : base(brand, price) { }

    public void TurnOnBattery() => Console.WriteLine($"  {Brand} laptop battery turned on.");

    public override void ShowInfo() => Console.WriteLine($"Laptop | {Brand} | Rs. {Price}");

}



public class Smartphone : ElectronicDevice

{

    public Smartphone(string brand, double price) : base(brand, price) { }

    public void EnableCamera() => Console.WriteLine($"  {Brand} smartphone camera enabled.");

    public override void ShowInfo() => Console.WriteLine($"Smartphone | {Brand} | Rs. {Price}");

}



public class ElectronicsStore

{

    private List<ElectronicDevice> devices = new List<ElectronicDevice>();



    public void AddDevice(ElectronicDevice device) => devices.Add(device);



    public void RemoveDevice(ElectronicDevice device)

    {

        if (!devices.Remove(device)) Console.WriteLine("Device not found.");

    }



    public void ShowAllDeviceDetails()

    {

        foreach (ElectronicDevice d in devices)

        {

            d.ShowInfo();

            if (d is Laptop laptop) laptop.TurnOnBattery();

            else if (d is Smartphone phone) phone.EnableCamera();

        }

    }

}



// Program.cs

ElectronicsStore store = new ElectronicsStore();

Laptop dell = new Laptop("Dell", 95000);

Smartphone samsung = new Smartphone("Samsung", 65000);

store.AddDevice(dell);

store.AddDevice(samsung);

store.ShowAllDeviceDetails();

store.RemoveDevice(dell);

store.ShowAllDeviceDetails();

```