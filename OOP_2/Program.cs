using OOP_2.Enum;
using OOP_2Properties;
using System.Drawing;

namespace OOP_2
{
    #region Demo
    #region encapsulation
    //Hiden internal details without it anyone can change data dirctly invalid dtat ,bugs,lost control
    //private decimal balance; // hidden data
    //private field + public method = Encapsulation in action
    //fields should be private:Prevents invalid state,forces rule-based changes,allows future modification
    //to type to access control 1- properties(most common use) ,2-Getter & Setter methods
    //Both achieve the same goal — but Properties are the C# way. We'll focus on Properties.
    //Getter&Setter
    //class Employee
    //{
    //    private int age;              // hidden field
    //    public int GetAge()           // getter method
    //    {
    //        return age;
    //    }
    //    public void SetAge(int value)  // setter method
    //    {
    //        if (value >= 18)            // validation rule
    //            age = value;
    //    }
    //}
    //Properties 
    //class Employee
    //{
    //    private int age;              // backing field (hidden)

    //    public int Age                // property (controlled gate)
    //    {
    //        get { return age; }          // read access
    //        set
    //        {
    //            if (value >= 18)          // validation rule
    //                age = value;
    //        }
    //    }
    //}
    //Expression-Bodied Property
    // Instead of this:
    //public int YearOfBirth
    //{
    //    get { return DateTime.Now.Year - Age; }
    //}

    //// You can write this:
    //public int YearOfBirth => DateTime.Now.Year - Age;
    //Shorthand for read-only computed properties — cleaner syntax with =>
    #endregion
    #region Indexer
    //indexer lets an object be accessed using array-like syntax ([]), just like lists or arrays.
    //Need indexer:Cleaner syntax than GetItem(),validate keys & handle missing values,Collections, caches, dictionaries
    //obj["key"];
    //obj["key"] = value;
    // Indexer = property with a parameter. Uses this[...] instead of a name
    //*Property = what it has | Method = what it does | Indexer = what it contains
    #endregion
    #region Static
    //static keyword means that a member belongs to the type itself, not to a specific object instance
    //Uses static :No object creation needed,single copy in memory,shared access all usage
    //Instance Member(each employee has their own Name) :Belongs to an object,each object has its own copy,access: obj.Name,lives as long as the object
    //Static Member(all employees share the same CompanyName) :Belongs to a class,one shared copy for all,access: Class.Name,lives as long as the app
    //Static constructor:don't need access modifier,runs once automatically,no parameters
    //static class:Cannot be instantiated,Cannot be inherited,Utility / helper pattern,entire class is static,all members must be static
    #endregion
    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            #region Q1_A
            //Field :Owner and Balance are public,any external code can directly modify them this breaks encasuplation 
            //No validation in Withdraw :can withdraw more than the balance,can withdraw negative amounts,the data is not protection 
            #endregion
            #region Q1_B
            //Fix the code 
            //Make fields private:
            //private string owner;
            //private double balance;
            //Use properties
            // Add validation logic inside methods
            #endregion
            #region Q1_C
            //Exposing public fields is bad because:It breaks encapsulation,anyone can modify code(no control over data changes),Business rules cannot be enforced
            #endregion
            #endregion
            #region Question 2
            #region Q2 Part1
            //Field:Direct data storage,no validation,breaks encapsulation
            //prperty:Controlled access,can validation,enforces encapsulation
            #endregion
            #region Part2
            //A property provides controlled access to a field it can contain logic in get or set

            #endregion
            #region Part3
            //Rectangle Rec=new Rectangle();
            //Rec.Width = 7;
            //Rec.Height = 8;
            //Console.WriteLine($"The Area = {Rec.Area}");
            #endregion
            #endregion
            #region Question 3
            #region A)
            //[int index]It is called an Indexer,It allows the class to behave like an array
            #endregion
            #region B)
            //It will throw IndexOutOfRangeException cuz array 5 size from 0 ->4
            //Add validation 
            //set
            //{
            //    if (index >= 0 && index < names.Length)
            //        names[index] = value;
            //}

            #endregion
            #region C)
            //Yes, a class can have multiple indexers they must differ by parameter type
            //public string this[int index] { ... }
            //public string this[string name]
            //        {
            //            get
            //         {
            // return names.FirstOrDefault(n => n == name);
            //          }
            //          }
            #endregion
            #endregion
            #region Question 4
            #region Part A)
            //Belongs to the class itself, not to any specific object.
            //Shared among all Order objects.
            //There is only one copy of TotalOrders in memory.
            //Every time a new Order is created, the same TotalOrders variable is incremented.
            //string Item(non-static)
            //Belongs to each object(instance).
            //Every Order object has its own Item value.
            //Stored separately for each object.
            #endregion
            #region B)
            //no, it cannot
            //Why?
            //Item is an instance field.
            //A static method does not belong to any object, so it doesn’t know which Item to use.
            #endregion
            #endregion
            #region Question5 Part 2
            //Cinema cinema = new Cinema();

            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"\nEnter data for Ticket {i + 1}");

            //    Console.Write("Movie Name: ");
            //    string name = Console.ReadLine();

            //    Console.Write("Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
            //    TicketType type = (TicketType)int.Parse(Console.ReadLine());

            //    Console.Write("Seat Row: ");
            //    int row = int.Parse(Console.ReadLine());

            //    Console.Write("Seat Number: ");
            //    int seatNumber = int.Parse(Console.ReadLine());

            //    Console.Write("Price: ");
            //    double price = double.Parse(Console.ReadLine());

            //    Ticket ticket = new Ticket(name, type, new SeatLocation(row, seatNumber), price);
            //    cinema.AddTicket(ticket);
            //}

            //Console.WriteLine("\n--- All Tickets ---");
            //for (int i = 0; i < 3; i++)
            //{
            //    Ticket t = cinema[i];
            //    if (t != null)
            //    {
            //        Console.WriteLine(
            //            $"ID: {t.TicketId} | {t.MovieName} | {t.Type} | {t.Seat} | Price: {t.Price} | After Tax: {t.PriceAfterTax:F2}");
            //    }
            //}

            //Console.Write("\nEnter movie name to search: ");
            //string searchName = Console.ReadLine();

            //Ticket found = cinema.GetMovieByName(searchName);

            //if (found != null)
            //    Console.WriteLine($"Found: {found.MovieName} | {found.Type} | {found.Seat} | Price: {found.Price}");
            //else
            //    Console.WriteLine("Movie not found.");

            //Console.WriteLine($"\nTotal Tickets Sold: {Ticket.GetTotalTicketsSold()}");

            //Console.WriteLine("\nBooking References:");
            //Console.WriteLine(BookingHelper.GenerateBookingReference());
            //Console.WriteLine(BookingHelper.GenerateBookingReference());

            //double discounted = BookingHelper.CalcGroupDiscount(5, 80);
            //Console.WriteLine($"\nGroup Discount (5 tickets x 80 EGP): {discounted} EGP");           
            #endregion


        }
    }
}
