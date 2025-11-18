using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VeterinaryClinic.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VetDoctors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Specialty = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YearsOfExperience = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VetDoctors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MicrochipId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Species = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Breed = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Age = table.Column<int>(type: "int", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VetDoctorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pets_VetDoctors_VetDoctorId",
                        column: x => x.VetDoctorId,
                        principalTable: "VetDoctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PetProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PetId = table.Column<int>(type: "int", nullable: false),
                    VetNotes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastCheckupDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Weight = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SpecialRequirements = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PetProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PetProfiles_Pets_PetId",
                        column: x => x.PetId,
                        principalTable: "Pets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "VetDoctors",
                columns: new[] { "Id", "Email", "Name", "Phone", "Specialty", "YearsOfExperience" },
                values: new object[,]
                {
                    { 1, "s.johnson@clinic.com", "Dr. Sarah Johnson", "555-0101", "Surgery", 12 },
                    { 2, "m.chen@clinic.com", "Dr. Michael Chen", "555-0102", "Dermatology", 8 },
                    { 3, "e.rodriguez@clinic.com", "Dr. Emily Rodriguez", "555-0103", "Internal Medicine", 15 }
                });

            migrationBuilder.InsertData(
                table: "Pets",
                columns: new[] { "Id", "Age", "Breed", "DateOfBirth", "MicrochipId", "Name", "Species", "VetDoctorId" },
                values: new object[,]
                {
                    { 1, 3, "Golden Retriever", null, "M001", "Buddy", "Dog", 1 },
                    { 2, 2, "Siamese", null, "M002", "Whiskers", "Cat", 2 },
                    { 3, 1, "Holland Lop", null, "M003", "Rocky", "Rabbit", 3 },
                    { 4, 1, "Goldfish", null, "M004", "Goldie", "Fish", 1 }
                });

            migrationBuilder.InsertData(
                table: "PetProfiles",
                columns: new[] { "Id", "LastCheckupDate", "PetId", "SpecialRequirements", "VetNotes", "Weight" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 9, 12, 23, 30, 1, 816, DateTimeKind.Local).AddTicks(5991), 1, null, "Healthy adult dog. Requires annual vaccinations. Good temperament. Loves playing fetch.", 25.5m },
                    { 2, new DateTime(2025, 10, 12, 23, 30, 1, 816, DateTimeKind.Local).AddTicks(6043), 2, null, "Indoor cat with mild allergies. Monitor for seasonal flare-ups. Prefers wet food.", 4.2m },
                    { 3, new DateTime(2025, 8, 12, 23, 30, 1, 816, DateTimeKind.Local).AddTicks(6045), 3, null, "Young rabbit. Diet consists of hay and fresh vegetables. Active and playful.", 1.8m },
                    { 4, new DateTime(2025, 5, 12, 23, 30, 1, 816, DateTimeKind.Local).AddTicks(6047), 4, null, "Tropical fish. Requires water temperature monitoring. Feeding twice daily.", 0.1m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PetProfiles_PetId",
                table: "PetProfiles",
                column: "PetId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pets_VetDoctorId",
                table: "Pets",
                column: "VetDoctorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PetProfiles");

            migrationBuilder.DropTable(
                name: "Pets");

            migrationBuilder.DropTable(
                name: "VetDoctors");
        }
    }
}
