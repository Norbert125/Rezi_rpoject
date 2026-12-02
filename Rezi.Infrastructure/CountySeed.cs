using Rezi.Domain;

namespace Rezi.Infrastructure;

// Every code that appears in the "Judet" column of the 2023-2025 rankings.
static class CountySeed
{
    public static readonly County[] All =
    [
        new() { Id = 1, Code = "AB", Name = "Alba" },
        new() { Id = 2, Code = "AR", Name = "Arad" },
        new() { Id = 3, Code = "AG", Name = "Argeș" },
        new() { Id = 4, Code = "BC", Name = "Bacău" },
        new() { Id = 5, Code = "BH", Name = "Bihor" },
        new() { Id = 6, Code = "BN", Name = "Bistrița-Năsăud" },
        new() { Id = 7, Code = "BT", Name = "Botoșani" },
        new() { Id = 8, Code = "BV", Name = "Brașov" },
        new() { Id = 9, Code = "BR", Name = "Brăila" },
        new() { Id = 10, Code = "B", Name = "București" },
        new() { Id = 11, Code = "BZ", Name = "Buzău" },
        new() { Id = 12, Code = "CS", Name = "Caraș-Severin" },
        new() { Id = 13, Code = "CL", Name = "Călărași" },
        new() { Id = 14, Code = "CJ", Name = "Cluj" },
        new() { Id = 15, Code = "CT", Name = "Constanța" },
        new() { Id = 16, Code = "CV", Name = "Covasna" },
        new() { Id = 17, Code = "DB", Name = "Dâmbovița" },
        new() { Id = 18, Code = "DJ", Name = "Dolj" },
        new() { Id = 19, Code = "GL", Name = "Galați" },
        new() { Id = 20, Code = "GR", Name = "Giurgiu" },
        new() { Id = 21, Code = "GJ", Name = "Gorj" },
        new() { Id = 22, Code = "HR", Name = "Harghita" },
        new() { Id = 23, Code = "HD", Name = "Hunedoara" },
        new() { Id = 24, Code = "IL", Name = "Ialomița" },
        new() { Id = 25, Code = "IS", Name = "Iași" },
        new() { Id = 26, Code = "IF", Name = "Ilfov" },
        new() { Id = 27, Code = "MM", Name = "Maramureș" },
        new() { Id = 28, Code = "MH", Name = "Mehedinți" },
        new() { Id = 29, Code = "MS", Name = "Mureș" },
        new() { Id = 30, Code = "NT", Name = "Neamț" },
        new() { Id = 31, Code = "OT", Name = "Olt" },
        new() { Id = 32, Code = "PH", Name = "Prahova" },
        new() { Id = 33, Code = "SM", Name = "Satu Mare" },
        new() { Id = 34, Code = "SJ", Name = "Sălaj" },
        new() { Id = 35, Code = "SB", Name = "Sibiu" },
        new() { Id = 36, Code = "SV", Name = "Suceava" },
        new() { Id = 37, Code = "TR", Name = "Teleorman" },
        new() { Id = 38, Code = "TM", Name = "Timiș" },
        new() { Id = 39, Code = "TL", Name = "Tulcea" },
        new() { Id = 40, Code = "VS", Name = "Vaslui" },
        new() { Id = 41, Code = "VL", Name = "Vâlcea" },
        new() { Id = 42, Code = "VN", Name = "Vrancea" },
        // Not counties. Meaning still to confirm (likely ministries' own candidates), so the name is the code.
        new() { Id = 43, Code = "MAI", Name = "MAI" },
        new() { Id = 44, Code = "MA", Name = "MA" },
        new() { Id = 45, Code = "MJ", Name = "MJ" },
        new() { Id = 46, Code = "ME", Name = "ME" },
    ];
}
