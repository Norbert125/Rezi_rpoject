namespace Rezi.Contracts;

// GET /api/v1/standing?score=760 → one entry per imported year.
public record StandingResponse(int Score, List<YearStanding> Years);

// Places is null when no places were imported for that year.
public record YearStanding(int Year, StandingDto National, List<CountyStanding> Counties, PlacesDto? Places);

public record CountyStanding(string Code, string Name, StandingDto Standing);

// Band is "Green", "Amber" or "Gray".
public record StandingDto(int Ahead, int Rank, int Total, double BetterThan, string Band);

// Total residency places that year, and whether the national rank would have been enough.
public record PlacesDto(int Total, bool GotPlace, int LeftAtYourTurn);

// GET /api/v1/specialties → places per specialty; PlacesPerYear lines up with Years (null = not offered).
public record SpecialtiesResponse(List<int> Years, List<SpecialtyPlaces> Specialties, List<int> Totals);

public record SpecialtyPlaces(string Name, List<int?> PlacesPerYear);
