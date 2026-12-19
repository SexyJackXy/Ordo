using Models;

namespace Services;

public class SeatValidation
{
    private static readonly Dictionary<VehicleTyp, int> MaxSeats = new()
    {
        { VehicleTyp.Engine, 9 },
        { VehicleTyp.Ladder, 3 },
        { VehicleTyp.Special, 20 }
    };

    public (bool IsValid, string? Error) Validate(VehicleTyp typ, int numberOfSeats)
    {
        Console.WriteLine($"SeatValidation: Typ: {typ}, Max: {MaxSeats[typ]}, angefragt: {numberOfSeats}");

        if (numberOfSeats < 1)
            return (false, "Ein Fahrzeug braucht mindestens 1 Sitz.");

        if (numberOfSeats > MaxSeats[typ])
            return (false, $"{typ} darf höchstens {MaxSeats[typ]} Sitze haben, angefragt waren {numberOfSeats}.");

        return (true, null);
    }
}