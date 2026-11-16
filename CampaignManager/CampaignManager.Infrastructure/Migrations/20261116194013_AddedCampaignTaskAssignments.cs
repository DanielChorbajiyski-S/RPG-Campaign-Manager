using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampaignManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedCampaignTaskAssignments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CampaignTaskAssignments",
                columns: table => new
                {
                    CampaignTaskId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CampaignMemberId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CampaignTaskAssignments", x => new { x.CampaignTaskId, x.CampaignMemberId });
                    table.ForeignKey(
                        name: "FK_CampaignTaskAssignments_CampaignMembers_CampaignMemberId",
                        column: x => x.CampaignMemberId,
                        principalTable: "CampaignMembers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CampaignTaskAssignments_CampaignTasks_CampaignTaskId",
                        column: x => x.CampaignTaskId,
                        principalTable: "CampaignTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CampaignTaskAssignments_CampaignMemberId",
                table: "CampaignTaskAssignments",
                column: "CampaignMemberId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CampaignTaskAssignments");
        }
    }
}
