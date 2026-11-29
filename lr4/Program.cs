using System.Diagnostics;
using lr4;
using System.Text;

using var output = new DebugOutputWriter();

var now = DateTime.Now;
var service = new AirportService(output);
var passenger = new Passenger("Иван Иванов", "DOC-1");
var flight = new Flight("SU100", now.AddHours(2), 3);

output.WriteLine("Лабораторная работа 4. Аэропорт");

var ticket = service.Issue(
    passenger, flight, 1, ServiceClass.Economy, now);

try
{
    service.Issue(passenger, flight, 1, ServiceClass.Economy, now);
}
catch (InvalidOperationException exception)
{
    output.WriteLine($"Повторная продажа места: {exception.Message}");
}

service.Change(ticket.Id, 2, ServiceClass.Business, now);

var registration = service.Register(
    ticket.Id, passenger.Document, now);

output.WriteLine(
    $"Талон: {registration.BoardingPass.FlightNumber}, " +
    $"место {registration.BoardingPass.Seat}, " +
    $"{registration.BoardingPass.PassengerName}.");

output.WriteLine(
    $"Время регистрации: {registration.RegisteredAt:HH:mm}.");

try
{
    service.Register(ticket.Id, passenger.Document, now);
}
catch (InvalidOperationException exception)
{
    output.WriteLine($"Повторная регистрация: {exception.Message}");
}

service.Cancel(ticket.Id, now);

output.WriteLine(
    $"Регистрация и талон действительны: " +
    $"{(registration.IsActive ? "да" : "нет")}.");

output.WriteLine("Итоговый статус: отменён.");

sealed class DebugOutputWriter : TextWriter
{
    public override Encoding Encoding => Encoding.UTF8;

    public override void WriteLine(string? value) => Debug.WriteLine(value);
}
