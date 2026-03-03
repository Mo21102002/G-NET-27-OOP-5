//Part 01 : Theoretical Questions

#region Q1 :
//An interface defines a contract that a class must follow.It specifies what a class can do, not how it does it.

//Example:
//interface ILogger
//{
//    void Log(string message);
//}

// Why do we use interfaces instead of depending on concrete classes directly?

//Because we want to depend on abstractions, not implementations.

//Instead of writing:
//FileLogger logger = new FileLogger();

//We write:
//ILogger logger = new FileLogger();

//At Least Three Benefits of Using Interfaces

//Loose Coupling

//Interfaces reduce tight coupling between classes.

//Polymorphism

//Multiple classes can implement the same interface.

//class FileLogger : ILogger { }
//class DatabaseLogger : ILogger { }

//Multiple Inheritance of Behavior

//C# does not support multiple class inheritance.

//But a class can implement multiple interfaces:

//class SmartDevice : IPrinter, IScanner
#endregion

#region Q2:
//interface IEnglishSpeaker
//{
//    void Greet();
//}

//interface IArabicSpeaker
//{
//    void Greet();
//}

//class Translator : IEnglishSpeaker, IArabicSpeaker
//{
//    public void Greet()
//    {
//        Console.WriteLine("Hello / Ahlan");
//    }
//}

//Problem:
//Both interfaces define a method with the same name: Greet().

//using static System.Runtime.InteropServices.JavaScript.JSType;

//2️ What happens currently?

//The class has only one implementation for Greet().

//This works, but the problem is:

//Any interface calling Greet() will execute the same implementation.

//Example:

//IEnglishSpeaker english = new Translator();
//english.Greet();   // Output: Hello / Ahlan

//IArabicSpeaker arabic = new Translator();
//arabic.Greet();    // Output: Hello / Ahlan

//b.How to fix it?

//We can use Explicit Interface Implementation:

//class Translator : IEnglishSpeaker, IArabicSpeaker
//{
//    void IEnglishSpeaker.Greet()
//    {
//        Console.WriteLine("Hello");
//    }

//    void IArabicSpeaker.Greet()
//    {
//        Console.WriteLine("Ahlan");
//    }
//}

//c) Can you call Greet() directly on a Translator object?
//Translator translator = new Translator();
//translator.Greet();  // ❌ Compile-time error

//Why?

//Explicitly implemented interface methods are not accessible through the class.

//They can only be called through an interface reference.

//How to call each version:

//IEnglishSpeaker english = translator;
//english.Greet();   // Hello

//IArabicSpeaker arabic = translator;
//arabic.Greet();    // Ahlan
#endregion

#region Q3:
//1️ Shallow Copy

//Creates a new outer object, but copies references for all reference-type fields.

//Value types (like int, double, bool) are copied independently.

//Reference types (like objects, arrays, lists) are shared between the original and the copy.

//Example:
//class Address { public string City; }
//class Person
//{
//    public string Name;
//    public Address Address;
//}

//Person p1 = new Person { Name = "Ali", Address = new Address { City = "Cairo" } };
//Person p2 = (Person)p1.MemberwiseClone(); // shallow copy

//p2.Address.City = "Alexandria";
//Console.WriteLine(p1.Address.City); // Output: Alexandria 

//2️ Deep Copy:

//Creates a new outer object and new copies of all nested reference-type fields.

//Both value types and reference types are fully independent.

//Must be implemented manually (or via serialization) because .NET does not do deep copy automatically.


//Example:
//using System.Net;
//using System;
//Person p3 = new Person { Name = "Ali", Address = new Address { City = "Cairo" } };

//// Deep copy manually
//Person p4 = new Person
//{
//    Name = p3.Name,
//    Address = new Address { City = p3.Address.City }
//};

//p4.Address.City = "Alexandria";
//Console.WriteLine(p3.Address.City); // Output: Cairo 
//-------------------------------
//2.When to Use

//Shallow → object is immutable, no nested reference state, performance is critical

//Deep → objects must be isolated, modifications should not affect original

//-------------------------------

//4️ Risk of Using Shallow Copy with Reference Fields

//Both objects share the same internal reference objects.

//Modifying a nested object in one copy affects the other copy.

//Can lead to bugs, unexpected behavior, or data corruption if independent state is required

#endregion

#region Q4:
//class Department { public string Name; }
//class Employee
//{
//    public string Title;
//    public Department Dept;
//    public Employee ShallowCopy() => (Employee)this.MemberwiseClone();
//}

//var e1 = new Employee { Title = "Dev", Dept = new Department { Name = "IT" } };
//var e2 = e1.ShallowCopy();
//e2.Title = "QA";
//e2.Dept.Name = "Testing";

//Console.WriteLine($"{e1.Title} - {e1.Dept.Name}");
//Console.WriteLine($"{e2.Title} - {e2.Dept.Name}");

//Output:
//Dev - Testing
//QA - Testing

//Explanation — Why is this the output?

//1 ShallowCopy() uses MemberwiseClone()

//2️ What happens to each field?
// Title (string)

//Strings are immutable.

//3️ When this line runs:
//e2.Dept.Name = "Testing";

//You're modifying the shared Department object.

//4️ Final State in Memory
//e1.Title = "Dev"
//e2.Title = "QA"

#endregion

//Part 02 : Practical(Extending the Movie Ticket Booking System)


using System;
using System.Collections.Generic;

#region Interfaces

public interface IPrintable
{
    void Print();
}

public interface IBookable
{
    bool Book();
    bool Cancel();
    bool IsBooked { get; }
}

#endregion

#region Base Ticket

public abstract class Ticket : IPrintable, IBookable, ICloneable
{
    private static int counter = 1;

