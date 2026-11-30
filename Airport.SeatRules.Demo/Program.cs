using System.Text;
using Airport.SeatRules;

Console.OutputEncoding = Encoding.UTF8;

var assembly = typeof(SeatValidator).Assembly;
Console.WriteLine($"Библиотека: {Path.GetFileName(assembly.Location)}");

const int capacity = 3;
var cases = new[] { (Seat: 0, Expected: false), (Seat: 1, Expected: true),
    (Seat: 3, Expected: true), (Seat: 4, Expected: false) };
var passed = true;

foreach (var test in cases)
{
    var actual = SeatValidator.IsSeatInRange(test.Seat, capacity);
    var matches = actual == test.Expected;
    passed &= matches;
    Console.WriteLine($"Место {test.Seat} из {capacity}: " +
        $"{(actual ? "допустимо" : "недопустимо")} [{(matches ? "OK" : "ОШИБКА")}]");
}

return passed ? 0 : 1;
