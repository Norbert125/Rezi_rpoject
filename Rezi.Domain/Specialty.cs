namespace Rezi.Domain;

// A residency specialty, e.g. "cardiologie". Created by the places import.
public class Specialty
{
    public int Id { get; set; }
    public required string Name { get; set; }
}

// How many residency places a specialty had in one year (the "TOTAL LOCURI" column, MEDICINĂ only).
public class Seat
{
    public int Id { get; set; }
    public int Year { get; set; }
    public int SpecialtyId { get; set; }
    public Specialty? Specialty { get; set; }
    public int Count { get; set; }
}
