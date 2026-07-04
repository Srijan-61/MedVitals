using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MedVitals.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "App_User",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Username = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    FullName = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_App_User", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "App_Doctor",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AppUserId = table.Column<int>(type: "integer", nullable: false),
                    Specialization = table.Column<string>(type: "text", nullable: false),
                    LicenseNumber = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_App_Doctor", x => x.Id);
                    table.ForeignKey(
                        name: "FK_App_Doctor_App_User_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "App_User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "App_Patient",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AppUserId = table.Column<int>(type: "integer", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    BloodType = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_App_Patient", x => x.Id);
                    table.ForeignKey(
                        name: "FK_App_Patient_App_User_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "App_User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "App_VitalLog",
                columns: table => new
                {
                    LogId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HeartRate = table.Column<int>(type: "integer", nullable: false),
                    BloodPressureSystolic = table.Column<int>(type: "integer", nullable: false),
                    IsCritical = table.Column<bool>(type: "boolean", nullable: false),
                    AppUserId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_App_VitalLog", x => x.LogId);
                    table.ForeignKey(
                        name: "FK_App_VitalLog_App_User_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "App_User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "App_Appointment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ScheduledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Reason = table.Column<string>(type: "text", nullable: false),
                    IsCompleted = table.Column<bool>(type: "boolean", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_App_Appointment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_App_Appointment_App_Doctor_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "App_Doctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_App_Appointment_App_Patient_PatientId",
                        column: x => x.PatientId,
                        principalTable: "App_Patient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_App_Appointment_DoctorId",
                table: "App_Appointment",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_App_Appointment_PatientId",
                table: "App_Appointment",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_App_Doctor_AppUserId",
                table: "App_Doctor",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_App_Patient_AppUserId",
                table: "App_Patient",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_App_VitalLog_AppUserId",
                table: "App_VitalLog",
                column: "AppUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "App_Appointment");

            migrationBuilder.DropTable(
                name: "App_VitalLog");

            migrationBuilder.DropTable(
                name: "App_Doctor");

            migrationBuilder.DropTable(
                name: "App_Patient");

            migrationBuilder.DropTable(
                name: "App_User");
        }
    }
}
