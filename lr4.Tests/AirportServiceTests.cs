using lr4;

namespace lr4.Tests;

[TestFixture]
public class AirportServiceTests
{
    private readonly DateTime now = new(2026, 11, 14, 10, 0, 0);
    private readonly Passenger passenger = new("Иван Иванов", "DOC-1");
    private Flight flight = null!;
    private AirportService service = null!;

    [SetUp]
    public void SetUp()
    {
        service = new AirportService();
        flight = new Flight("SU100", now.AddHours(2), 3);
    }

    private Ticket Issue() =>
        service.Issue(passenger, flight, 1, ServiceClass.Economy, now);

    [Test]
    public void Issue_CreatesTicket()
    {
        var ticket = Issue();

        Assert.Multiple(() =>
        {
            Assert.That(ticket.Id, Is.EqualTo(1));
            Assert.That(ticket.Passenger, Is.EqualTo(passenger));
            Assert.That(ticket.Flight, Is.EqualTo(flight));
            Assert.That(ticket.Seat, Is.EqualTo(1));
            Assert.That(ticket.ServiceClass, Is.EqualTo(ServiceClass.Economy));
            Assert.That(ticket.Status, Is.EqualTo(TicketStatus.Issued));
        });
    }

    [Test]
    public void Issue_OccupiedSeat_Throws()
    {
        Issue();

        Assert.Throws<InvalidOperationException>(() => Issue());
    }

    [Test]
    public void Change_UpdatesSeatAndClass()
    {
        var ticket = Issue();

        service.Change(ticket.Id, 2, ServiceClass.Business, now);

        Assert.Multiple(() =>
        {
            Assert.That(ticket.Seat, Is.EqualTo(2));
            Assert.That(ticket.ServiceClass, Is.EqualTo(ServiceClass.Business));
            Assert.That(ticket.Status, Is.EqualTo(TicketStatus.Issued));
        });
    }

    [Test]
    public void Register_CreatesRegistrationAndBoardingPass()
    {
        var ticket = Issue();

        var registration = service.Register(ticket.Id, passenger.Document, now);

        Assert.Multiple(() =>
        {
            Assert.That(ticket.Status, Is.EqualTo(TicketStatus.Registered));
            Assert.That(ticket.Registration, Is.SameAs(registration));
            Assert.That(registration.RegisteredAt, Is.EqualTo(now));
            Assert.That(registration.IsActive, Is.True);
            Assert.That(registration.BoardingPass, Is.EqualTo(
                new BoardingPass(flight.Number, 1, passenger.FullName)));
        });
    }

    [Test]
    public void Cancel_RevokesRegistrationAndFreesSeat()
    {
        var ticket = Issue();
        var registration = service.Register(ticket.Id, passenger.Document, now);

        service.Cancel(ticket.Id, now);

        Assert.Multiple(() =>
        {
            Assert.That(ticket.Status, Is.EqualTo(TicketStatus.Cancelled));
            Assert.That(registration.IsActive, Is.False);
        });
        Assert.DoesNotThrow(() => Issue());
    }
}
