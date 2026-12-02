using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Rezi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Counties",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Counties", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Results",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Year = table.Column<int>(type: "integer", nullable: false),
                    Rank = table.Column<int>(type: "integer", nullable: false),
                    ContestNo = table.Column<int>(type: "integer", nullable: false),
                    CountyId = table.Column<int>(type: "integer", nullable: false),
                    Score = table.Column<int>(type: "integer", nullable: false),
                    WeightedScore = table.Column<decimal>(type: "numeric(9,6)", precision: 9, scale: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Results", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Results_Counties_CountyId",
                        column: x => x.CountyId,
                        principalTable: "Counties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Counties",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[,]
                {
                    { 1, "AB", "Alba" },
                    { 2, "AR", "Arad" },
                    { 3, "AG", "Argeș" },
                    { 4, "BC", "Bacău" },
                    { 5, "BH", "Bihor" },
                    { 6, "BN", "Bistrița-Năsăud" },
                    { 7, "BT", "Botoșani" },
                    { 8, "BV", "Brașov" },
                    { 9, "BR", "Brăila" },
                    { 10, "B", "București" },
                    { 11, "BZ", "Buzău" },
                    { 12, "CS", "Caraș-Severin" },
                    { 13, "CL", "Călărași" },
                    { 14, "CJ", "Cluj" },
                    { 15, "CT", "Constanța" },
                    { 16, "CV", "Covasna" },
                    { 17, "DB", "Dâmbovița" },
                    { 18, "DJ", "Dolj" },
                    { 19, "GL", "Galați" },
                    { 20, "GR", "Giurgiu" },
                    { 21, "GJ", "Gorj" },
                    { 22, "HR", "Harghita" },
                    { 23, "HD", "Hunedoara" },
                    { 24, "IL", "Ialomița" },
                    { 25, "IS", "Iași" },
                    { 26, "IF", "Ilfov" },
                    { 27, "MM", "Maramureș" },
                    { 28, "MH", "Mehedinți" },
                    { 29, "MS", "Mureș" },
                    { 30, "NT", "Neamț" },
                    { 31, "OT", "Olt" },
                    { 32, "PH", "Prahova" },
                    { 33, "SM", "Satu Mare" },
                    { 34, "SJ", "Sălaj" },
                    { 35, "SB", "Sibiu" },
                    { 36, "SV", "Suceava" },
                    { 37, "TR", "Teleorman" },
                    { 38, "TM", "Timiș" },
                    { 39, "TL", "Tulcea" },
                    { 40, "VS", "Vaslui" },
                    { 41, "VL", "Vâlcea" },
                    { 42, "VN", "Vrancea" },
                    { 43, "MAI", "MAI" },
                    { 44, "MA", "MA" },
                    { 45, "MJ", "MJ" },
                    { 46, "ME", "ME" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Counties_Code",
                table: "Counties",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Results_CountyId",
                table: "Results",
                column: "CountyId");

            migrationBuilder.CreateIndex(
                name: "IX_Results_Year_ContestNo",
                table: "Results",
                columns: new[] { "Year", "ContestNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Results_Year_CountyId_Score",
                table: "Results",
                columns: new[] { "Year", "CountyId", "Score" });

            migrationBuilder.CreateIndex(
                name: "IX_Results_Year_Rank",
                table: "Results",
                columns: new[] { "Year", "Rank" });

            migrationBuilder.CreateIndex(
                name: "IX_Results_Year_Score",
                table: "Results",
                columns: new[] { "Year", "Score" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Results");

            migrationBuilder.DropTable(
                name: "Counties");
        }
    }
}
