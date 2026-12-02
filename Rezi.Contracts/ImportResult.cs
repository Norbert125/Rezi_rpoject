namespace Rezi.Contracts;

// Response of an import: which year was replaced and how many rows were saved.
public record ImportResult(int Year, int Rows);
