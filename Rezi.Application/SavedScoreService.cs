using Microsoft.EntityFrameworkCore;
using Rezi.Contracts;
using Rezi.Domain;

namespace Rezi.Application;

// Every query filters by the user id inside the query itself, so one user can never see,
// change or even detect another user's saved scores (a foreign id looks exactly like a missing one).
public class SavedScoreService(IAppDb db, TimeProvider clock)
{
    public async Task<List<SavedScoreDto>> ListAsync(string userId, CancellationToken ct)
    {
        var saved = await db.SavedScores.AsNoTracking()
            .Where(s => s.UserId == userId)
            .OrderBy(s => s.CreatedAt)
            .ToListAsync(ct);
        if (saved.Count == 0) return [];

        var scoresPerYear = await ScoresPerYearAsync(year: null, ct);
        return saved.Select(s => new SavedScoreDto(s.Id, s.Label, s.Score,
                scoresPerYear.Select(y => ToYearRank(y.Key, s.Score, y.Value)).ToList()))
            .ToList();
    }

    public async Task<int> AddAsync(string userId, SaveScoreRequest request, CancellationToken ct)
    {
        var label = request.Label.Trim();
        if (await db.SavedScores.AnyAsync(s => s.UserId == userId && s.Label == label, ct))
            throw new ConflictException($"You already have a score called '{label}'.");

        var saved = new SavedScore { UserId = userId, Label = label, Score = request.Score, CreatedAt = clock.GetUtcNow() };
        db.SavedScores.Add(saved);
        await db.SaveChangesAsync(ct);
        return saved.Id;
    }

    public async Task DeleteAsync(string userId, int id, CancellationToken ct)
    {
        var deleted = await db.SavedScores.Where(s => s.Id == id && s.UserId == userId).ExecuteDeleteAsync(ct);
        if (deleted == 0) throw new NotFoundException($"Saved score {id} was not found.");
    }

    // After a ranking import: for every saved score, the owner and their new rank in that year.
    public async Task<List<(string UserId, NewYearStanding Message)>> NewYearMessagesAsync(int year, CancellationToken ct)
    {
        var saved = await db.SavedScores.AsNoTracking().ToListAsync(ct);
        if (saved.Count == 0) return [];

        var scores = (await ScoresPerYearAsync(year, ct)).GetValueOrDefault(year, []);
        return saved.Select(s =>
            {
                var standing = Standing.Of(s.Score, scores);
                return (s.UserId, new NewYearStanding(year, s.Label, s.Score, standing.Rank, standing.Total));
            })
            .ToList();
    }

    async Task<Dictionary<int, List<int>>> ScoresPerYearAsync(int? year, CancellationToken ct) =>
        (await db.Results.AsNoTracking()
            .Where(r => year == null || r.Year == year)
            .Select(r => new { r.Year, r.Score })
            .ToListAsync(ct))
        .GroupBy(r => r.Year)
        .OrderBy(g => g.Key)
        .ToDictionary(g => g.Key, g => g.Select(r => r.Score).ToList());

    static YearRank ToYearRank(int year, int score, List<int> scores)
    {
        var standing = Standing.Of(score, scores);
        return new YearRank(year, standing.Rank, standing.Total);
    }
}
