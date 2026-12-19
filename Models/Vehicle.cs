using System.ComponentModel.DataAnnotations;

namespace Models;

public class Vehicle
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public VehicleTyp Typ { get; set; }

    public int NumberOfSeats { get; set; }

public List<Seat> Seats { get; set; } = new();
}

public enum VehicleTyp
{
    Engine,
    Ladder,
    Special
}

public class SeatingRequirement
{
    public int SeatId { get; set; }

    public Seat Seat { get; set; } = null!;

    public int RequirementId { get; set; }

    public Requirement Requirement { get; set; } = null!;
}

public class Seat
{
    public int Id { get; set; }

public int VehicleId { get; set; }

    public Vehicle Vehicle { get; set; } = null!;

    public int Seatnumber { get; set; }

    public List<SeatingRequirement> Requirement { get; set; } = new();
}

public class Requirement
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public List<SeatingRequirement> Seat { get; set; } = new();
}