using System.Text;
using Rezi.Application.Imports;
using Rezi.Domain;

namespace Rezi.Tests;

public class PlacesTests
{
    static List<PlacesRow> Parse(string text) => PlacesCsv.Parse(new MemoryStream(Encoding.UTF8.GetBytes(text)));

    [Fact]
    public void Places_csv_reads_name_and_total_skips_summary_and_fixes_cedilla()
    {
        var rows = Parse("Specialitate,AR,Total\n\"medicină fizică şi de reabilitare\",1,102\ncardiologie,--,--\nTOTAL,1,102\n");

        Assert.Equal(2, rows.Count);
        Assert.Equal("medicină fizică și de reabilitare", rows[0].Specialty);   // ş → ș
        Assert.Equal(0, rows[1].Total);                                          // "--" → 0
    }

    [Fact]
    public void Places_csv_without_a_Total_column_is_rejected()
    {
        Assert.Throws<DomainValidationException>(() => Parse("Specialitate,AR\ncardiologie,3\n"));
    }

    [Theory]
    [InlineData(100, 4354, true, 4255)]   // rank 100: 99 people ahead took a place, 4255 left
    [InlineData(4354, 4354, true, 1)]     // the very last place
    [InlineData(6000, 4354, false, 0)]    // too far down; never a negative number
    public void Places_check(int rank, int places, bool gotPlace, int left)
    {
        var check = PlacesCheck.Of(rank, places);

        Assert.Equal((gotPlace, left), (check.GotPlace, check.LeftAtYourTurn));
    }
}
