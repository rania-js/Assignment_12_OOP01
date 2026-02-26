using Calculator;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Security.AccessControl;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

{
    
}
namespace CSharpAssignment
{
    #region Question 1: Class vs Struct
    //internal class square_class
    //{
    //    #region Attributes
    //    private double X { get; set; }
    //    #endregion

    //    #region Constructors
    //    public square_class(double x = 1.0)
    //    { X = x; }
    //    #endregion

    //    #region Methods
    //    public void set(double x)
    //    {
    //        X = x;
    //    }
    //    public double Area()
    //    {
    //        return X * X;
    //    }

    //    public double Perimeter()
    //    {
    //        return 4 * X;
    //    }
    //    #endregion

    //}
    //internal struct square_struct
    //{
    //    #region Attributes
    //    private double X;
    //    #endregion

    //    #region Constructors
    //    public square_struct(double x = 1.0)
    //    { X = x; }
    //    #endregion

    //    #region Methods

    //    public void set(double x)
    //    {
    //        X = x;
    //    }
    //    public double Area()
    //    {
    //        return X * X;
    //    }

    //    public double Perimeter()
    //    {
    //        return 4 * X;
    //    }
    //    #endregion
    //}
    #endregion
    #region Question 2: public vs private
    //internal class traingle
    //{
    //    #region Attributes
    //    public double A { get; set; }
    //    public double B { get; set; }
    //   public double C { get; set; }
    //    private double area ;
    //    #endregion
    //    #region Constructors
    //    public traingle(double a, double b, double c)
    //    {
    //        A = a;
    //        B = b;
    //        C = c;
    //    }
    //    #endregion
    //    #region Methods
    //    public double Area()
    //    {
    //        double s = (A + B + C) / 2;

    //        area = Math.Sqrt(s * (s - A) * (s - B) * (s - C));
    //        return area;
    //    }
    //    public double Perimeter()
    //    {
    //        return A + B + C;
    //    }
    //    #endregion
    //}
    #endregion
    #region Question 3: Ticket Booking System
    //#region Enum
    //enum TicketType
    //{
    //    Standard,
    //    VIP,
    //    IMAX
    //};
    //#endregion


    //#region  Struct
    //struct Seat
    //{
    //    public char Row;
    //    public int Number;

    //    public Seat(char row, int number)
    //    {
    //        Row = row;
    //        Number = number;
    //    }

    //    public override string ToString()
    //    {
    //        return $"{Row}{Number}";
    //    }
    //};
    //#endregion

    //#region Class
    //class Ticket
    //{
    //    #region Attributes
    //    public string MovieName;
    //    public TicketType Type;
    //    public Seat Seat;
    //    private double Price;
    //    #endregion
    //    #region Constructors
    //    public Ticket(string movieName, TicketType type, Seat seat, double price)
    //    {
    //        MovieName = movieName;
    //        Type = type;
    //        Seat = seat;
    //        Price = price;
    //    }

    //    public Ticket(string movieName)
    //        : this(movieName, TicketType.Standard, new Seat('A', 1), 50)
    //    {
    //    }
    //    #endregion

    //    #region Methods
    //    public double CalcTotal(double taxPercent)
    //    {
    //        return Price + (Price * taxPercent / 100);
    //    }

    //    public void ApplyDiscount(ref double discountAmount)
    //    {
    //        if (discountAmount > 0 && discountAmount <= Price)
    //        {
    //            Price -= discountAmount;
    //            discountAmount = 0;
    //        }
    //    }

    //    public void PrintTicket(double taxPercent)
    //    {
    //        Console.WriteLine("===== Ticket Info =====");
    //        Console.WriteLine($"Movie   : {MovieName}");
    //        Console.WriteLine($"Type    : {Type}");
    //        Console.WriteLine($"Seat    : {Seat}");
    //        Console.WriteLine($"Price   : {Price:F2}");
    //        Console.WriteLine($"Total ({taxPercent}% tax) : {CalcTotal(taxPercent):F2}");
    //    }

    //    #endregion
    //};


    //#endregion


    #endregion
    class Program
    {


