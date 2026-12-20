using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuditServer.Migrations
{
    /// <inheritdoc />
    public partial class AddDirectiveScheduleAndManager : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AuditMissions_RegionalDirectives_RegionalDirectiveId",
                table: "AuditMissions");

            migrationBuilder.DropIndex(
                name: "IX_RegionalDirectives_RegionId",
                table: "RegionalDirectives");

            migrationBuilder.DropIndex(
                name: "IX_AuditMissions_RegionalDirectiveId",
                table: "AuditMissions");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "RegionalDirectives",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "RegionalManagerId",
                table: "RegionalDirectives",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "RegionalDirectives",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_RegionalDirectives_RegionalManagerId",
                table: "RegionalDirectives",
                column: "RegionalManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_RegionalDirectives_RegionId_Status",
                table: "RegionalDirectives",
                columns: new[] { "RegionId", "Status" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_RegionalDirective_DateRange",
                table: "RegionalDirectives",
                sql: "[EndDate] >= [StartDate]");

            migrationBuilder.CreateIndex(
                name: "IX_AuditMissions_RegionalDirectiveId_Status",
                table: "AuditMissions",
                columns: new[] { "RegionalDirectiveId", "Status" });

            migrationBuilder.AddForeignKey(
                name: "FK_AuditMissions_RegionalDirectives_RegionalDirectiveId",
                table: "AuditMissions",
                column: "RegionalDirectiveId",
                principalTable: "RegionalDirectives",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegionalDirectives_Auditors_RegionalManagerId",
                table: "RegionalDirectives",
                column: "RegionalManagerId",
                principalTable: "Auditors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AuditMissions_RegionalDirectives_RegionalDirectiveId",
                table: "AuditMissions");

            migrationBuilder.DropForeignKey(
                name: "FK_RegionalDirectives_Auditors_RegionalManagerId",
                table: "RegionalDirectives");

            migrationBuilder.DropIndex(
                name: "IX_RegionalDirectives_RegionalManagerId",
                table: "RegionalDirectives");

            migrationBuilder.DropIndex(
                name: "IX_RegionalDirectives_RegionId_Status",
                table: "RegionalDirectives");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RegionalDirective_DateRange",
                table: "RegionalDirectives");

            migrationBuilder.DropIndex(
                name: "IX_AuditMissions_RegionalDirectiveId_Status",
                table: "AuditMissions");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "RegionalDirectives");

            migrationBuilder.DropColumn(
                name: "RegionalManagerId",
                table: "RegionalDirectives");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "RegionalDirectives");

            migrationBuilder.CreateIndex(
                name: "IX_RegionalDirectives_RegionId",
                table: "RegionalDirectives",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditMissions_RegionalDirectiveId",
                table: "AuditMissions",
                column: "RegionalDirectiveId");

            migrationBuilder.AddForeignKey(
                name: "FK_AuditMissions_RegionalDirectives_RegionalDirectiveId",
                table: "AuditMissions",
                column: "RegionalDirectiveId",
                principalTable: "RegionalDirectives",
                principalColumn: "Id");
        }
    }
}
