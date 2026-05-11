using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.FarmSite.Migrations
{
    /// <inheritdoc />
    public partial class update_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "NotiDistance",
                table: "Sites",
                type: "double precision",
                nullable: false,
                defaultValue: 5.0);

            migrationBuilder.AddColumn<string>(
                name: "NotiUnit",
                table: "Sites",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "m");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NotiDistance",
                table: "Sites");

            migrationBuilder.DropColumn(
                name: "NotiUnit",
                table: "Sites");
        }
    }
}
