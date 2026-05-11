using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.FarmCultivation.Migrations
{
    /// <inheritdoc />
    public partial class update_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAccepted",
                table: "ActivityParticipants");

            migrationBuilder.AddColumn<int>(
                name: "AcceptState",
                table: "ActivityParticipants",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcceptState",
                table: "ActivityParticipants");

            migrationBuilder.AddColumn<bool>(
                name: "IsAccepted",
                table: "ActivityParticipants",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
