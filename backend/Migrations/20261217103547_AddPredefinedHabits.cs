using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Habitually.API.Migrations
{
    /// <inheritdoc />
    public partial class AddPredefinedHabits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "type",
                table: "Habits",
                newName: "Type");

            migrationBuilder.InsertData(
                table: "Habits",
                columns: new[] { "Id", "IsPredefined", "Name", "Type" },
                values: new object[,]
                {
                    { 1, true, "Read a book", 1 },
                    { 2, true, "Exercise", 1 },
                    { 3, true, "Drink 2L of water", 1 },
                    { 4, true, "Wake up at 6 AM", 1 },
                    { 5, true, "Excessive social media", 2 },
                    { 6, true, "Eating junk food", 2 },
                    { 7, true, "Staying up late", 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Habits",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Habits",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Habits",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Habits",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Habits",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Habits",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Habits",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "Habits",
                newName: "type");
        }
    }
}
