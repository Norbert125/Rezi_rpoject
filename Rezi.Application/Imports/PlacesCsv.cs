using System.Globalization;
using Microsoft.VisualBasic.FileIO;
using Rezi.Domain;

namespace Rezi.Application.Imports;

public record PlacesRow(int Line, string Specialty, int Total);

// Reads a "locuri" table converted to CSV. Only the "Specialitate" and "Total" columns are used,
// found by name, so the center columns may be there or not.
public static class PlacesCsv
{
    public static List<PlacesRow> Parse(Stream csv)
    {
        using var parser = new TextFieldParser(csv) { TextFieldType = FieldType.Delimited, HasFieldsEnclosedInQuotes = true };
        parser.SetDelimiters(",");

        var header = parser.ReadFields() ?? throw new DomainValidationException("The file is empty.");
        var nameColumn = Array.FindIndex(header, h => h.Trim().Equals("Specialitate", StringComparison.OrdinalIgnoreCase));
        var totalColumn = Array.FindIndex(header, h => h.Trim().Equals("Total", StringComparison.OrdinalIgnoreCase));
        if (nameColumn < 0 || totalColumn < 0)
            throw new DomainValidationException("The header needs a 'Specialitate' and a 'Total' column.");

        var rows = new List<PlacesRow>();
        var names = new HashSet<string>();
        while (!parser.EndOfData)
        {
            var line = (int)parser.LineNumber;
            var f = parser.ReadFields();
            if (f is null || f.Length <= Math.Max(nameColumn, totalColumn)) continue;

            var name = Normalize(f[nameColumn]);
            if (name.Length == 0 || name.StartsWith("total", StringComparison.OrdinalIgnoreCase)) continue;   // the summary row

            var totalText = f[totalColumn].Trim();
            var total = totalText is "" or "--" ? 0
                : int.TryParse(totalText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var t) && t >= 0 ? t
                : throw new DomainValidationException($"Line {line}: Total '{totalText}' is not a whole number.");

            if (!names.Add(name)) throw new DomainValidationException($"Line {line}: '{name}' appears twice.");
            rows.Add(new PlacesRow(line, name, total));
        }

        if (rows.Count == 0) throw new DomainValidationException("The file has no rows.");
        return rows;
    }

    // The official PDFs mix the old cedilla letters (ş ţ) with the correct comma letters (ș ț),
    // so "fizică şi" and "fizică și" would otherwise become two different specialties.
    public static string Normalize(string name) =>
        name.Trim().Replace('ş', 'ș').Replace('ţ', 'ț').Replace('Ş', 'Ș').Replace('Ţ', 'Ț');
}
