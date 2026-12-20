using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuditServer.Migrations
{
    /// <inheritdoc />
    public partial class AddDelegationAndAuditorFilters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TargetRegionId",
                table: "AuditorDelegations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AuditorDelegations_TargetRegionId",
                table: "AuditorDelegations",
                column: "TargetRegionId");

            migrationBuilder.AddForeignKey(
                name: "FK_AuditorDelegations_Regions_TargetRegionId",
                table: "AuditorDelegations",
                column: "TargetRegionId",
                principalTable: "Regions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AuditorDelegations_Regions_TargetRegionId",
                table: "AuditorDelegations");

            migrationBuilder.DropIndex(
                name: "IX_AuditorDelegations_TargetRegionId",
                table: "AuditorDelegations");

            migrationBuilder.DropColumn(
                name: "TargetRegionId",
                table: "AuditorDelegations");
        }
    }
}
