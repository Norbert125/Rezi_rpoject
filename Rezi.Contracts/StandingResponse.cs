namespace Rezi.Contracts;

// GET /api/v1/standing?score=760 → one entry per imported year.
public record StandingResponse(int Score, List<YearStanding> Years);

public record YearStanding(int Year, StandingDto National, List<CountyStanding> Counties);

public record CountyStanding(string Code, string Name, StandingDto Standing);

// Band is "Green", "Amber" or "Gray".
public record StandingDto(int Ahead, int Rank, int Total, double BetterThan, string Band);
