namespace Rezi.Domain;

// A county code from the "Judet" column of the ranking, e.g. "CJ" = Cluj.
public class County
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
}
