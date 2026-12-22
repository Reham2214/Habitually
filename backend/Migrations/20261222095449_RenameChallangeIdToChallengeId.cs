using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Habitually.API.Migrations
{
    /// <inheritdoc />
    public partial class RenameChallangeIdToChallengeId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChallangeId",
                table: "ChallengeHabits");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ChallangeId",
                table: "ChallengeHabits",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
