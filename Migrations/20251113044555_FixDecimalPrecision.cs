using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinaryClinic.Migrations
{
    /// <inheritdoc />
    public partial class FixDecimalPrecision : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Weight",
                table: "PetProfiles",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "PetProfiles",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastCheckupDate",
                value: new DateTime(2025, 9, 12, 23, 45, 54, 764, DateTimeKind.Local).AddTicks(3197));

            migrationBuilder.UpdateData(
                table: "PetProfiles",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastCheckupDate",
                value: new DateTime(2025, 10, 12, 23, 45, 54, 764, DateTimeKind.Local).AddTicks(3246));

            migrationBuilder.UpdateData(
                table: "PetProfiles",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastCheckupDate",
                value: new DateTime(2025, 8, 12, 23, 45, 54, 764, DateTimeKind.Local).AddTicks(3248));

            migrationBuilder.UpdateData(
                table: "PetProfiles",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastCheckupDate",
                value: new DateTime(2025, 5, 12, 23, 45, 54, 764, DateTimeKind.Local).AddTicks(3251));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Weight",
                table: "PetProfiles",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "PetProfiles",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastCheckupDate",
                value: new DateTime(2025, 9, 12, 23, 30, 1, 816, DateTimeKind.Local).AddTicks(5991));

            migrationBuilder.UpdateData(
                table: "PetProfiles",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastCheckupDate",
                value: new DateTime(2025, 10, 12, 23, 30, 1, 816, DateTimeKind.Local).AddTicks(6043));

            migrationBuilder.UpdateData(
                table: "PetProfiles",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastCheckupDate",
                value: new DateTime(2025, 8, 12, 23, 30, 1, 816, DateTimeKind.Local).AddTicks(6045));

            migrationBuilder.UpdateData(
                table: "PetProfiles",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastCheckupDate",
                value: new DateTime(2025, 5, 12, 23, 30, 1, 816, DateTimeKind.Local).AddTicks(6047));
        }
    }
}
