
using System;

interface IPrintable
{
    void Print();
}

interface IBookable
{
    bool Book();
    bool Cancel();
}



abstract class Ticket : IPrintable, IBookable, ICloneable
{
    private static int counter = 0;

    public int TicketId { get; }
    public string MovieName { get; set; }
    public decimal Price { get; set; }
    public bool IsBooked { get; private set; }

    public decimal PriceAfterTax => Price * 1.14m;

    public Ticket(string movie, decimal price)
    {
        counter++;
        TicketId = counter;
        MovieName = movie;
        Price = price;
    }

    public bool Book()
    {
        if (IsBooked)
            return false;

        IsBooked = true;
        return true;
    }

    public bool Cancel()
    {
        if (!IsBooked)
            return false;

        IsBooked = false;
        return true;
    }

    public abstract void Print();

    public abstract object Clone();
}

class StandardTicket : Ticket
{
    public string SeatNumber;

    public StandardTicket(string movie, decimal price, string seat)
        : base(movie, price)
    {
        SeatNumber = seat;
    }

    public override void Print()
    {
        Console.WriteLine(
        $"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {SeatNumber} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        return new StandardTicket(MovieName, Price, SeatNumber);
    }
}


class VIPTicket : Ticket
{
    public bool LoungeAccess;
    public decimal ServiceFee = 50;

    public VIPTicket(string movie, decimal price, bool lounge)
        : base(movie, price)
    {
        LoungeAccess = lounge;
    }

    public override void Print()
    {
        Console.WriteLine(
        $"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {ServiceFee} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        return new VIPTicket(MovieName, Price, LoungeAccess);
    }
}

class IMAXTicket : Ticket
{
    public bool Is3D;

    public IMAXTicket(string movie, decimal price, bool is3D)
        : base(movie, price)
    {
        Is3D = is3D;
    }

    public override void Print()
    {
        Console.WriteLine(
        $"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {(Is3D ? "Yes" : "No")} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        return new IMAXTicket(MovieName, Price, Is3D);
    }
}

class Cinema
{
    private Ticket[] tickets = new Ticket[10];

    public void OpenCinema()
    {
        Console.WriteLine("=== Cinema Opened ===");
    }

    public void CloseCinema()
    {
        Console.WriteLine("=== Cinema Closed ===");
    }

    public void AddTicket(Ticket t)
    {
        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] == null)
            {
                tickets[i] = t;
                break;
            }
        }
    }

    public void PrintAllTickets()
    {
        Console.WriteLine("\n--- All Tickets ---");

        foreach (var t in tickets)
        {
            if (t != null)
                t.Print();
        }
    }

    public Ticket[] GetTickets()
    {
        return tickets;
    }
}

class BookingHelper
{
    public static void PrintAll(IPrintable[] items)
    {
        Console.WriteLine("\n--- BookingHelper.PrintAll ---");

        foreach (var item in items)
        {
            if (item != null)
                item.Print();
        }
    }
}


class Program
{
    static void Main()
    {
        Cinema cinema = new Cinema();
        cinema.OpenCinema();

        StandardTicket t1 = new StandardTicket("Inception", 80, "A5");
        VIPTicket t2 = new VIPTicket("Avengers", 200, true);
        IMAXTicket t3 = new IMAXTicket("Dune", 130, true);

        t1.Book();
        t2.Book();
        t3.Book();

        cinema.AddTicket(t1);
        cinema.AddTicket(t2);
        cinema.AddTicket(t3);

        cinema.PrintAllTickets();

        Console.WriteLine("\n--- Clone Test ---");

        VIPTicket clone = (VIPTicket)t2.Clone();
        clone.MovieName = "Interstellar";

        Console.Write("Original : ");
        t2.Print();

        Console.Write("Clone    : ");
        clone.Print();

        Console.WriteLine("\n--- After Cancellation ---");
        t1.Cancel();
        t1.Print();

        BookingHelper.PrintAll(cinema.GetTickets());

        cinema.CloseCinema();
    }
}