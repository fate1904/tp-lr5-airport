namespace Airport.SeatRules;

public static class SeatValidator
{
    public static bool IsSeatInRange(int seat, int capacity)
    {
        return seat >= 1 && seat <= capacity;
    }
}
