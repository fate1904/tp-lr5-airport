namespace lr4;

public enum TicketStatus { Issued, Registered, Cancelled }
public enum ServiceClass { Economy, Business, First }

public record Passenger(string FullName, string Document);
public record Flight(string Number, DateTime Departure, int Capacity);
public record BoardingPass(string FlightNumber, int Seat, string PassengerName);

public class FlightRegistration(DateTime registeredAt, BoardingPass boardingPass)
{
    public DateTime RegisteredAt { get; } = registeredAt;
    public BoardingPass BoardingPass { get; } = boardingPass;
    public bool IsActive { get; internal set; } = true;
}

public class Ticket(int id, Passenger passenger, Flight flight,
    int seat, ServiceClass serviceClass)
{
    public int Id { get; } = id;
    public Passenger Passenger { get; } = passenger;
    public Flight Flight { get; } = flight;
    public int Seat { get; internal set; } = seat;
    public ServiceClass ServiceClass { get; internal set; } = serviceClass;
    public TicketStatus Status { get; internal set; } = TicketStatus.Issued;
    public FlightRegistration? Registration { get; internal set; }
}
