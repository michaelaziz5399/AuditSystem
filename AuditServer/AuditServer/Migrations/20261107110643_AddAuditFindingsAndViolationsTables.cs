using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuditServer.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditFindingsAndViolationsTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AuditAttachments_AuditFindings_AuditFindingId",
                table: "AuditAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditMissions_RegionalDirectives_RegionalDirectiveId",
                table: "AuditMissions");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "AuditFindings");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "AuditFindings");

            migrationBuilder.RenameColumn(
                name: "FinancialViolation",
                table: "AuditFindings",
                newName: "OperationsOfficerId");

            migrationBuilder.RenameColumn(
                name: "FieldViolation",
                table: "AuditFindings",
                newName: "BrokerId");

            migrationBuilder.RenameColumn(
                name: "DocumentaryViolation",
                table: "AuditFindings",
                newName: "AlternativeOperationsOfficerId");

            migrationBuilder.AddColumn<decimal>(
                name: "Kpi",
                table: "Auditors",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "MissionClientSampleId",
                table: "AuditFindings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Comment",
                table: "AuditFindings",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "AuditFindings",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FinancialImpact",
                table: "AuditFindings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "AuditFindingId",
                table: "AuditAttachments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "AttachmentType",
                table: "AuditAttachments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "MissionId",
                table: "AuditAttachments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByUserId",
                table: "AuditAttachments",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "AdministrativeChecklistItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdministrativeChecklistItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Broker",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    BranchId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Broker", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Broker_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DocumentaryAudits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MissionId = table.Column<int>(type: "int", nullable: false),
                    MissionClientSampleId = table.Column<int>(type: "int", nullable: false),
                    IsApplicationFormComplete = table.Column<bool>(type: "bit", nullable: false),
                    ApplicationFormComment = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    AreIdentityDocumentsValid = table.Column<bool>(type: "bit", nullable: false),
                    IdentityDocumentsComment = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    AreContractsValid = table.Column<bool>(type: "bit", nullable: false),
                    ContractsComment = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ArePromissoryNotesValid = table.Column<bool>(type: "bit", nullable: false),
                    PromissoryNotesComment = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IsCreditVerificationValid = table.Column<bool>(type: "bit", nullable: false),
                    CreditVerificationComment = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IsCreditStudyLogical = table.Column<bool>(type: "bit", nullable: false),
                    CreditStudyComment = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IsControlVisitReportValid = table.Column<bool>(type: "bit", nullable: false),
                    ControlVisitReportComment = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    GeneralComment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedByAuditorId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentaryAudits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentaryAudits_AuditMissions_MissionId",
                        column: x => x.MissionId,
                        principalTable: "AuditMissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DocumentaryAudits_Auditors_CreatedByAuditorId",
                        column: x => x.CreatedByAuditorId,
                        principalTable: "Auditors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentaryAudits_MissionClientSamples_MissionClientSampleId",
                        column: x => x.MissionClientSampleId,
                        principalTable: "MissionClientSamples",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TreasuryAudits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MissionId = table.Column<int>(type: "int", nullable: false),
                    SystemBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedByAuditorId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TreasuryAudits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TreasuryAudits_AuditMissions_MissionId",
                        column: x => x.MissionId,
                        principalTable: "AuditMissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TreasuryAudits_Auditors_CreatedByAuditorId",
                        column: x => x.CreatedByAuditorId,
                        principalTable: "Auditors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Violation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsFinancial = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Violation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MissionAdministrativeAudits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MissionId = table.Column<int>(type: "int", nullable: false),
                    ChecklistItemId = table.Column<int>(type: "int", nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedByAuditorId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MissionAdministrativeAudits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MissionAdministrativeAudits_AdministrativeChecklistItems_ChecklistItemId",
                        column: x => x.ChecklistItemId,
                        principalTable: "AdministrativeChecklistItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MissionAdministrativeAudits_AuditMissions_MissionId",
                        column: x => x.MissionId,
                        principalTable: "AuditMissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MissionAdministrativeAudits_Auditors_CreatedByAuditorId",
                        column: x => x.CreatedByAuditorId,
                        principalTable: "Auditors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AuditFindingViolation",
                columns: table => new
                {
                    AuditFindingId = table.Column<int>(type: "int", nullable: false),
                    ViolationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditFindingViolation", x => new { x.AuditFindingId, x.ViolationId });
                    table.ForeignKey(
                        name: "FK_AuditFindingViolation_AuditFindings_AuditFindingId",
                        column: x => x.AuditFindingId,
                        principalTable: "AuditFindings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AuditFindingViolation_Violation_ViolationId",
                        column: x => x.ViolationId,
                        principalTable: "Violation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditFindings_AlternativeOperationsOfficerId",
                table: "AuditFindings",
                column: "AlternativeOperationsOfficerId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditFindings_ApplicationUserId",
                table: "AuditFindings",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditFindings_BrokerId",
                table: "AuditFindings",
                column: "BrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditFindings_OperationsOfficerId",
                table: "AuditFindings",
                column: "OperationsOfficerId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditAttachments_MissionId",
                table: "AuditAttachments",
                column: "MissionId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditAttachments_UploadedByUserId",
                table: "AuditAttachments",
                column: "UploadedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditFindingViolation_ViolationId",
                table: "AuditFindingViolation",
                column: "ViolationId");

            migrationBuilder.CreateIndex(
                name: "IX_Broker_BranchId",
                table: "Broker",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentaryAudits_CreatedByAuditorId",
                table: "DocumentaryAudits",
                column: "CreatedByAuditorId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentaryAudits_MissionClientSampleId",
                table: "DocumentaryAudits",
                column: "MissionClientSampleId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentaryAudits_MissionId_MissionClientSampleId",
                table: "DocumentaryAudits",
                columns: new[] { "MissionId", "MissionClientSampleId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MissionAdministrativeAudits_ChecklistItemId",
                table: "MissionAdministrativeAudits",
                column: "ChecklistItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MissionAdministrativeAudits_CreatedByAuditorId",
                table: "MissionAdministrativeAudits",
                column: "CreatedByAuditorId");

            migrationBuilder.CreateIndex(
                name: "IX_MissionAdministrativeAudits_MissionId_ChecklistItemId",
                table: "MissionAdministrativeAudits",
                columns: new[] { "MissionId", "ChecklistItemId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryAudits_CreatedByAuditorId",
                table: "TreasuryAudits",
                column: "CreatedByAuditorId");

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryAudits_MissionId",
                table: "TreasuryAudits",
                column: "MissionId");

            migrationBuilder.AddForeignKey(
                name: "FK_AuditAttachments_AuditFindings_AuditFindingId",
                table: "AuditAttachments",
                column: "AuditFindingId",
                principalTable: "AuditFindings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditAttachments_AuditMissions_MissionId",
                table: "AuditAttachments",
                column: "MissionId",
                principalTable: "AuditMissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditAttachments_Auditors_UploadedByUserId",
                table: "AuditAttachments",
                column: "UploadedByUserId",
                principalTable: "Auditors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditFindings_Auditors_ApplicationUserId",
                table: "AuditFindings",
                column: "ApplicationUserId",
                principalTable: "Auditors",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AuditFindings_BranchOperationsOfficers_AlternativeOperationsOfficerId",
                table: "AuditFindings",
                column: "AlternativeOperationsOfficerId",
                principalTable: "BranchOperationsOfficers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditFindings_BranchOperationsOfficers_OperationsOfficerId",
                table: "AuditFindings",
                column: "OperationsOfficerId",
                principalTable: "BranchOperationsOfficers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditFindings_Broker_BrokerId",
                table: "AuditFindings",
                column: "BrokerId",
                principalTable: "Broker",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditMissions_RegionalDirectives_RegionalDirectiveId",
                table: "AuditMissions",
                column: "RegionalDirectiveId",
                principalTable: "RegionalDirectives",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AuditAttachments_AuditFindings_AuditFindingId",
                table: "AuditAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditAttachments_AuditMissions_MissionId",
                table: "AuditAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditAttachments_Auditors_UploadedByUserId",
                table: "AuditAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditFindings_Auditors_ApplicationUserId",
                table: "AuditFindings");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditFindings_BranchOperationsOfficers_AlternativeOperationsOfficerId",
                table: "AuditFindings");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditFindings_BranchOperationsOfficers_OperationsOfficerId",
                table: "AuditFindings");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditFindings_Broker_BrokerId",
                table: "AuditFindings");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditMissions_RegionalDirectives_RegionalDirectiveId",
                table: "AuditMissions");

            migrationBuilder.DropTable(
                name: "AuditFindingViolation");

            migrationBuilder.DropTable(
                name: "Broker");

            migrationBuilder.DropTable(
                name: "DocumentaryAudits");

            migrationBuilder.DropTable(
                name: "MissionAdministrativeAudits");

            migrationBuilder.DropTable(
                name: "TreasuryAudits");

            migrationBuilder.DropTable(
                name: "Violation");

            migrationBuilder.DropTable(
                name: "AdministrativeChecklistItems");

            migrationBuilder.DropIndex(
                name: "IX_AuditFindings_AlternativeOperationsOfficerId",
                table: "AuditFindings");

            migrationBuilder.DropIndex(
                name: "IX_AuditFindings_ApplicationUserId",
                table: "AuditFindings");

            migrationBuilder.DropIndex(
                name: "IX_AuditFindings_BrokerId",
                table: "AuditFindings");

            migrationBuilder.DropIndex(
                name: "IX_AuditFindings_OperationsOfficerId",
                table: "AuditFindings");

            migrationBuilder.DropIndex(
                name: "IX_AuditAttachments_MissionId",
                table: "AuditAttachments");

            migrationBuilder.DropIndex(
                name: "IX_AuditAttachments_UploadedByUserId",
                table: "AuditAttachments");

            migrationBuilder.DropColumn(
                name: "Kpi",
                table: "Auditors");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "AuditFindings");

            migrationBuilder.DropColumn(
                name: "FinancialImpact",
                table: "AuditFindings");

            migrationBuilder.DropColumn(
                name: "AttachmentType",
                table: "AuditAttachments");

            migrationBuilder.DropColumn(
                name: "MissionId",
                table: "AuditAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByUserId",
                table: "AuditAttachments");

            migrationBuilder.RenameColumn(
                name: "OperationsOfficerId",
                table: "AuditFindings",
                newName: "FinancialViolation");

            migrationBuilder.RenameColumn(
                name: "BrokerId",
                table: "AuditFindings",
                newName: "FieldViolation");

            migrationBuilder.RenameColumn(
                name: "AlternativeOperationsOfficerId",
                table: "AuditFindings",
                newName: "DocumentaryViolation");

            migrationBuilder.AlterColumn<int>(
                name: "MissionClientSampleId",
                table: "AuditFindings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Comment",
                table: "AuditFindings",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Category",
                table: "AuditFindings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "AuditFindings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<int>(
                name: "AuditFindingId",
                table: "AuditAttachments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditAttachments_AuditFindings_AuditFindingId",
                table: "AuditAttachments",
                column: "AuditFindingId",
                principalTable: "AuditFindings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditMissions_RegionalDirectives_RegionalDirectiveId",
                table: "AuditMissions",
                column: "RegionalDirectiveId",
                principalTable: "RegionalDirectives",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