    public int TicketId { get; }
    public string MovieName { get; set; }
    public decimal Price { get; set; }

    public bool IsBooked { get; private set; }

    protected Ticket(string movieName, decimal price)
    {
        TicketId = counter++;
        MovieName = movieName;
        Price = price;
    }

    public virtual decimal CalculateTax()
    {
        return Price * 0.14m;
    }

    public virtual bool Book()
    {
        if (IsBooked) return false;
        IsBooked = true;
        return true;
    }

    public virtual bool Cancel()
    {
        if (!IsBooked) return false;
        IsBooked = false;
        return true;
    }

    public abstract void Print();

    public abstract object Clone(); // Deep Copy
}

#endregion

#region Standard Ticket

public class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }

    public StandardTicket(string movieName, decimal price, string seat)
        : base(movieName, price)
    {
        SeatNumber = seat;
    }

    public override void Print()
    {
        Console.WriteLine(
            $"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {SeatNumber} | " +
            $"Price: {Price} | After Tax: {Price + CalculateTax()} | Booked: {IsBooked}");
    }

    public override object Clone()
    {
        return new StandardTicket(MovieName, Price, SeatNumber);
    }
}

#endregion

#region VIP Ticket

public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }
    public decimal ExtraFee { get; set; }

    public VIPTicket(string movieName, decimal price, bool lounge, decimal fee)
        : base(movieName, price)
    {
        LoungeAccess = lounge;
        ExtraFee = fee;
    }

    public override decimal CalculateTax()
    {
        return (Price + ExtraFee) * 0.14m;
    }

    public override void Print()
    {
        Console.WriteLine(
            $"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {LoungeAccess} | Fee: {ExtraFee} | " +
            $"Price: {Price} | After Tax: {Price + ExtraFee + CalculateTax()} | Booked: {IsBooked}");
    }

    public override object Clone()
    {
        return new VIPTicket(MovieName, Price, LoungeAccess, ExtraFee);
    }
}

#endregion

#region IMAX Ticket

public class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    public IMAXTicket(string movieName, decimal price, bool is3D)
        : base(movieName, price)
    {
        Is3D = is3D;
    }

    public override void Print()
    {
        Console.WriteLine(
            $"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {Is3D} | " +
            $"Price: {Price} | After Tax: {Price + CalculateTax()} | Booked: {IsBooked}");
    }

    public override object Clone()
    {
        return new IMAXTicket(MovieName, Price, Is3D);
    }
}

#endregion

#region Cinema

public class Cinema : IPrintable
{
    private List<Ticket> tickets = new List<Ticket>();

    public void Open() => Console.WriteLine("=== Cinema Opened ===");

    public void Close() => Console.WriteLine("=== Cinema Closed ===");

    public void AddTicket(Ticket ticket)
    {
        tickets.Add(ticket);
    }

    public void Print()
    {
        Console.WriteLine("\n--- All Tickets ---");
        foreach (var ticket in tickets)
        {
            ticket.Print();
        }
    }

    public List<Ticket> GetTickets() => tickets;
}

#endregion

#region BookingHelper

public static class BookingHelper
{
    public static void PrintAll(IPrintable[] printables)
    {
        Console.WriteLine("\n--- BookingHelper.PrintAll ---");
        foreach (var item in printables)
        {
            item.Print();
        }
    }
}

#endregion

#region Main

class Program
{
    static void Main()
    {
        Cinema cinema = new Cinema();
        cinema.Open();

        // ===== Standard Ticket Input =====
        Console.WriteLine("\nEnter Standard Ticket Data:");
        Console.Write("Movie Name: ");
        string sName = Console.ReadLine();
        Console.Write("Price: ");
        decimal sPrice = decimal.Parse(Console.ReadLine());
        Console.Write("Seat Number: ");
        string seat = Console.ReadLine();

        var standard = new StandardTicket(sName, sPrice, seat);
        standard.Book();
        cinema.AddTicket(standard);

        // ===== VIP Ticket Input =====
        Console.WriteLine("\nEnter VIP Ticket Data:");
        Console.Write("Movie Name: ");
        string vName = Console.ReadLine();
        Console.Write("Price: ");
        decimal vPrice = decimal.Parse(Console.ReadLine());
        Console.Write("Lounge Access (true/false): ");
        bool lounge = bool.Parse(Console.ReadLine());
        Console.Write("Extra Fee: ");
        decimal fee = decimal.Parse(Console.ReadLine());

        var vip = new VIPTicket(vName, vPrice, lounge, fee);
        vip.Book();
        cinema.AddTicket(vip);

        // ===== IMAX Ticket Input =====
        Console.WriteLine("\nEnter IMAX Ticket Data:");
        Console.Write("Movie Name: ");
        string iName = Console.ReadLine();
        Console.Write("Price: ");
        decimal iPrice = decimal.Parse(Console.ReadLine());
        Console.Write("3D (true/false): ");
        bool is3D = bool.Parse(Console.ReadLine());

        var imax = new IMAXTicket(iName, iPrice, is3D);
        imax.Book();
        cinema.AddTicket(imax);

        // Print all
        cinema.Print();

        // ===== Clone VIP =====
        Console.WriteLine("\n--- Clone Test ---");
        var clonedVip = (VIPTicket)vip.Clone();
        Console.Write("Enter new Movie Name for cloned VIP: ");
        clonedVip.MovieName = Console.ReadLine();

        vip.Print();
        clonedVip.Print();

        // ===== Cancel one ticket =====
        Console.WriteLine("\n--- After Cancellation ---");
        standard.Cancel();
        standard.Print();

        // ===== BookingHelper =====
        BookingHelper.PrintAll(cinema.GetTickets().ToArray());

        cinema.Close();
    }
}

#endregion