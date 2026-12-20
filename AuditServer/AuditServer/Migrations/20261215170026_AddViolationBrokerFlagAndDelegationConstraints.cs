using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuditServer.Migrations
{
    /// <inheritdoc />
    public partial class AddViolationBrokerFlagAndDelegationConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AuditorDelegations_Regions_TargetRegionId",
                table: "AuditorDelegations");

            migrationBuilder.DropForeignKey(
                name: "FK_DailyAttendances_AuditMissions_MissionId",
                table: "DailyAttendances");

            migrationBuilder.DropTable(
                name: "AttendanceLocationLogs");

            migrationBuilder.DropIndex(
                name: "IX_DailyAttendances_AuditorId_AttendanceDate",
                table: "DailyAttendances");

            migrationBuilder.DropIndex(
                name: "IX_DailyAttendances_MissionId",
                table: "DailyAttendances");

            migrationBuilder.DropIndex(
                name: "IX_AuditorDelegations_DelegateeId",
                table: "AuditorDelegations");

            migrationBuilder.DropColumn(
                name: "CheckOutTime",
                table: "DailyAttendances");

            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "DailyAttendances");

            migrationBuilder.DropColumn(
                name: "IsWithinGeofence",
                table: "DailyAttendances");

            migrationBuilder.RenameColumn(
                name: "MissionId",
                table: "DailyAttendances",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "CheckInTime",
                table: "DailyAttendances",
                newName: "RecordedAt");

            migrationBuilder.RenameColumn(
                name: "CheckInLongitude",
                table: "DailyAttendances",
                newName: "Longitude");

            migrationBuilder.RenameColumn(
                name: "CheckInLatitude",
                table: "DailyAttendances",
                newName: "Latitude");

            migrationBuilder.AddColumn<bool>(
                name: "IsBrokerRelated",
                table: "Violation",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "BranchId",
                table: "DailyAttendances",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Reason",
                table: "AuditorDelegations",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_DailyAttendances_AuditorId_AttendanceDate_Type",
                table: "DailyAttendances",
                columns: new[] { "AuditorId", "AttendanceDate", "Type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DailyAttendances_BranchId_AttendanceDate",
                table: "DailyAttendances",
                columns: new[] { "BranchId", "AttendanceDate" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditorDelegations_DelegateeId_TargetRegionId_StartDate_EndDate",
                table: "AuditorDelegations",
                columns: new[] { "DelegateeId", "TargetRegionId", "StartDate", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditorDelegations_Status_StartDate_EndDate",
                table: "AuditorDelegations",
                columns: new[] { "Status", "StartDate", "EndDate" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_AuditorDelegation_DateRange",
                table: "AuditorDelegations",
                sql: "[EndDate] >= [StartDate]");

            migrationBuilder.AddForeignKey(
                name: "FK_AuditorDelegations_Regions_TargetRegionId",
                table: "AuditorDelegations",
                column: "TargetRegionId",
                principalTable: "Regions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DailyAttendances_Branches_BranchId",
                table: "DailyAttendances",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AuditorDelegations_Regions_TargetRegionId",
                table: "AuditorDelegations");

            migrationBuilder.DropForeignKey(
                name: "FK_DailyAttendances_Branches_BranchId",
                table: "DailyAttendances");

            migrationBuilder.DropIndex(
                name: "IX_DailyAttendances_AuditorId_AttendanceDate_Type",
                table: "DailyAttendances");

            migrationBuilder.DropIndex(
                name: "IX_DailyAttendances_BranchId_AttendanceDate",
                table: "DailyAttendances");

            migrationBuilder.DropIndex(
                name: "IX_AuditorDelegations_DelegateeId_TargetRegionId_StartDate_EndDate",
                table: "AuditorDelegations");

            migrationBuilder.DropIndex(
                name: "IX_AuditorDelegations_Status_StartDate_EndDate",
                table: "AuditorDelegations");

            migrationBuilder.DropCheckConstraint(
                name: "CK_AuditorDelegation_DateRange",
                table: "AuditorDelegations");

            migrationBuilder.DropColumn(
                name: "IsBrokerRelated",
                table: "Violation");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "DailyAttendances");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "DailyAttendances",
                newName: "MissionId");

            migrationBuilder.RenameColumn(
                name: "RecordedAt",
                table: "DailyAttendances",
                newName: "CheckInTime");

            migrationBuilder.RenameColumn(
                name: "Longitude",
                table: "DailyAttendances",
                newName: "CheckInLongitude");

            migrationBuilder.RenameColumn(
                name: "Latitude",
                table: "DailyAttendances",
                newName: "CheckInLatitude");

            migrationBuilder.AddColumn<DateTime>(
                name: "CheckOutTime",
                table: "DailyAttendances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "DailyAttendances",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsWithinGeofence",
                table: "DailyAttendances",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Reason",
                table: "AuditorDelegations",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.CreateTable(
                name: "AttendanceLocationLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DailyAttendanceId = table.Column<int>(type: "int", nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(18,8)", precision: 18, scale: 8, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(18,8)", precision: 18, scale: 8, nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendanceLocationLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttendanceLocationLogs_DailyAttendances_DailyAttendanceId",
                        column: x => x.DailyAttendanceId,
                        principalTable: "DailyAttendances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DailyAttendances_AuditorId_AttendanceDate",
                table: "DailyAttendances",
                columns: new[] { "AuditorId", "AttendanceDate" });

            migrationBuilder.CreateIndex(
                name: "IX_DailyAttendances_MissionId",
                table: "DailyAttendances",
                column: "MissionId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditorDelegations_DelegateeId",
                table: "AuditorDelegations",
                column: "DelegateeId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceLocationLogs_DailyAttendanceId",
                table: "AttendanceLocationLogs",
                column: "DailyAttendanceId");

            migrationBuilder.AddForeignKey(
                name: "FK_AuditorDelegations_Regions_TargetRegionId",
                table: "AuditorDelegations",
                column: "TargetRegionId",
                principalTable: "Regions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DailyAttendances_AuditMissions_MissionId",
                table: "DailyAttendances",
                column: "MissionId",
                principalTable: "AuditMissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
