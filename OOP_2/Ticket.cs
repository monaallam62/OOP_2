using OOP_2.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_2
{
    #region Question 5 part2
    #region Struct

    public struct SeatLocation
    {
        public int Row { get; set; }
        public int SeatNumber { get; set; }

        public SeatLocation(int row, int seatNumber)
        {
            Row = row;
            SeatNumber = seatNumber;
        }

        public override string ToString()
        {
            return $"Row {Row} - Seat {SeatNumber}";
        }
    }

    #endregion

    #region Ticket Class

    public class Ticket
    {
        private static int ticketCounter = 0;

        private string movieName;
        private TicketType type;
        private SeatLocation seat;
        private double price;

        public int TicketId { get; }

        public string MovieName
        {
            get { return movieName; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    movieName = value;
            }
        }

        public TicketType Type
        {
            get { return type; }
            set { type = value; }
        }

        public SeatLocation Seat
        {
            get { return seat; }
            set { seat = value; }
        }

        public double Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public double PriceAfterTax
        {
            get { return price * 1.14; }
        }

        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            ticketCounter++;
            TicketId = ticketCounter;

            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }
    }

    #endregion


    #region Cinema Class

    public class Cinema
    {
        private Ticket[] tickets = new Ticket[20];

        public Ticket this[int index]
        {
            get
            {
                if (index >= 0 && index < tickets.Length)
                    return tickets[index];
                return null;
            }
            set
            {
                if (index >= 0 && index < tickets.Length)
                    tickets[index] = value;
            }
        }

        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }
            return false;
        }

        public Ticket GetMovieByName(string movieName)
        {
            foreach (var ticket in tickets)
            {
                if (ticket != null && ticket.MovieName == movieName)
                    return ticket;

            }
            return null;
        }
    }

    #endregion


    #region BookingHelper

    public static class BookingHelper
    {
        private static int bookingCounter = 0;

        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double total = numberOfTickets * pricePerTicket;

            if (numberOfTickets >= 5)
                return total * 0.9;

            return total;
        }

        public static string GenerateBookingReference()
        {
            bookingCounter++;
            return $"BK-{bookingCounter}";
        }
    }

    #endregion
    #endregion
}
