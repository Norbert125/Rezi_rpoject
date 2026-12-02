using System.Globalization;
using Microsoft.VisualBasic.FileIO;
using Rezi.Domain;

namespace Rezi.Application.Imports;

// One parsed line of the ranking file. Line = line number in the file, for error messages.
public record RankingRow(int Line, int Rank, int ContestNo, string CountyCode, int Score, decimal WeightedScore);

// Reads the official ranking CSV. Any bad row stops the whole import, so nothing is saved halfway.
public static class RankingCsv
{
    public const string Header = "Pozitie,Nr_Concurs,Judet,Nume_Prenume,Scor_Simplu,Scor_Ponderat,source_file";

    public static List<RankingRow> Parse(Stream csv)
    {
        // TextFieldParser ships with .NET and understands quotes, so a name like "POP, ION" stays one field.
        using var parser = new TextFieldParser(csv) { TextFieldType = FieldType.Delimited, HasFieldsEnclosedInQuotes = true };
        parser.SetDelimiters(",");

        var header = parser.ReadFields() ?? throw new DomainValidationException("The file is empty.");
        if (string.Join(",", header) != Header)
            throw new DomainValidationException($"Wrong header. Expected: {Header}");

        var rows = new List<RankingRow>();
        var contestNumbers = new HashSet<int>();
        while (!parser.EndOfData)
        {
            var line = (int)parser.LineNumber;   // the line ReadFields is about to read
            var f = parser.ReadFields();
            if (f is null) continue;
            if (f.Length != 7) throw Bad(line, $"expected 7 columns, found {f.Length}");

            // f[3] is the candidate's name and f[6] the source file: both ignored on purpose.
            var row = new RankingRow(line,
                Rank: Int(f[0], line, "Pozitie"),
                ContestNo: Int(f[1], line, "Nr_Concurs"),
                CountyCode: f[2].Trim(),
                Score: Int(f[4], line, "Scor_Simplu"),
                WeightedScore: Dec(f[5], line, "Scor_Ponderat"));

            if (row.Score < 0) throw Bad(line, "Scor_Simplu cannot be negative");
            if (!contestNumbers.Add(row.ContestNo)) throw Bad(line, $"Nr_Concurs {row.ContestNo} appears twice");
            rows.Add(row);
        }

        if (rows.Count == 0) throw new DomainValidationException("The file has no rows.");
        return rows;
    }

    static int Int(string text, int line, string column) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            ? value : throw Bad(line, $"{column} '{text}' is not a whole number");

    static decimal Dec(string text, int line, string column) =>
        decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
            ? value : throw Bad(line, $"{column} '{text}' is not a number");

    static DomainValidationException Bad(int line, string problem) => new($"Line {line}: {problem}.");
}
