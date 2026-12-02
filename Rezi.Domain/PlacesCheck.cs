namespace Rezi.Domain;

// Would this rank have been enough for a residency place that year?
// Assumes everyone ahead takes exactly one place. In reality some candidates don't show up,
// so the real situation is never worse than this estimate.
public record PlacesCheck(int Total, bool GotPlace, int LeftAtYourTurn)
{
    public static PlacesCheck Of(int rank, int totalPlaces) =>
        new(totalPlaces, rank <= totalPlaces, Math.Max(0, totalPlaces - (rank - 1)));
}
