using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Identity.Migrations
{
    /// <inheritdoc />
    public partial class update_01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("661e6475-913b-46d8-ad57-dec01094521e"), new Guid("d7825d84-df73-4216-9b3a-cd46481bddfd") });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("7b0a2803-ebdd-4f06-b5db-0c0ba28ba787"), new Guid("d7825d84-df73-4216-9b3a-cd46481bddfd") });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("935fa4fb-abf0-424b-8cf1-5f8dab32cb1c"), new Guid("d7825d84-df73-4216-9b3a-cd46481bddfd") });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("ce64120e-0e58-4d4e-80f1-d8288209da47"), new Guid("d7825d84-df73-4216-9b3a-cd46481bddfd") });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("661e6475-913b-46d8-ad57-dec01094521e"));

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("7b0a2803-ebdd-4f06-b5db-0c0ba28ba787"));

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("935fa4fb-abf0-424b-8cf1-5f8dab32cb1c"));

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("ce64120e-0e58-4d4e-80f1-d8288209da47"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("d7825d84-df73-4216-9b3a-cd46481bddfd"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DecisionDate",
                table: "Certificate",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InspectorNotes",
                table: "Certificate",
                type: "text",
                maxLength: 2147483647,
                nullable: true);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { new Guid("1c8d570f-c1b8-4b0a-8e86-d5ac6777cb27"), "7dc96e32-4387-4770-bddc-6c1e7753efec", "Member", "MEMBER" },
                    { new Guid("592efcc8-7d8d-4fab-b253-529cd8d6772c"), "07be225e-776c-4311-8e65-cc3fb45ade63", "Manager", "MANAGER" },
                    { new Guid("92bfa91f-adbf-4116-84b6-5061a9b2cc3f"), "9fcf54d2-7f96-492c-b9ce-9b228a8a4b8b", "SuperAdmin", "SUPERADMIN" },
                    { new Guid("def0c0f9-6615-445a-86d6-90914171e6c0"), "d359354a-46af-461b-8302-1d4d50e29326", "Admin", "ADMIN" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AccessFailedCount", "Address", "AvatarImg", "ConcurrencyStamp", "CreatedDate", "DOB", "DeletedDate", "Education", "Email", "EmailConfirmed", "FirstName", "Gender", "IdentificationCard", "IsDeleted", "LastModify", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RefreshToken", "RefreshTokenExpiry", "SecurityStamp", "SiteId", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("b36b2689-c40c-4482-a403-8dd7117dab33"), 0, null, null, "e7acacd7-706e-4eb6-80ca-f826f7ae4555", new DateTime(2024, 3, 31, 14, 52, 11, 46, DateTimeKind.Local).AddTicks(6736), null, null, null, "admin01@system", true, "Super", null, null, false, new DateTime(2024, 3, 31, 14, 52, 11, 46, DateTimeKind.Local).AddTicks(6747), "Admin 01", false, null, "ADMIN01@SYSTEM", "ADMIN01@SYSTEM", "AQAAAAEAACcQAAAAEIwLFiP/m/HiukxYW3E/E6Jd9A0p6OY0V0FboQ8HdR0LVDXt3O5sgPyJnsdr/Ozokw==", "0122222222", true, null, null, "924e4ad7-d0a3-4993-ad28-5c27d083c5a1", null, false, "admin01@system" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { new Guid("1c8d570f-c1b8-4b0a-8e86-d5ac6777cb27"), new Guid("b36b2689-c40c-4482-a403-8dd7117dab33") },
                    { new Guid("592efcc8-7d8d-4fab-b253-529cd8d6772c"), new Guid("b36b2689-c40c-4482-a403-8dd7117dab33") },
                    { new Guid("92bfa91f-adbf-4116-84b6-5061a9b2cc3f"), new Guid("b36b2689-c40c-4482-a403-8dd7117dab33") },
                    { new Guid("def0c0f9-6615-445a-86d6-90914171e6c0"), new Guid("b36b2689-c40c-4482-a403-8dd7117dab33") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("1c8d570f-c1b8-4b0a-8e86-d5ac6777cb27"), new Guid("b36b2689-c40c-4482-a403-8dd7117dab33") });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("592efcc8-7d8d-4fab-b253-529cd8d6772c"), new Guid("b36b2689-c40c-4482-a403-8dd7117dab33") });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("92bfa91f-adbf-4116-84b6-5061a9b2cc3f"), new Guid("b36b2689-c40c-4482-a403-8dd7117dab33") });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("def0c0f9-6615-445a-86d6-90914171e6c0"), new Guid("b36b2689-c40c-4482-a403-8dd7117dab33") });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("1c8d570f-c1b8-4b0a-8e86-d5ac6777cb27"));

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("592efcc8-7d8d-4fab-b253-529cd8d6772c"));

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("92bfa91f-adbf-4116-84b6-5061a9b2cc3f"));

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("def0c0f9-6615-445a-86d6-90914171e6c0"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b36b2689-c40c-4482-a403-8dd7117dab33"));

            migrationBuilder.DropColumn(
                name: "DecisionDate",
                table: "Certificate");

            migrationBuilder.DropColumn(
                name: "InspectorNotes",
                table: "Certificate");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { new Guid("661e6475-913b-46d8-ad57-dec01094521e"), "ad562cb6-6182-4c74-a10c-51d3fe74caff", "Admin", "ADMIN" },
                    { new Guid("7b0a2803-ebdd-4f06-b5db-0c0ba28ba787"), "678cb82e-3465-4416-a8c2-15482cf729c5", "Member", "MEMBER" },
                    { new Guid("935fa4fb-abf0-424b-8cf1-5f8dab32cb1c"), "cae88c23-c334-4735-8724-4c312c6d2492", "Manager", "MANAGER" },
                    { new Guid("ce64120e-0e58-4d4e-80f1-d8288209da47"), "14148cb8-a9fa-4b37-9de9-760ec623d101", "SuperAdmin", "SUPERADMIN" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AccessFailedCount", "Address", "AvatarImg", "ConcurrencyStamp", "CreatedDate", "DOB", "DeletedDate", "Education", "Email", "EmailConfirmed", "FirstName", "Gender", "IdentificationCard", "IsDeleted", "LastModify", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RefreshToken", "RefreshTokenExpiry", "SecurityStamp", "SiteId", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("d7825d84-df73-4216-9b3a-cd46481bddfd"), 0, null, null, "f7af2d71-037e-4a5e-afcf-b33e2ee52a95", new DateTime(2024, 2, 15, 15, 14, 32, 831, DateTimeKind.Local).AddTicks(2600), null, null, null, "admin01@system", true, "Super", null, null, false, new DateTime(2024, 2, 15, 15, 14, 32, 831, DateTimeKind.Local).AddTicks(2608), "Admin 01", false, null, "ADMIN01@SYSTEM", "ADMIN01@SYSTEM", "AQAAAAEAACcQAAAAEFZGjDh1pnfRGlgVJKDEeefaKB3DN3QaWBKvl3MPWPY8fUDD4JUi5VxKqwboT0PjPg==", "0122222222", true, null, null, "4b9a8a30-11ed-49bc-93c2-4031e7e2a7cd", null, false, "admin01@system" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { new Guid("661e6475-913b-46d8-ad57-dec01094521e"), new Guid("d7825d84-df73-4216-9b3a-cd46481bddfd") },
                    { new Guid("7b0a2803-ebdd-4f06-b5db-0c0ba28ba787"), new Guid("d7825d84-df73-4216-9b3a-cd46481bddfd") },
                    { new Guid("935fa4fb-abf0-424b-8cf1-5f8dab32cb1c"), new Guid("d7825d84-df73-4216-9b3a-cd46481bddfd") },
                    { new Guid("ce64120e-0e58-4d4e-80f1-d8288209da47"), new Guid("d7825d84-df73-4216-9b3a-cd46481bddfd") }
                });
        }
    }
}
