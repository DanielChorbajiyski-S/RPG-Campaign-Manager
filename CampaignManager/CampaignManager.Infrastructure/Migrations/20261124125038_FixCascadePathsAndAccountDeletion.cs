using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampaignManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixCascadePathsAndAccountDeletion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArchetypeBaseStats_Stats_AttributeId",
                table: "ArchetypeBaseStats");

            migrationBuilder.DropForeignKey(
                name: "FK_CampaignChatMessages_Campaigns_CampaignId",
                table: "CampaignChatMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_CampaignMembers_AspNetUsers_UserId",
                table: "CampaignMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_Campaigns_AspNetUsers_CreatorId",
                table: "Campaigns");

            migrationBuilder.DropForeignKey(
                name: "FK_Characters_Archetypes_ArchetypeId",
                table: "Characters");

            migrationBuilder.DropForeignKey(
                name: "FK_CharacterStats_Stats_StatId",
                table: "CharacterStats");

            migrationBuilder.DropForeignKey(
                name: "FK_JournalEntries_Campaigns_CampaignId",
                table: "JournalEntries");

            migrationBuilder.AlterColumn<string>(
                name: "CreatorId",
                table: "Campaigns",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionRequestedAt",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ArchetypeBaseStats_Stats_AttributeId",
                table: "ArchetypeBaseStats",
                column: "AttributeId",
                principalTable: "Stats",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CampaignChatMessages_Campaigns_CampaignId",
                table: "CampaignChatMessages",
                column: "CampaignId",
                principalTable: "Campaigns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CampaignMembers_AspNetUsers_UserId",
                table: "CampaignMembers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Campaigns_AspNetUsers_CreatorId",
                table: "Campaigns",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Characters_Archetypes_ArchetypeId",
                table: "Characters",
                column: "ArchetypeId",
                principalTable: "Archetypes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterStats_Stats_StatId",
                table: "CharacterStats",
                column: "StatId",
                principalTable: "Stats",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_JournalEntries_Campaigns_CampaignId",
                table: "JournalEntries",
                column: "CampaignId",
                principalTable: "Campaigns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArchetypeBaseStats_Stats_AttributeId",
                table: "ArchetypeBaseStats");

            migrationBuilder.DropForeignKey(
                name: "FK_CampaignChatMessages_Campaigns_CampaignId",
                table: "CampaignChatMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_CampaignMembers_AspNetUsers_UserId",
                table: "CampaignMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_Campaigns_AspNetUsers_CreatorId",
                table: "Campaigns");

            migrationBuilder.DropForeignKey(
                name: "FK_Characters_Archetypes_ArchetypeId",
                table: "Characters");

            migrationBuilder.DropForeignKey(
                name: "FK_CharacterStats_Stats_StatId",
                table: "CharacterStats");

            migrationBuilder.DropForeignKey(
                name: "FK_JournalEntries_Campaigns_CampaignId",
                table: "JournalEntries");

            migrationBuilder.DropColumn(
                name: "DeletionRequestedAt",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<string>(
                name: "CreatorId",
                table: "Campaigns",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ArchetypeBaseStats_Stats_AttributeId",
                table: "ArchetypeBaseStats",
                column: "AttributeId",
                principalTable: "Stats",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CampaignChatMessages_Campaigns_CampaignId",
                table: "CampaignChatMessages",
                column: "CampaignId",
                principalTable: "Campaigns",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CampaignMembers_AspNetUsers_UserId",
                table: "CampaignMembers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Campaigns_AspNetUsers_CreatorId",
                table: "Campaigns",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Characters_Archetypes_ArchetypeId",
                table: "Characters",
                column: "ArchetypeId",
                principalTable: "Archetypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterStats_Stats_StatId",
                table: "CharacterStats",
                column: "StatId",
                principalTable: "Stats",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JournalEntries_Campaigns_CampaignId",
                table: "JournalEntries",
                column: "CampaignId",
                principalTable: "Campaigns",
                principalColumn: "Id");
        }
    }
}
