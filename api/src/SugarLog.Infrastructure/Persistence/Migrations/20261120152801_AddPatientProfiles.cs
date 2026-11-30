using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SugarLog.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPatientProfiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Readings",
                newName: "PatientProfileId");

            migrationBuilder.CreateTable(
                name: "PatientProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientProfiles_Users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Readings_PatientProfileId_ClientReadingId",
                table: "Readings",
                columns: new[] { "PatientProfileId", "ClientReadingId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientProfiles_OwnerUserId",
                table: "PatientProfiles",
                column: "OwnerUserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Readings_PatientProfiles_PatientProfileId",
                table: "Readings",
                column: "PatientProfileId",
                principalTable: "PatientProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Readings_PatientProfiles_PatientProfileId",
                table: "Readings");

            migrationBuilder.DropTable(
                name: "PatientProfiles");

            migrationBuilder.DropIndex(
                name: "IX_Readings_PatientProfileId_ClientReadingId",
                table: "Readings");

            migrationBuilder.RenameColumn(
                name: "PatientProfileId",
                table: "Readings",
                newName: "UserId");
        }
    }
}
