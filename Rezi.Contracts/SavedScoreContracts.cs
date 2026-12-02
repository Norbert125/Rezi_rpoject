using System.ComponentModel.DataAnnotations;

namespace Rezi.Contracts;

// POST /api/v1/scores
public record SaveScoreRequest
{
    [Required, StringLength(40, MinimumLength = 1)]
    public string Label { get; init; } = "";

    [Range(0, 950)]
    public int Score { get; init; }
}

// GET /api/v1/scores → the logged-in user's saved scores with their national rank per year.
public record SavedScoreDto(int Id, string Label, int Score, List<YearRank> Ranks);

public record YearRank(int Year, int Rank, int Total);

// SignalR message "NewYearStanding", sent to a score's owner after a ranking import.
public record NewYearStanding(int Year, string Label, int Score, int Rank, int Total);
