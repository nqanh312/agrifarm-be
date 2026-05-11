using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.FarmCultivation.Migrations
{
    /// <inheritdoc />
    public partial class update_3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContentId",
                table: "TrainingDetails");

            migrationBuilder.RenameColumn(
                name: "TreatmentDescription",
                table: "TreatmentDetails",
                newName: "Method");

            migrationBuilder.RenameColumn(
                name: "Information",
                table: "Experts",
                newName: "ExternalProfile");

            migrationBuilder.AddColumn<bool>(
                name: "IsWasteProcess",
                table: "TreatmentDetails",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "Seasons",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Tag",
                table: "Activities",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ActivityLogs_ActorId",
                table: "ActivityLogs",
                column: "ActorId");

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityLogs_Participants_ActorId",
                table: "ActivityLogs",
                column: "ActorId",
                principalTable: "Participants",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActivityLogs_Participants_ActorId",
                table: "ActivityLogs");

            migrationBuilder.DropIndex(
                name: "IX_ActivityLogs_ActorId",
                table: "ActivityLogs");

            migrationBuilder.DropColumn(
                name: "IsWasteProcess",
                table: "TreatmentDetails");

            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "Seasons");

            migrationBuilder.DropColumn(
                name: "Tag",
                table: "Activities");

            migrationBuilder.RenameColumn(
                name: "Method",
                table: "TreatmentDetails",
                newName: "TreatmentDescription");

            migrationBuilder.RenameColumn(
                name: "ExternalProfile",
                table: "Experts",
                newName: "Information");

            migrationBuilder.AddColumn<Guid>(
                name: "ContentId",
                table: "TrainingDetails",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }
    }
}
