// ==========================================
// S - SINGLE RESPONSIBILITY PRINCIPLE (SRP)
// One class should have one responsibility.
// ==========================================

class Student
{
    public void CalculateMarks()
    {
        Console.WriteLine("Calculating student marks...");
    }
}

class StudentDatabase
{
    public void SaveStudent()
    {
        Console.WriteLine("Saving student to database...");
    }
}

class StudentReport
{
    public void PrintReport()
    {
        Console.WriteLine("Printing student report...");
    }
}


// ==========================================
// O - OPEN/CLOSED PRINCIPLE (OCP)
// Open for extension, closed for modification.
// ==========================================

interface IPayment
{
    void Pay();
}

class UPI : IPayment
{
    public void Pay()
    {
        Console.WriteLine("Payment through UPI");
    }
}

class Card : IPayment
{
    public void Pay()
    {
        Console.WriteLine("Payment through Card");
    }
}


// ==========================================
// L - LISKOV SUBSTITUTION PRINCIPLE (LSP)
// Child classes should work correctly wherever
// the parent class is expected.
// ==========================================

class Bird
{
    public void Eat()
    {
        Console.WriteLine("Bird is eating");
    }
}

interface IFly
{
    void Fly();
}

class Sparrow : Bird, IFly
{
    public void Fly()
    {
        Console.WriteLine("Sparrow is flying");
    }
}

class Penguin : Bird
{
    public void Swim()
    {
        Console.WriteLine("Penguin is swimming");
    }
}


// ==========================================
// I - INTERFACE SEGREGATION PRINCIPLE (ISP)
// Do not force classes to implement methods
// they do not need.
// ==========================================

interface IPrint
{
    void Print();
}

interface IScan
{
    void Scan();
}

class SimplePrinter : IPrint
{
    public void Print()
    {
        Console.WriteLine("Printing document");
    }
}

class MultiFunctionPrinter : IPrint, IScan
{
    public void Print()
    {
        Console.WriteLine("Printing document");
    }

    public void Scan()
    {
        Console.WriteLine("Scanning document");
    }
}


// ==========================================
// D - DEPENDENCY INVERSION PRINCIPLE (DIP)
// Depend on interfaces, not concrete classes.
// ==========================================

interface IMessage
{
    void Send();
}

class Email : IMessage
{
    public void Send()
    {
        Console.WriteLine("Email sent successfully");
    }
}

class SMS : IMessage
{
    public void Send()
    {
        Console.WriteLine("SMS sent successfully");
    }
}

class Notification
{
    private IMessage message;

    // Constructor Injection:
    // Dependency is provided from outside.
    public Notification(IMessage message)
    {
        this.message = message;
    }

    public void Notify()
    {
        message.Send();
    }
}


// ==========================================
// MAIN PROGRAM
// ==========================================

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("========== SOLID PRINCIPLES ==========");


        // S - SINGLE RESPONSIBILITY
        Console.WriteLine("\n--- S: Single Responsibility ---");

        Student student = new Student();
        student.CalculateMarks();

        StudentDatabase database = new StudentDatabase();
        database.SaveStudent();

        StudentReport report = new StudentReport();
        report.PrintReport();


        // O - OPEN/CLOSED
        Console.WriteLine("\n--- O: Open/Closed ---");

        IPayment payment1 = new UPI();
        payment1.Pay();

        IPayment payment2 = new Card();
        payment2.Pay();


        // L - LISKOV SUBSTITUTION
        Console.WriteLine("\n--- L: Liskov Substitution ---");

        Bird sparrow = new Sparrow();
        sparrow.Eat();

        IFly flyingBird = new Sparrow();
        flyingBird.Fly();

        Bird penguin = new Penguin();
        penguin.Eat();

        Penguin p = new Penguin();
        p.Swim();


        // I - INTERFACE SEGREGATION
        Console.WriteLine("\n--- I: Interface Segregation ---");

        IPrint printer = new SimplePrinter();
        printer.Print();

        MultiFunctionPrinter mfp = new MultiFunctionPrinter();
        mfp.Print();
        mfp.Scan();


        // D - DEPENDENCY INVERSION
        Console.WriteLine("\n--- D: Dependency Inversion ---");

        Notification emailNotification =
            new Notification(new Email());

        emailNotification.Notify();

        Notification smsNotification =
            new Notification(new SMS());

        smsNotification.Notify();


        Console.WriteLine("\n========== PROGRAM COMPLETED ==========");

        Console.ReadLine();
    }
}
