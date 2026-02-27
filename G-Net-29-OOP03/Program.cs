#region Part 01

/*
Q1: Relationship Types
a) Composition
b) Association
c) Inheritance
d) Aggregation
e) Dependency
*/

/*
Q2:
a) protected: accessible in derived class (even different assembly) through inheritance only.
   not accessible from outside using object instance.
b) protected internal: same assembly OR derived classes anywhere.
   private protected: derived classes + same assembly only.
c) sealed class: cannot be inherited.
   sealed method: cannot be overridden further.
d) Yes, you can instantiate sealed class using new; sealed blocks inheritance not creation.
*/

#endregion

#region Part 02

// Sealed per requirement
public sealed class Projector
{
    public void Start() => Console.WriteLine("Projector started.");
    public void Stop() => Console.WriteLine("Projector stopped.");
}

public class Cinema
{
    public string CinemaName { get; set; }

    // Composition: created inside Cinema
    private readonly Projector projector = new Projector();

    private readonly Ticket[] tickets = new Ticket[20];

    public Cinema(string cinemaName)
    {
        CinemaName = cinemaName;
    }

    public void OpenCinema()
    {
        Console.WriteLine("========== Cinema Opened ==========");
        projector.Start();
    }

    public void CloseCinema()
    {
        Console.WriteLine("\n========== Cinema Closed ==========");
        projector.Stop();
    }

    public void AddTicket(Ticket t)
    {
        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] == null)
            {
                tickets[i] = t;
                return;
            }
        }
        Console.WriteLine("Cinema is full!");
    }

    public void PrintAllTickets()
    {
        Console.WriteLine("\n========== All Tickets ==========");
        foreach (var t in tickets)
        {
            if (t != null) Console.WriteLine(t);
        }

        Console.WriteLine("\n========== Statistics ==========");
        Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");
    }
}

// Base class
public class Ticket
{
    private static int counter = 0;

    public int TicketId { get; }
    public string MovieName { get; set; }

    private decimal price;
    public decimal Price
    {
        get => price;
        protected set
        {
            if (value <= 0) throw new ArgumentException("Price must be greater than 0");
            price = value;
        }
    }

    public decimal PriceAfterTax => Price * 1.14m;

    public Ticket(string movieName, decimal price)
    {
        MovieName = movieName;
        Price = price;
        TicketId = ++counter;
    }

    public static int GetTotalTickets() => counter;

    public override string ToString()
    {
        return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP";
    }
}

public class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }

    public StandardTicket(string movieName, decimal price, string seatNumber)
        : base(movieName, price)
    {
        SeatNumber = seatNumber;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Seat: {SeatNumber}";
    }
}

public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }
    public decimal ServiceFee { get; } = 50m;

    public VIPTicket(string movieName, decimal price, bool loungeAccess)
        : base(movieName, price + 50m) 
    {
        LoungeAccess = loungeAccess;
    }

    public override string ToString()
    {
        return base.ToString() +
               $" | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP";
    }
}

public class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    public IMAXTicket(string movieName, decimal price, bool is3D)
        : base(movieName, is3D ? price + 30m : price)
    {
        Is3D = is3D;
    }

    public override string ToString()
    {
        return base.ToString() + $" | IMAX 3D: {(Is3D ? "Yes" : "No")}";
    }
}

#endregion

#region Main (Assignment 03 Required Flow)
class Program
{
    static void Main()
    {
        Cinema cinema = new Cinema("Nile Cinema");
        cinema.OpenCinema();

        Ticket t1 = new StandardTicket("Inception", 120m, "A-5");
        Ticket t2 = new VIPTicket("Avengers", 200m, true);
        Ticket t3 = new IMAXTicket("Dune", 180m, false);

        cinema.AddTicket(t1);
        cinema.AddTicket(t2);
        cinema.AddTicket(t3);

        cinema.PrintAllTickets();
        cinema.CloseCinema();
    }
}
#endregion
