namespace Rezi.Contracts;

// GET /api/v1/meta → what the filters can offer.
public record MetaResponse(List<int> Years, List<CountyDto> Counties);

public record CountyDto(string Code, string Name);

// GET /api/v1/results → one page of the ranking. NextAfterRank is null on the last page.
public record ResultsPage(List<ResultRow> Items, int? NextAfterRank);

public record ResultRow(int Rank, int ContestNo, string County, int Score, decimal WeightedScore);
