using Microsoft.EntityFrameworkCore;
using Rezi.Domain;

namespace Rezi.Application.Imports;

// Imports one year's places per specialty. Importing the same year again replaces it.
public class PlacesImporter(IAppDb db)
{
    public async Task<int> ImportAsync(int year, Stream csv, CancellationToken ct)
    {
        var rows = PlacesCsv.Parse(csv);

        // Same pattern as RankingImporter: one transaction inside the retry strategy.
        await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(ct);

            // Create the specialties this file mentions for the first time.
            var specialties = await db.Specialties.ToDictionaryAsync(s => s.Name, ct);
            foreach (var row in rows.Where(r => !specialties.ContainsKey(r.Specialty)))
                specialties[row.Specialty] = db.Specialties.Add(new Specialty { Name = row.Specialty }).Entity;
            await db.SaveChangesAsync(ct);   // gives the new specialties their ids

            await db.Seats.Where(s => s.Year == year).ExecuteDeleteAsync(ct);
            db.Seats.AddRange(rows.Select(r => new Seat { Year = year, SpecialtyId = specialties[r.Specialty].Id, Count = r.Total }));
            await db.SaveChangesAsync(ct);

            await transaction.CommitAsync(ct);
        });

        return rows.Count;
    }
}