        static void Main(string[] args)
        {



            #region Question 1
            //                         class                     :       stack
            //                         refrence type             :       value type
            //   Inheritance =>        supported                 :       Not Supported
            //Default Constructor=>    Provided if none defined  :       Always exists, cannot be removed
            //                         Can be null               :       cannot be null (unless nullable)

            //square_class square1 = new square_class();
            //Console.WriteLine($"Area square 1 : {square1.Area()}"); // // because the constructor default value x = 1.0 is used when no argument is passed.
            //square_struct square3 = new square_struct();
            //Console.WriteLine($"Area square 2 : {square3.Area()}\n");  // Output: Area square 2 : 0 because struct default constructor initializes X to 0.0 , not use parameterized constructor with default value.
            ///////////////////////////////////////////////////////////////////////////////

            // square_class square2 = square1; // square2 is a reference to the same object as square1
            // square2.set(2.0); // Modifying square3 also modifies square1 since they reference the same object
            // Console.WriteLine($"Area square 1 after modification: {square1.Area()} \t =>  Area square 2 after modification: {square2.Area()} \n"); // Output: Area square 1 after modification: 4.0
            // square_struct square4 = square3; // square4 is a copy of square3
            // square4.set(2.0); // Modifying square4 does not affect square2 since they are separate instances
            // Console.WriteLine($"Area square 3 after modification: {square3.Area()} \t =>  Area square 4 after modification: {square4.Area()}"); // Output: Area square 3 after modification: 0.0
            // /////////////////////////////////////////////////////////////////////////////////

            // //square_struct square5 = null; // Error: Cannot convert null to 'square_struct' because it is a non-nullable value type
            // square_struct? square5_nullable = null; // This is valid because square_struct? is a nullable value type and can be null

            // square_class square6 = null; // This is valid because square_class is a reference type and can be null
            #endregion

            #region Question 2 
            //private
            //Accessibility: The member is only accessible within the class or struct it is defined in. It cannot be accessed from outside the class.
            //Usage: Use for members that should only be accessible within the class, often for internal implementation details.

            // Public:
            // Accessibility: The member is accessible from anywhere in the application, both within the same assembly(project) and from other assemblies.
            //Usage: Use when you want to expose a class or method to other code.

            //traingle t1 = new traingle(3, 4, 5);
            // t1.A= 6; // This is valid because A is a public property and can be accessed from outside the class.
            // Console.WriteLine($"Area of triangle t1: {t1.Area()}"); 
            // t1.area = 10; // This is invalid because area is a private field and cannot be accessed from outside the class. It will result in a compile-time error.
            #endregion

            #region Question 3
            //Click Create a new project.
            //Choose Class Library(.NET).
            //use the namespace "Calculator" for the project and Classes in your library must be public
            //Console.WriteLine("Question 3: Using the Calculator Class Library\n");
            //Calc calc = new Calc();
            //Console.WriteLine($"Addition: 5 + 3 = {calc.Add(5, 3)}");
            //Console.WriteLine($"Subtraction: 5 - 3 = {calc.Subtract(5, 3)}");


            #endregion

            #region Question 4
            //A Class Library is a separate project that contains reusable classes, 
            //but has no Main method and cannot run on its own.
            //It compiles into a .dll file(Dynamic Link Library).
            // Use a Class Library :
            //Reusability  —> write once, use in many projects
            //Organization —> Separate concerns into different assemblies
            //Teamwork     —> different developers work on different libraries
            //Maintenance  —> fix a bug once, all projects benefit

            #endregion

            #region Question 5
            //Console.Write("Enter Movie Name: ");
            //string movie = Console.ReadLine()!;

            //Console.Write("Enter Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ): ");
            //TicketType type = (TicketType)int.Parse(Console.ReadLine()!);

            //Console.Write("Enter Seat Row (A, B, C...): ");
            //char row = char.Parse(Console.ReadLine()!);

            //Console.Write("Enter Seat Number: ");
            //int number = int.Parse(Console.ReadLine()!);

            //Console.Write("Enter Price: ");
            //double price = double.Parse(Console.ReadLine()!);

            //Console.Write("Enter Discount Amount: ");
            //double discount = double.Parse(Console.ReadLine()!);

            //Seat seat = new Seat(row, number);
            //Ticket ticket = new Ticket(movie, type, seat, price);

            //ticket.PrintTicket(14);

            //Console.WriteLine("===== After Discount =====");
            //double before = discount;
            //ticket.ApplyDiscount(ref discount);

            //Console.WriteLine($"Discount Before : {before:F2}");
            //Console.WriteLine($"Discount After  : {discount:F2}");

            //ticket.PrintTicket(14);
            #endregion
        }
    }
}

       



    