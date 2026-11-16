using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampaignManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedCampaignTagAssignmentTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "campaignTagAssignments",
                columns: table => new
                {
                    CampaignId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CampaignTagId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_campaignTagAssignments", x => new { x.CampaignId, x.CampaignTagId });
                    table.ForeignKey(
                        name: "FK_campaignTagAssignments_CampaignTags_CampaignTagId",
                        column: x => x.CampaignTagId,
                        principalTable: "CampaignTags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_campaignTagAssignments_Campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "Campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_campaignTagAssignments_CampaignTagId",
                table: "campaignTagAssignments",
                column: "CampaignTagId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "campaignTagAssignments");
        }
    }
}
