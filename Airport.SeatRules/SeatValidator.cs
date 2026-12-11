using System;
using System.Collections.Generic;
using System.Linq;

namespace Airport.SeatRules;

public enum SeatAvailability
{
    Available,
    Occupied,
    InvalidNumber
}

public static class SeatValidator
{
    public static bool IsSeatInRange(int seat, int capacity)
    {
        return seat >= 1 && seat <= capacity;
    }

    public static SeatAvailability CheckAvailability(
        int seat, int capacity, IEnumerable<int> occupiedSeats)
    {
        ArgumentNullException.ThrowIfNull(occupiedSeats);

        if (!IsSeatInRange(seat, capacity))
            return SeatAvailability.InvalidNumber;

        return occupiedSeats.Contains(seat)
            ? SeatAvailability.Occupied
            : SeatAvailability.Available;
    }
}
