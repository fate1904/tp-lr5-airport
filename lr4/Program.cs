using System.Text;
using log4net;
using log4net.Config;

namespace lr4;

internal static class Program
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(Program));

    private static int Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var config = new FileInfo(Path.Combine(AppContext.BaseDirectory, "log4net.config"));
        XmlConfigurator.Configure(LogManager.GetRepository(), config);
        if (!LogManager.GetRepository().Configured)
        {
            return 1;
        }

        try
        {
            Log.Info("Лабораторная работа №6. Аэропорт.");
            RunScenario();
            Log.Info("Работа приложения завершена.");
            return 0;
        }
        catch (Exception exception)
        {
            Log.Error("Работа приложения прервана.", exception);
            return 1;
        }
        finally
        {
            LogManager.Shutdown();
        }
    }

    private static void RunScenario()
    {
        var now = DateTime.Now;
        var service = new AirportService();
        var passenger = new Passenger("Иван Иванов", "DOC-1");
        var flight = new Flight("SU100", now.AddHours(2), 3);
        var ticket = service.Issue(passenger, flight, 1, ServiceClass.Economy, now);

        try
        {
            service.Issue(passenger, flight, 1, ServiceClass.Economy, now);
        }
        catch (InvalidOperationException exception)
        {
            Log.Warn($"Повторная продажа места: {exception.Message}");
        }

        service.Change(ticket.Id, 2, ServiceClass.Business, now);
        var registration = service.Register(ticket.Id, passenger.Document, now);
        var pass = registration.BoardingPass;
        Log.Info($"Посадочный талон: рейс {pass.FlightNumber}, место {pass.Seat}.");

        try
        {
            service.Register(ticket.Id, passenger.Document, now);
        }
        catch (InvalidOperationException exception)
        {
            Log.Warn($"Повторная регистрация: {exception.Message}");
        }

        service.Cancel(ticket.Id, now);
        Log.Debug($"Итоговый статус: {ticket.Status}. Талон действителен: {registration.IsActive}.");
    }
}
