using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampaignManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GmPlaysWithCharacter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "0c6ae536-3163-480d-a733-40b085b5a956",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Mage", "{\"Strength\":10,\"Dexterity\":14,\"Wisdom\":16,\"Health\":70,\"Mana\":134}", "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "Zephyr Stormborn", 3 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "4af4572f-72ec-4e76-9e34-a471bdfa34e9",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Cleric", "{\"Strength\":13,\"Dexterity\":11,\"Wisdom\":18,\"Health\":99,\"Mana\":96}", "d00f9989-9d58-4ff2-a711-0685798c3490", "Brother Anselm", 2 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "7b9cb335-a50f-4163-b1ec-cd1b0609ddb6",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Cleric", "{\"Strength\":15,\"Dexterity\":10,\"Wisdom\":19,\"Health\":103,\"Mana\":104}", "bba84457-0286-4488-8260-686176d9e267", "Cedric Lawson", 3 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "9b1c0cf4-490c-40dc-8753-03ce4216fe08",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Mage", "{\"Strength\":8,\"Dexterity\":14,\"Wisdom\":15,\"Health\":63,\"Mana\":123}", "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "Elara Moonshadow", 2 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "a0e5dd55-8c43-4dc0-8198-4ac0ed26cca8",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Druid", "{\"Strength\":11,\"Dexterity\":12,\"Wisdom\":16,\"Health\":127,\"Mana\":115}", "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "Fern Oakenheart", 7 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "b0aa6a9b-e20c-4889-982a-f163922595d3",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Druid", "{\"Strength\":12,\"Dexterity\":12,\"Wisdom\":19,\"Health\":101,\"Mana\":109}", "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "Isolde Nightbloom", 5 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "b33c85a0-140f-4016-ae72-004a65cdb38a",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Paladin", "{\"Strength\":19,\"Dexterity\":14,\"Wisdom\":16,\"Health\":142,\"Mana\":82}", "39ffb601-e40e-481a-89d1-0af853d4009c", "Astrid Valkyr", 5 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "b5064966-e223-46c1-8968-72ef1690f6c1",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Warrior", "{\"Strength\":20,\"Dexterity\":14,\"Wisdom\":10,\"Health\":155,\"Mana\":45}", "37ee8c76-cec6-4506-8984-54064d598eb7", "Garrick Stonefist", 8 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "b9ff56d4-fd50-404f-b587-9c9f6c0f5598",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Bard", "{\"Strength\":13,\"Dexterity\":15,\"Wisdom\":13,\"Health\":95,\"Mana\":96}", "9abd8b63-b98b-46f7-a523-de44ce70e38f", "Old Barnaby", 5 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "ca0b989f-a305-4a31-8567-9ae745873945",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Paladin", "{\"Strength\":18,\"Dexterity\":11,\"Wisdom\":14,\"Health\":138,\"Mana\":70}", "Sir Aldwin Brightshield", 6 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "d69a00b3-24e7-4898-b2b3-7d059e0b6c48",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Ranger", "{\"Strength\":14,\"Dexterity\":17,\"Wisdom\":15,\"Health\":94,\"Mana\":46}", "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "Wren Cartwright", 2 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "d78c6d49-6080-4e10-94d9-60637b915de9",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Warrior", "{\"Strength\":20,\"Dexterity\":14,\"Wisdom\":10,\"Health\":155,\"Mana\":45}", "37ee8c76-cec6-4506-8984-54064d598eb7", "Garrick Stonefist", 8 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "d905cc01-687c-4b27-9720-e1f6bc233704",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Mage", "{\"Strength\":10,\"Dexterity\":14,\"Wisdom\":16,\"Health\":70,\"Mana\":134}", "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "Zephyr Stormborn", 3 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "e7e40489-2c27-4f43-8bba-1566e392af49",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Ranger", "{\"Strength\":16,\"Dexterity\":18,\"Wisdom\":15,\"Health\":118,\"Mana\":89}", "ebedb21f-e5c4-4955-bf9b-6d0200928206", "Lyra Swiftwind", 8 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "fb569295-3ac6-4324-a4b2-94338d682a25",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Bard", "{\"Strength\":13,\"Dexterity\":14,\"Wisdom\":14,\"Health\":103,\"Mana\":104}", "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "Melody Silvertongue", 5 });

            migrationBuilder.UpdateData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "45b7639d-1e87-4333-8d72-1aa432e65985",
                column: "MaxPlayers",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "5c40eeb6-0083-4d03-9a90-55e47566d7ae",
                column: "MaxPlayers",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "b19551f9-2da2-4a07-9c5b-b30d13656888",
                column: "MaxPlayers",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "c5280f4f-e897-42cc-884c-488e2c583e2f",
                column: "MaxPlayers",
                value: 5);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "0c6ae536-3163-480d-a733-40b085b5a956",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Game Master", "{}", null, "Game Master", 0 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "4af4572f-72ec-4e76-9e34-a471bdfa34e9",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Game Master", "{}", null, "Game Master", 0 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "7b9cb335-a50f-4163-b1ec-cd1b0609ddb6",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Game Master", "{}", null, "Game Master", 0 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "9b1c0cf4-490c-40dc-8753-03ce4216fe08",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Game Master", "{}", null, "Game Master", 0 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "a0e5dd55-8c43-4dc0-8198-4ac0ed26cca8",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Game Master", "{}", null, "Game Master", 0 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "b0aa6a9b-e20c-4889-982a-f163922595d3",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Game Master", "{}", null, "Game Master", 0 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "b33c85a0-140f-4016-ae72-004a65cdb38a",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Game Master", "{}", null, "Game Master", 0 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "b5064966-e223-46c1-8968-72ef1690f6c1",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Game Master", "{}", null, "Game Master", 0 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "b9ff56d4-fd50-404f-b587-9c9f6c0f5598",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Game Master", "{}", null, "Game Master", 0 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "ca0b989f-a305-4a31-8567-9ae745873945",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Game Master", "{}", "Game Master", 0 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "d69a00b3-24e7-4898-b2b3-7d059e0b6c48",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Game Master", "{}", null, "Game Master", 0 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "d78c6d49-6080-4e10-94d9-60637b915de9",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Game Master", "{}", null, "Game Master", 0 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "d905cc01-687c-4b27-9720-e1f6bc233704",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Game Master", "{}", null, "Game Master", 0 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "e7e40489-2c27-4f43-8bba-1566e392af49",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Game Master", "{}", null, "Game Master", 0 });

            migrationBuilder.UpdateData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "fb569295-3ac6-4324-a4b2-94338d682a25",
                columns: new[] { "ArchetypeSnapshot", "AttributesSnapshot", "CharacterId", "CharacterNameSnapshot", "LevelSnapshot" },
                values: new object[] { "Game Master", "{}", null, "Game Master", 0 });

            migrationBuilder.UpdateData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "45b7639d-1e87-4333-8d72-1aa432e65985",
                column: "MaxPlayers",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "5c40eeb6-0083-4d03-9a90-55e47566d7ae",
                column: "MaxPlayers",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "b19551f9-2da2-4a07-9c5b-b30d13656888",
                column: "MaxPlayers",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "c5280f4f-e897-42cc-884c-488e2c583e2f",
                column: "MaxPlayers",
                value: 4);
        }
    }
}
