#region Part 01

/*
Q1:
a) Composition
b) Association
c) Inheritance
d) Aggregation
e) Dependency
*/

/*
Q2:
a) Yes through inheritance only, not through object instance.
b) protected internal: same assembly OR derived classes.
   private protected: same assembly + derived classes only.
c) sealed class: cannot be inherited.
   sealed method: cannot be overridden.
d) Yes, sealed class can be instantiated using new.
*/

#endregion


#region Part 02

#region Base Class: Ticket
public class Ticket
{
    private static int counter = 0;

    public string MovieName { get; set; }

    private decimal price;
    public int TicketId { get; }

    public decimal Price
    {
        get => price;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Price must be greater than 0");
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

    public static int GetTotalTickets()
    {
        return counter;
    }

    public override string ToString()
    {
        return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP";
    }
}
#endregion

#region Child Classes
public class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }

    public StandardTicket(string movieName, decimal price, string seat)
        : base(movieName, price)
    {
        SeatNumber = seat;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Seat: {SeatNumber}";
    }
}

public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }
    public decimal ServiceFee { get; } = 50;

    public VIPTicket(string movieName, decimal price, bool lounge)
        : base(movieName, price + 50)
    {
        LoungeAccess = lounge;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP";
    }
}

public class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    public IMAXTicket(string movieName, decimal price, bool is3D)
        : base(movieName, is3D ? price + 30 : price)
    {
        Is3D = is3D;
    }

    public override string ToString()
    {
        return base.ToString() + $" | IMAX 3D: {(Is3D ? "Yes" : "No")}";
    }
}
#endregion

#region Composition Classes
public sealed class Projector
{
    public void Start()
    {
        Console.WriteLine("Projector started.");
    }

    public void Stop()
    {
        Console.WriteLine("Projector stopped.");
    }
}

public class Cinema
{
    public string CinemaName { get; set; }
    private Projector projector;
    private Ticket[] tickets = new Ticket[20];

    public Cinema(string name)
    {
        CinemaName = name;
        projector = new Projector();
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
            if (t != null)
                Console.WriteLine(t);
        }

        Console.WriteLine("\n========== Statistics ==========");
        Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");
    }
}
#endregion

#endregion


#region Main
class Program
{
    static void Main()
    {
        Cinema cinema = new Cinema("Nile Cinema");
        cinema.OpenCinema();

        Ticket t1 = new StandardTicket("Inception", 120, "A-5");
        Ticket t2 = new VIPTicket("Avengers", 200, true);
        Ticket t3 = new IMAXTicket("Dune", 180, false);

        cinema.AddTicket(t1);
        cinema.AddTicket(t2);
        cinema.AddTicket(t3);

        cinema.PrintAllTickets();
        cinema.CloseCinema();
    }
}
#endregion
