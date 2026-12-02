using System.Text;
using Rezi.Application.Imports;
using Rezi.Domain;

namespace Rezi.Tests;

public class RankingCsvTests
{
    const string Header = "Pozitie,Nr_Concurs,Judet,Nume_Prenume,Scor_Simplu,Scor_Ponderat,source_file";

    static List<RankingRow> Parse(string text) => RankingCsv.Parse(new MemoryStream(Encoding.UTF8.GetBytes(text)));

    [Fact]
    public void Valid_file_is_parsed_and_the_name_is_ignored()
    {
        var rows = Parse($"{Header}\n1,1673,CT,POP ION,936,680.916687,1\n2,3798,IS,*** - cerere anonimat - ***,935,696.162903,1\n");

        Assert.Equal(2, rows.Count);
        Assert.Equal(new RankingRow(2, 1, 1673, "CT", 936, 680.916687m), rows[0]);
        Assert.Equal("IS", rows[1].CountyCode);
    }

    [Fact]
    public void Quoted_name_with_a_comma_stays_one_column()
    {
        var rows = Parse($"{Header}\n2570,4885,TM,\"POP, ION\",676,152.496246,1\n");

        Assert.Equal(676, rows.Single().Score);
    }

    [Fact]
    public void File_starting_with_a_BOM_is_accepted()
    {
        var rows = Parse($"﻿{Header}\n1,1,B,X,900,600.5,1\n");

        Assert.Single(rows);
    }

    [Fact]
    public void Wrong_header_is_rejected()
    {
        var error = Assert.Throws<DomainValidationException>(() => Parse("Rank,Score\n1,900\n"));

        Assert.StartsWith("Wrong header", error.Message);
    }

    [Fact]
    public void Score_that_is_not_a_number_names_the_line()
    {
        var error = Assert.Throws<DomainValidationException>(() =>
            Parse($"{Header}\n1,1,B,X,900,600.5,1\n2,2,B,Y,abc,600.5,1\n"));

        Assert.Equal("Line 3: Scor_Simplu 'abc' is not a whole number.", error.Message);
    }

    [Fact]
    public void Negative_score_is_rejected()
    {
        Assert.Throws<DomainValidationException>(() => Parse($"{Header}\n1,1,B,X,-5,0,1\n"));
    }

    [Fact]
    public void Wrong_number_of_columns_is_rejected()
    {
        var error = Assert.Throws<DomainValidationException>(() => Parse($"{Header}\n1,1,B,900\n"));

        Assert.Contains("expected 7 columns, found 4", error.Message);
    }

    [Fact]
    public void Same_contest_number_twice_is_rejected()
    {
        var error = Assert.Throws<DomainValidationException>(() =>
            Parse($"{Header}\n1,77,B,X,900,1,1\n2,77,CJ,Y,899,1,1\n"));

        Assert.Contains("Nr_Concurs 77 appears twice", error.Message);
    }

    [Fact]
    public void Empty_file_is_rejected()
    {
        Assert.Throws<DomainValidationException>(() => Parse(""));
    }

    [Fact]
    public void Header_without_rows_is_rejected()
    {
        var error = Assert.Throws<DomainValidationException>(() => Parse($"{Header}\n"));

        Assert.Equal("The file has no rows.", error.Message);
    }
}
