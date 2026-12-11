using System.Diagnostics;
using Airport.SeatRules;

var assembly = typeof(SeatValidator).Assembly;
Trace.WriteLine($"Библиотека: {Path.GetFileName(assembly.Location)}");

const int capacity = 4;
int[] occupied = [2];
Trace.WriteLine($"Мест на рейсе: {capacity}. Занятое место: {occupied[0]}.");

var cases = new[]
{
    (Seat: 0, Expected: SeatAvailability.InvalidNumber),
    (Seat: 1, Expected: SeatAvailability.Available),
    (Seat: 2, Expected: SeatAvailability.Occupied),
    (Seat: 4, Expected: SeatAvailability.Available),
    (Seat: 5, Expected: SeatAvailability.InvalidNumber)
};

var passed = true;
foreach (var test in cases)
{
    var actual = SeatValidator.CheckAvailability(test.Seat, capacity, occupied);
    var matches = actual == test.Expected;
    passed &= matches;

    var description = actual switch
    {
        SeatAvailability.Available => "свободно",
        SeatAvailability.Occupied => "занято",
        SeatAvailability.InvalidNumber => "неверный номер",
        _ => throw new InvalidOperationException("Неизвестный результат проверки.")
    };

    Trace.WriteLine($"Место {test.Seat}: {description} [{(matches ? "OK" : "ОШИБКА")}]");
}

return passed ? 0 : 1;
