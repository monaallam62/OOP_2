using OOP_2.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_2
{
    #region Question 5 part2
    
    //public struct SeatLocation
    //{
    //    public int Row { get; set; }
    //    public int Column { get; set; }
    //    public SeatLocation(int row, int column)
    //    {
    //        Row = row;
    //        Column = column;
    //    }
    //    public override string ToString()
    //    {
    //        return $"Row: {Row}, Column: {Column}";
    //    }
    //}
    //public class Ticket
    //{
    //    private string movieName;
    //    private double price;
    //    private TicketType type;
    //    private SeatLocation seat;

    //    private static int ticketCounter = 0;

    //    public int TicketId { get; private set; }

    //    public Ticket(string movieName, double price, TicketType type, SeatLocation seat)
    //    {
    //        MovieName = movieName;
    //        Price = price;
    //        Type = type;
    //        Seat = seat;

    //        ticketCounter++;
    //        TicketId = ticketCounter;
    //    }

    //    public string MovieName
    //    {
    //        get { return movieName; }
    //        set
    //        {
    //            if (!string.IsNullOrEmpty(value))
    //                movieName = value;
    //        }
    //    }

    //    public double Price
    //    {
    //        get { return price; }
    //        set
    //        {
    //            if (value > 0)
    //                price = value;
    //        }
    //    }
    //    public TicketType Type
    //    {
    //        get { return type; }
    //        set { type = value; }
    //    }

    //    public SeatLocation Seat
    //    {
    //        get { return seat; }
    //        set { seat = value; }
    //    }

    //    public double PriceAfterTax
    //    {
    //        get
    //        {
    //            return price * 1.14;
    //        }
    //    }

    //    public static int GetTotalTicketsSold()
    //    {
    //        return ticketCounter;
    //    }
    //}
    #endregion
}
