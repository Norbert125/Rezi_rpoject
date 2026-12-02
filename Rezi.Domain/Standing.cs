namespace Rezi.Domain;

// How well a score did inside one group: green = better than ≥ 75%, amber = 50–74.9%, gray = below 50%.
public enum Band { Gray, Amber, Green }

// Where one score stands among a group of candidates (a whole year, or one county in one year).
public record Standing(int Ahead, int Rank, int Total, double BetterThan, Band Band)
{
    // Ties share the better rank: with 760 and two others on 760, nobody of the three is "ahead".
    // The official tie-break is ignored on purpose.
    public static Standing Of(int score, IReadOnlyCollection<int> groupScores)
    {
        var ahead = groupScores.Count(s => s > score);
        var below = groupScores.Count(s => s < score);
        var betterThan = groupScores.Count == 0 ? 0 : Math.Round(below * 100.0 / groupScores.Count, 1);
        var band = betterThan >= 75 ? Band.Green : betterThan >= 50 ? Band.Amber : Band.Gray;

        return new Standing(ahead, ahead + 1, groupScores.Count, betterThan, band);
    }
}
