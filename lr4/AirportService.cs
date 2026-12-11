using Airport.SeatRules;
using log4net;

namespace lr4;

public class AirportService
{
    private readonly List<Ticket> tickets = [];
    private static readonly ILog Log = LogManager.GetLogger(typeof(AirportService));

    public Ticket Issue(Passenger passenger, Flight flight, int seat,
        ServiceClass serviceClass, DateTime now)
    {
        if (string.IsNullOrWhiteSpace(passenger.FullName) ||
            string.IsNullOrWhiteSpace(passenger.Document))
            throw new ArgumentException("Укажите имя и документ пассажира.");
        if (string.IsNullOrWhiteSpace(flight.Number) || flight.Capacity <= 0)
            throw new ArgumentException("Некорректные данные рейса.");
        EnsureFuture(flight, now);
        EnsureSeat(flight, seat, serviceClass);
        var ticket = new Ticket(tickets.Count + 1, passenger, flight, seat, serviceClass);
        tickets.Add(ticket);
        Log.Info($"Билет {ticket.Id} оформлен. Рейс {flight.Number}, место {seat}.");
        return ticket;
    }

    public void Change(int ticketId, int seat, ServiceClass serviceClass, DateTime now)
    {
        var ticket = Find(ticketId);
        EnsureFuture(ticket.Flight, now);
        if (ticket.Status != TicketStatus.Issued)
            throw new InvalidOperationException("Изменение разрешено до регистрации.");
        EnsureSeat(ticket.Flight, seat, serviceClass, ticket.Id);
        ticket.Seat = seat;
        ticket.ServiceClass = serviceClass;
        Log.Info($"Билет {ticket.Id} изменён. Место {seat}, класс {serviceClass}.");
    }

    public FlightRegistration Register(int ticketId, string document, DateTime now)
    {
        var ticket = Find(ticketId);
        EnsureFuture(ticket.Flight, now);
        if (ticket.Status != TicketStatus.Issued)
            throw new InvalidOperationException("Билет отменён или уже зарегистрирован.");
        if (document != ticket.Passenger.Document)
            throw new ArgumentException("Документ пассажира не совпадает.");
        var pass = new BoardingPass(ticket.Flight.Number, ticket.Seat,
            ticket.Passenger.FullName);
        var registration = new FlightRegistration(now, pass);
        ticket.Registration = registration;
        ticket.Status = TicketStatus.Registered;
        Log.Info($"Билет {ticket.Id} зарегистрирован. Посадочный талон выдан.");
        return registration;
    }

    public void Cancel(int ticketId, DateTime now)
    {
        var ticket = Find(ticketId);
        EnsureFuture(ticket.Flight, now);
        if (ticket.Status == TicketStatus.Cancelled)
            throw new InvalidOperationException("Билет уже отменён.");
        ticket.Status = TicketStatus.Cancelled;
        if (ticket.Registration is not null)
            ticket.Registration.IsActive = false;
        Log.Info($"Билет {ticket.Id} отменён. Место {ticket.Seat} освобождено.");
    }

    private Ticket Find(int id) => tickets.FirstOrDefault(t => t.Id == id)
        ?? throw new ArgumentException("Билет не найден.");

    private static void EnsureFuture(Flight flight, DateTime now)
    {
        if (flight.Departure <= now)
            throw new InvalidOperationException("Рейс уже вылетел.");
    }

    private void EnsureSeat(Flight flight, int seat, ServiceClass serviceClass,
        int? exceptId = null)
    {
        var occupiedSeats = tickets
            .Where(t => t.Id != exceptId && t.Flight.Number == flight.Number &&
                t.Flight.Departure == flight.Departure && t.Status != TicketStatus.Cancelled)
            .Select(t => t.Seat);

        var availability = SeatValidator.CheckAvailability(seat, flight.Capacity, occupiedSeats);
        if (availability == SeatAvailability.InvalidNumber || !Enum.IsDefined(serviceClass))
            throw new ArgumentException("Некорректное место или класс обслуживания.");
        if (availability == SeatAvailability.Occupied)
            throw new InvalidOperationException("Место занято.");
    }
}
