namespace Rezi.Domain;

// One candidate's line in a year's official ranking. Names are never stored.
public class Result
{
    public int Id { get; set; }
    public int Year { get; set; }
    public int Rank { get; set; }                 // "Pozitie"
    public int ContestNo { get; set; }            // "Nr_Concurs"
    public int CountyId { get; set; }             // "Judet"
    public County? County { get; set; }
    public int Score { get; set; }                // "Scor_Simplu", the ranking is ordered by this
    public decimal WeightedScore { get; set; }    // "Scor_Ponderat", only displayed
}
