using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.FarmCultivation.Migrations
{
    /// <inheritdoc />
    public partial class update_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ExternalProfile",
                table: "Experts",
                newName: "Information");

            migrationBuilder.AddColumn<Guid>(
                name: "FromSeedId",
                table: "Components",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Components_FromSeedId",
                table: "Components",
                column: "FromSeedId");

            migrationBuilder.AddForeignKey(
                name: "FK_Components_Components_FromSeedId",
                table: "Components",
                column: "FromSeedId",
                principalTable: "Components",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Components_Components_FromSeedId",
                table: "Components");

            migrationBuilder.DropIndex(
                name: "IX_Components_FromSeedId",
                table: "Components");

            migrationBuilder.DropColumn(
                name: "FromSeedId",
                table: "Components");

            migrationBuilder.RenameColumn(
                name: "Information",
                table: "Experts",
                newName: "ExternalProfile");
        }
    }
}
