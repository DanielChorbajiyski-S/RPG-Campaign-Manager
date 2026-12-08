using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CampaignManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Archetypes",
                columns: new[] { "Id", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { "62554544-3427-4888-b586-2889602d1d77", "Master of weapons and armor, built for the front line.", true, "Warrior" },
                    { "6da3ee90-4755-43db-b385-1c17753a1cd0", "Scholar of the arcane who bends reality with spells.", true, "Mage" },
                    { "7a48550e-dc0b-4b70-8327-a244546668ba", "Wilderness tracker and expert archer.", true, "Ranger" },
                    { "86f1c0df-49ec-4c24-a480-b2ae4868a6dd", "Charismatic performer whose music carries magic.", true, "Bard" },
                    { "8a65286d-3e7f-4675-a2e6-173ba41a6d6b", "Guardian of nature who can take the shape of beasts.", true, "Druid" },
                    { "a3ef3d0b-34ec-4d55-87b4-ebcc89450185", "Holy knight bound by a sacred oath.", true, "Paladin" },
                    { "be5c6a37-37d5-47e3-9f27-eaf664f44a0d", "Divine servant who heals allies and smites the wicked.", true, "Cleric" },
                    { "f7015789-0efa-4b3a-91f8-b9d7c3595830", "Stealthy specialist in locks, traps and precise strikes.", true, "Rogue" }
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "88ca61cc-e2ba-432a-82f9-8227baaef015", "97143039-c1f1-40c7-b928-669d5fd3b578", "Admin", "ADMIN" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "3bc18ed9-2771-4f33-b7a8-042ffdc055df", "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Bio", "ConcurrencyStamp", "CreatedAt", "DeletionRequestedAt", "DisplayName", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "ProfilePictureUrl", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "146d170c-eafd-4fcf-863b-f09a1f538c77", 0, "Will seduce the dragon.", "1eb30db2-cf9f-4b99-8c3f-a0a84c1ab115", new DateTime(2026, 2, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, "Lucia Moreno", "bardicsoul@example.com", true, false, null, "BARDICSOUL@EXAMPLE.COM", "BARDICSOUL", "AQAAAAIAAYagAAAAEGX461IWr13aFrV1xbSutl5PW+lJZTDvYDwGrwhfPbVZsygP+d4INL2MiGyHj4Of8A==", null, false, null, "8404DD9D4F5247479300A798C53CCEA8", false, "bardicsoul" },
                    { "2a868a0a-ca9d-4ad7-9018-e8c4036e629b", 0, "Tank player. Front line or nothing.", "f91cf27f-fbff-4a0f-a008-df0d252adbcd", new DateTime(2026, 1, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, "Viktor Stoyanov", "ironhide@example.com", true, false, null, "IRONHIDE@EXAMPLE.COM", "IRONHIDE", "AQAAAAIAAYagAAAAEGVroLgMzos4UlrSiR32vyqv/aBAz/1aa0YDe3nmeYXz6fus6SzTxJWSR1xOsiDz8Q==", null, false, null, "3C7AE0C9C5534322AF35236ACF551F6B", false, "ironhide" },
                    { "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5", 0, "Paladin player, oath-keeper.", "87ca4bf8-1092-4bfc-9ae9-5ab724f95d08", new DateTime(2026, 2, 4, 10, 0, 0, 0, DateTimeKind.Utc), null, "Ingrid Larsen", "shieldmaiden@example.com", true, false, null, "SHIELDMAIDEN@EXAMPLE.COM", "SHIELDMAIDEN", "AQAAAAIAAYagAAAAENMpSa+EqhF/NOSt6PiHX7v6M7q6Ql1ORJ3FHspdl5UNgq6xsgY87p0D3oJwErxK9Q==", null, false, null, "6C5B3495FAA84399AD705668679E0F2A", false, "shieldmaiden" },
                    { "5395dda5-7719-480c-affe-d7aedb5b9619", 0, "Rolls natural 1s professionally.", "6263774a-a810-42b5-947d-49b63f6b3de1", new DateTime(2026, 1, 14, 10, 0, 0, 0, DateTimeKind.Utc), null, "Tom Hartley", "dicegoblin@example.com", true, false, null, "DICEGOBLIN@EXAMPLE.COM", "DICEGOBLIN", "AQAAAAIAAYagAAAAEFrZ4rQiSZinsSPiHf4ytWxbclT0KKwsZqYGCorvW6iYWuKBs5YyHYGokw9srej+1A==", null, false, null, "020D26B95F2F449683F3A118DACC41D2", false, "dicegoblin" },
                    { "56a2c3fe-ca09-4c01-9858-849bcb90ae69", 0, "Ranger main. Will always check for traps.", "d921422c-a447-42be-9f1b-825060dbdfd7", new DateTime(2026, 1, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, "Sophie Lin", "elvenarcher@example.com", true, false, null, "ELVENARCHER@EXAMPLE.COM", "ELVENARCHER", "AQAAAAIAAYagAAAAEAupoW5SgTDhpSFVVDXJFT8eT2Bd2YurIBCShw8hTh4VGXFHSGCNLHrQL84lu+vzLw==", null, false, null, "87BCA230251A497EA432EE3B4C504AF5", false, "elvenarcher" },
                    { "7bb839c8-22a2-416d-a0fe-677b60692e9c", 0, "Storyteller and worldbuilder.", "0e04ce2e-b3de-413f-af51-81f678d31ef8", new DateTime(2026, 1, 17, 10, 0, 0, 0, DateTimeKind.Utc), null, "Elena Petrova", "moonweaver@example.com", true, false, null, "MOONWEAVER@EXAMPLE.COM", "MOONWEAVER", "AQAAAAIAAYagAAAAEF+Z1E4PBT9Z7KxwqKQcV7uiYLW2ddFQMFg9uleSNM1I9WyT0CHmbkb6ksF/MS/JGQ==", null, false, null, "4E3B9237638D4164A4D8586F026039D5", false, "moonweaver" },
                    { "7bfc376b-1c76-4a27-aacc-ecb04b5ad244", 0, "Quiet player, deadly character.", "dc3b16ce-cc7b-46d8-9967-892fc25fe762", new DateTime(2026, 2, 19, 10, 0, 0, 0, DateTimeKind.Utc), null, "Nina Horvat", "shadowstep@example.com", true, false, null, "SHADOWSTEP@EXAMPLE.COM", "SHADOWSTEP", "AQAAAAIAAYagAAAAEHGChY+ZHqpBHRyBj4fVndAA6G+3JMbYTc92NFq3Lq9qEX298G/gnYWhmGvPYiJZkQ==", null, false, null, "BB866DC39D79491DBE911D5CEF27C28E", false, "shadowstep" },
                    { "988e8c69-7699-43b7-a4f4-8e81dbfecb24", 0, "GM for 10+ years. Loves gritty low-magic settings.", "0368695c-5d4f-41bc-9403-f87a676c3add", new DateTime(2026, 1, 8, 10, 0, 0, 0, DateTimeKind.Utc), null, "Marcus Vale", "dragonlord88@example.com", true, false, null, "DRAGONLORD88@EXAMPLE.COM", "DRAGONLORD88", "AQAAAAIAAYagAAAAEBz5feUiNBJUBHtciMLj/1uskB5B+Jbe4yCE1itshMHMsBMFe60acC78Huk3m3hfuQ==", null, false, null, "4AA3F5C7C3F74188ABF0F6AFA7DF667E", false, "dragonlord88" },
                    { "9a9b52bd-fda3-4770-97d3-1127aa2f84d5", 0, "Rogue enthusiast, part-time pickpocket of NPCs.", "07cd1c54-2a63-4655-ad19-134f900fd65d", new DateTime(2026, 1, 23, 10, 0, 0, 0, DateTimeKind.Utc), null, "Peter Novak", "sneakypete@example.com", true, false, null, "SNEAKYPETE@EXAMPLE.COM", "SNEAKYPETE", "AQAAAAIAAYagAAAAEJxSHrZd6M37vilI+TFkWO4noFlAVIDtpbjT1FF1eUUOmsNioPbA4AhR1B8vZVaIRQ==", null, false, null, "39C70364CB244F09BF474DF7F693B459", false, "sneakypete" },
                    { "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e", 0, "Weekend GM, weekday wizard.", "657a5704-1740-4692-917c-66a5bdace41e", new DateTime(2026, 1, 29, 10, 0, 0, 0, DateTimeKind.Utc), null, "Daniel Ivanov", "stormcaller@example.com", true, false, null, "STORMCALLER@EXAMPLE.COM", "STORMCALLER", "AQAAAAIAAYagAAAAEE/elRvHwapTBFkN1PnF3ovxeEw5MCdQvMUFOYZfWKz+XQRt+K3UV6XmU1JuPX9Kxw==", null, false, null, "7F473EE4E8794DA4BE73E84D91500BFC", false, "stormcaller" },
                    { "a258d09f-4955-47cb-828a-bd1ba0002639", 0, "Into horror one-shots and dark fantasy.", "5ce8b14e-d642-4a0a-ab1d-6e46223e629f", new DateTime(2026, 2, 7, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 30, 18, 0, 0, 0, DateTimeKind.Utc), "Oliver Grant", "necrofan@example.com", true, false, null, "NECROFAN@EXAMPLE.COM", "NECROFAN", "AQAAAAIAAYagAAAAELexNcfztYSy3OOadCDI8DYrPpo8R9cTRxeLxS5/Qv9GMpEl/+duHppA0W1TOQi2Zg==", null, false, null, "479AD9DAA1464A3AB4FDD67389A03E40", false, "necrofan" },
                    { "aff71647-ab27-43e7-a4fc-622a519b04b9", 0, "Runs a long-running sandbox campaign.", "0d009601-ae26-43b4-8e96-011ef1790462", new DateTime(2026, 2, 16, 10, 0, 0, 0, DateTimeKind.Utc), null, "Georgi Dimitrov", "tavernkeep@example.com", true, false, null, "TAVERNKEEP@EXAMPLE.COM", "TAVERNKEEP", "AQAAAAIAAYagAAAAEMW9gEj4cZ3Qyfko/0Bdo6u1ScNxNyFegwGDnJNanxz8lHdiyheGFciapUnruIoJ3Q==", null, false, null, "7DBD6A9BFA274164BF8BB20F45ABD92E", false, "tavernkeep" },
                    { "c59803da-e984-4774-b882-9bda4b49d18b", 0, "New to tabletop RPGs, loving it so far.", "5924ad4d-2e19-4028-a323-15b8545b474c", new DateTime(2026, 2, 22, 10, 0, 0, 0, DateTimeKind.Utc), null, "Alex Morgan", "crittycrit@example.com", true, false, null, "CRITTYCRIT@EXAMPLE.COM", "CRITTYCRIT", "AQAAAAIAAYagAAAAEPva+ZwvtQzESAgz/nIeZcxWIPjG3qh7C00Z259vwviBPtPh8tOKf5NDofxxHLiNHQ==", null, false, null, "747B3ED707B6453B90447F3A58053157", false, "crittycrit" },
                    { "c6cb176b-fb25-4365-80af-ec885bc95a5e", 0, "Druid who turns into a bear at every opportunity.", "674199f1-e164-41b0-be55-7f2c79628d9e", new DateTime(2026, 2, 10, 10, 0, 0, 0, DateTimeKind.Utc), null, "Maya Kostova", "wildshape@example.com", true, false, null, "WILDSHAPE@EXAMPLE.COM", "WILDSHAPE", "AQAAAAIAAYagAAAAEJYdS/+GCf8SXd/SSpOMJzItDbIB87bMCgkEFA7R7OVJaGb/qOkCujW8CQx1qmODQg==", null, false, null, "40393523C5654DE29C61FDB41FF980D9", false, "wildshape" },
                    { "ccdc816f-2a5b-4777-88f8-83139ef0309f", 0, "Knows the rules better than the GM.", "b8a320ad-2f7f-4840-91ea-bdb9b62e9b92", new DateTime(2026, 2, 13, 10, 0, 0, 0, DateTimeKind.Utc), null, "Simon Baker", "rulesguru@example.com", true, false, null, "RULESGURU@EXAMPLE.COM", "RULESGURU", "AQAAAAIAAYagAAAAEEK9QUb6TQLUCbsBBTzvQ1kJ/gplmHVDlScOHprT7Q+fy5NRmfuLg1sbconZnaMBjQ==", null, false, null, "6E13BEE63F6141D5902DEAA6F23FF88E", false, "rulesguru" },
                    { "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef", 0, "Draws battle maps for the group.", "0646a735-0b4e-4d15-a57f-a1ac154ec831", new DateTime(2026, 2, 25, 10, 0, 0, 0, DateTimeKind.Utc), null, "Clara Fischer", "mapmaker@example.com", true, false, null, "MAPMAKER@EXAMPLE.COM", "MAPMAKER", "AQAAAAIAAYagAAAAEICD4S0/amq6nAszQa9NvfNDUvXyaMvahgUK0LEbv9+fKE0vTDJKH+QvJov9lvA6TQ==", null, false, null, "B12A3EB4CEEC4ACDBAA35675E87BA6BE", false, "mapmaker" },
                    { "cfe59db6-d4cb-4cc4-a9be-04bb0d7cb29d", 0, "I take the session notes so you don't have to.", "fc589462-6fe5-4e64-b15b-31d790b95e5c", new DateTime(2026, 1, 26, 10, 0, 0, 0, DateTimeKind.Utc), null, "Anna Weiss", "lorekeeper@example.com", true, false, null, "LOREKEEPER@EXAMPLE.COM", "LOREKEEPER", "AQAAAAIAAYagAAAAEIjl3x7IJTcHAyzRQYzvN+Pld/AaUfA9FflqC0Es9beisLunhaKCpihUu1WbWFJFvQ==", null, false, null, "EF89176806E94B1595385012D848757A", false, "lorekeeper" },
                    { "f2373206-0d78-4621-a317-c509fd28026e", 0, "Platform administrator.", "6a2bac48-d582-487f-a1fe-c75757101b4e", new DateTime(2026, 1, 5, 10, 0, 0, 0, DateTimeKind.Utc), null, "Admin", "admin@example.com", true, false, null, "ADMIN@EXAMPLE.COM", "ADMIN", "AQAAAAIAAYagAAAAEEvK9KCXvSRlF/R+lmpD0eb0dDx78hbF1bHBXClLPk1lzFKbClV3G+er2/sDPvklVQ==", null, false, null, "7821D289857B4ED4AD84A1A9F274C70D", false, "admin" },
                    { "f7f28138-d10f-4fe4-b92e-9b451a0a6112", 0, "Online GM, mostly evening sessions.", "70a30ebc-f50e-4603-b30a-da323ad66749", new DateTime(2026, 3, 3, 10, 0, 0, 0, DateTimeKind.Utc), null, "Rachel Adams", "questgiver@example.com", true, false, null, "QUESTGIVER@EXAMPLE.COM", "QUESTGIVER", "AQAAAAIAAYagAAAAEGkwfkdBUDs6iEaAcREtBOo9zIjgvX4029/TZXwRvtqeVk5GxVv+LvCY+wqvawohPA==", null, false, null, "FDE50F586C614E0E84E4FBF9FFA34E16", false, "questgiver" },
                    { "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c", 0, "Someone has to play the cleric.", "725b8dde-74b5-4e16-8e2d-3ae0716819fb", new DateTime(2026, 2, 28, 10, 0, 0, 0, DateTimeKind.Utc), null, "Ivan Petkov", "healbot@example.com", true, false, null, "HEALBOT@EXAMPLE.COM", "HEALBOT", "AQAAAAIAAYagAAAAED4pO7/NJwpXYd5B/MmO/HFyK31hzW0bqZSHbGUye7lxkA39LGbE+rQbGdGhO3C9jA==", null, false, null, "80BEE4F2B8FF492097E5F3C90A687453", false, "healbot" }
                });

            migrationBuilder.InsertData(
                table: "CampaignTags",
                columns: new[] { "Id", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { "0ec5c8b1-3d04-4383-856f-92bbf685fcd1", "Contains dark or adult themes.", true, "Mature Themes" },
                    { "17e7e995-2d9b-421a-aaec-13aeda8d35d5", "Focus on character interaction and dialogue.", true, "Roleplay Heavy" },
                    { "1bcd34e5-36de-4e81-922c-83ab88884b45", "Classic swords and sorcery.", true, "Fantasy" },
                    { "22b72e8c-3a7e-4791-8f14-41b0520b0ecf", "Uncharted lands, dungeons and ruins.", true, "Exploration" },
                    { "2bf68bf6-bf1d-4947-9074-09aa9f1a8858", "New players welcome, rules explained as we go.", true, "Beginner Friendly" },
                    { "3361fed9-4cde-49ba-937a-62e765b75f13", "Dread, mystery and things that go bump in the night.", true, "Horror" },
                    { "351e8469-cbef-4656-a244-13027be7ddc6", "Played over voice chat and virtual tabletop.", true, "Online" },
                    { "3fa3d12d-30a5-41ec-93bd-f709790e3657", "Played face to face at a table.", true, "In-Person" },
                    { "5a4c9d15-834e-40d4-8c25-7798f26dc9a9", "Ongoing campaign planned for many months.", true, "Long-Term" },
                    { "72c7de63-227b-43cf-bab1-78381458cfea", "Tactical battles take center stage.", true, "Combat Heavy" },
                    { "9c9dcf8f-ee42-4957-9c6f-f6b67aa7f329", "A complete story in a single session.", true, "One-Shot" },
                    { "abbd918e-0ed2-438f-a5c4-0fc51e2e8c8e", "Open world, players choose the direction.", true, "Sandbox" },
                    { "ce9f4607-69b8-436f-87f3-de62b3223ad3", "Factions, schemes and courtly drama.", true, "Political Intrigue" },
                    { "dac69657-0da8-403f-84ae-b22f795418a1", "Starships, aliens and advanced technology.", true, "Sci-Fi" },
                    { "e2c9f11b-ea88-4bd9-a446-d71c8d7db318", "Clues, investigations and twists.", true, "Mystery" }
                });

            migrationBuilder.InsertData(
                table: "Campaigns",
                columns: new[] { "Id", "CompletedAt", "CreatedAt", "CreatorId", "Description", "IsPublic", "MaxPlayers", "Name", "Status" },
                values: new object[] { "f2bbafab-da23-469a-b095-b12831b612d6", new DateTime(2026, 3, 13, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 25, 10, 0, 0, 0, DateTimeKind.Utc), null, "Hold the walls of Highmarch for thirty days against an orc warhost.", true, 5, "Siege of Highmarch", 2 });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "CreatedAt", "Description", "Name" },
                values: new object[,]
                {
                    { "0026d3ce-1d64-4af8-8b43-9f845db717f7", new DateTime(2026, 1, 14, 10, 0, 0, 0, DateTimeKind.Utc), "A blue crystal that stores arcane energy.", "Mana Crystal" },
                    { "0f4e268d-ecac-4e28-a050-88dd0864185c", new DateTime(2026, 1, 21, 10, 0, 0, 0, DateTimeKind.Utc), "Sharp, simple and dependable.", "Hunter's Dagger" },
                    { "22abfdd3-d965-427e-b1a6-634be2353d5e", new DateTime(2026, 1, 5, 10, 0, 0, 0, DateTimeKind.Utc), "Heavy but reliable protection.", "Chainmail" },
                    { "28c3b678-86ee-4d76-bd89-8668d48caad4", new DateTime(2026, 1, 9, 10, 0, 0, 0, DateTimeKind.Utc), "Lets the wearer notice what others miss.", "Amulet of Insight" },
                    { "3c279956-69b1-4e1e-b806-c6c44d311f70", new DateTime(2026, 1, 2, 10, 0, 0, 0, DateTimeKind.Utc), "A well-balanced steel blade.", "Longsword" },
                    { "3d6f9d64-7239-48e4-a69a-3a8d08f42f05", new DateTime(2026, 1, 18, 10, 0, 0, 0, DateTimeKind.Utc), "A carved wooden animal charm.", "Druidic Totem" },
                    { "3e4b20c4-c22c-4f45-ba95-23a3b333105f", new DateTime(2026, 1, 20, 10, 0, 0, 0, DateTimeKind.Utc), "Marks the wearer as a member of a noble house.", "Signet Ring" },
                    { "4ff5de11-d7c4-4bf7-a5f0-cb5a5e5905ff", new DateTime(2026, 1, 6, 10, 0, 0, 0, DateTimeKind.Utc), "Helps its wearer blend into darkness.", "Cloak of Shadows" },
                    { "510bcc38-91f6-42d1-816d-1b78ddc9fac6", new DateTime(2026, 1, 8, 10, 0, 0, 0, DateTimeKind.Utc), "A plain iron band that hums with life.", "Ring of Vitality" },
                    { "59eee640-1cd0-4841-be33-39f5e21daacc", new DateTime(2026, 1, 10, 10, 0, 0, 0, DateTimeKind.Utc), "Oversized gloves that grant tremendous strength.", "Gauntlets of Ogre Power" },
                    { "8d72e371-ad39-447f-a6a3-17c003848fc9", new DateTime(2026, 1, 7, 10, 0, 0, 0, DateTimeKind.Utc), "A silver sun pendant blessed by a high priest.", "Holy Symbol of Light" },
                    { "aabd673c-482c-4a65-a8cd-69a11f1dc2c9", new DateTime(2026, 1, 13, 10, 0, 0, 0, DateTimeKind.Utc), "A red, slightly fizzy liquid.", "Potion of Healing" },
                    { "b22002f4-dc89-46d2-9438-dd8a77b2dc10", new DateTime(2026, 1, 3, 10, 0, 0, 0, DateTimeKind.Utc), "Light and deadly accurate.", "Elven Longbow" },
                    { "b6c45f50-8142-4b9b-8d81-8a837ffc4dfe", new DateTime(2026, 1, 19, 10, 0, 0, 0, DateTimeKind.Utc), "Filled with notes in at least three languages.", "Spellbook of the Archmage" },
                    { "be7f8a5c-0d15-4e1a-8281-20bab3295390", new DateTime(2026, 1, 16, 10, 0, 0, 0, DateTimeKind.Utc), "A thin gold band set with a moonstone.", "Circlet of Wisdom" },
                    { "c4b3dfbe-1557-4b65-8c53-25796f29a603", new DateTime(2026, 1, 4, 10, 0, 0, 0, DateTimeKind.Utc), "Warm to the touch, crackles with fire.", "Staff of Embers" },
                    { "cb5f099c-aca2-4b94-a992-e170135d0ef5", new DateTime(2026, 1, 15, 10, 0, 0, 0, DateTimeKind.Utc), "A massive shield that covers the whole body.", "Tower Shield" },
                    { "d23433ed-7afe-4b87-bbd2-fbd465d2e479", new DateTime(2026, 1, 12, 10, 0, 0, 0, DateTimeKind.Utc), "Picks, files and a tiny mirror.", "Thieves' Tools" },
                    { "e012b215-35bd-4dab-8963-11cd19e26722", new DateTime(2026, 1, 11, 10, 0, 0, 0, DateTimeKind.Utc), "Its songs open doors and hearts alike.", "Lute of the Wanderer" },
                    { "fc9ac4aa-ff9f-4865-96fc-6c0b6b4714cc", new DateTime(2026, 1, 17, 10, 0, 0, 0, DateTimeKind.Utc), "Soft leather boots that never tire.", "Boots of Swiftness" }
                });

            migrationBuilder.InsertData(
                table: "Stats",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { "13828cf8-76ec-4356-82a0-f8e83a050e8a", "Perception and insight. Affects divine magic and awareness.", "Wisdom" },
                    { "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", "Magical energy available for casting spells.", "Mana" },
                    { "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", "Physical power. Affects melee damage and carrying capacity.", "Strength" },
                    { "ae8b38e7-f5a4-4615-8c61-a6a665b37921", "Total hit points the character can sustain.", "Health" },
                    { "e885fed5-7b71-4394-b9cb-a86dd5bad121", "Agility and reflexes. Affects ranged attacks and evasion.", "Dexterity" }
                });

            migrationBuilder.InsertData(
                table: "ArchetypeBaseStats",
                columns: new[] { "ArchetypeId", "AttributeId", "BaseValue" },
                values: new object[,]
                {
                    { "62554544-3427-4888-b586-2889602d1d77", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 10 },
                    { "62554544-3427-4888-b586-2889602d1d77", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 10 },
                    { "62554544-3427-4888-b586-2889602d1d77", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 16 },
                    { "62554544-3427-4888-b586-2889602d1d77", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 120 },
                    { "62554544-3427-4888-b586-2889602d1d77", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 12 },
                    { "6da3ee90-4755-43db-b385-1c17753a1cd0", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 13 },
                    { "6da3ee90-4755-43db-b385-1c17753a1cd0", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 120 },
                    { "6da3ee90-4755-43db-b385-1c17753a1cd0", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 8 },
                    { "6da3ee90-4755-43db-b385-1c17753a1cd0", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 60 },
                    { "6da3ee90-4755-43db-b385-1c17753a1cd0", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 12 },
                    { "7a48550e-dc0b-4b70-8327-a244546668ba", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 15 },
                    { "7a48550e-dc0b-4b70-8327-a244546668ba", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 40 },
                    { "7a48550e-dc0b-4b70-8327-a244546668ba", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 12 },
                    { "7a48550e-dc0b-4b70-8327-a244546668ba", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 90 },
                    { "7a48550e-dc0b-4b70-8327-a244546668ba", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 16 },
                    { "86f1c0df-49ec-4c24-a480-b2ae4868a6dd", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 10 },
                    { "86f1c0df-49ec-4c24-a480-b2ae4868a6dd", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 80 },
                    { "86f1c0df-49ec-4c24-a480-b2ae4868a6dd", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 9 },
                    { "86f1c0df-49ec-4c24-a480-b2ae4868a6dd", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 75 },
                    { "86f1c0df-49ec-4c24-a480-b2ae4868a6dd", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 14 },
                    { "8a65286d-3e7f-4675-a2e6-173ba41a6d6b", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 16 },
                    { "8a65286d-3e7f-4675-a2e6-173ba41a6d6b", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 85 },
                    { "8a65286d-3e7f-4675-a2e6-173ba41a6d6b", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 11 },
                    { "8a65286d-3e7f-4675-a2e6-173ba41a6d6b", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 85 },
                    { "8a65286d-3e7f-4675-a2e6-173ba41a6d6b", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 12 },
                    { "a3ef3d0b-34ec-4d55-87b4-ebcc89450185", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 12 },
                    { "a3ef3d0b-34ec-4d55-87b4-ebcc89450185", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 50 },
                    { "a3ef3d0b-34ec-4d55-87b4-ebcc89450185", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 15 },
                    { "a3ef3d0b-34ec-4d55-87b4-ebcc89450185", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 110 },
                    { "a3ef3d0b-34ec-4d55-87b4-ebcc89450185", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 10 },
                    { "be5c6a37-37d5-47e3-9f27-eaf664f44a0d", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 17 },
                    { "be5c6a37-37d5-47e3-9f27-eaf664f44a0d", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 90 },
                    { "be5c6a37-37d5-47e3-9f27-eaf664f44a0d", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 12 },
                    { "be5c6a37-37d5-47e3-9f27-eaf664f44a0d", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 95 },
                    { "be5c6a37-37d5-47e3-9f27-eaf664f44a0d", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 9 },
                    { "f7015789-0efa-4b3a-91f8-b9d7c3595830", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 11 },
                    { "f7015789-0efa-4b3a-91f8-b9d7c3595830", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 20 },
                    { "f7015789-0efa-4b3a-91f8-b9d7c3595830", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 10 },
                    { "f7015789-0efa-4b3a-91f8-b9d7c3595830", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 80 },
                    { "f7015789-0efa-4b3a-91f8-b9d7c3595830", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 17 }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "146d170c-eafd-4fcf-863b-f09a1f538c77" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "2a868a0a-ca9d-4ad7-9018-e8c4036e629b" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "5395dda5-7719-480c-affe-d7aedb5b9619" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "56a2c3fe-ca09-4c01-9858-849bcb90ae69" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "7bb839c8-22a2-416d-a0fe-677b60692e9c" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "7bfc376b-1c76-4a27-aacc-ecb04b5ad244" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "988e8c69-7699-43b7-a4f4-8e81dbfecb24" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "9a9b52bd-fda3-4770-97d3-1127aa2f84d5" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "a258d09f-4955-47cb-828a-bd1ba0002639" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "aff71647-ab27-43e7-a4fc-622a519b04b9" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "c59803da-e984-4774-b882-9bda4b49d18b" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "c6cb176b-fb25-4365-80af-ec885bc95a5e" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "ccdc816f-2a5b-4777-88f8-83139ef0309f" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "cfe59db6-d4cb-4cc4-a9be-04bb0d7cb29d" },
                    { "88ca61cc-e2ba-432a-82f9-8227baaef015", "f2373206-0d78-4621-a317-c509fd28026e" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "f7f28138-d10f-4fe4-b92e-9b451a0a6112" },
                    { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c" }
                });

            migrationBuilder.InsertData(
                table: "CampaignChatMessages",
                columns: new[] { "Id", "CampaignId", "Content", "SenderId", "SenderNameSnapshot", "SentAt" },
                values: new object[,]
                {
                    { "756dc51b-cf0e-4f05-950f-89ce3f4ab35a", "f2bbafab-da23-469a-b095-b12831b612d6", "Reminder: session starts at 19:00 sharp.", "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef", "Clara Fischer", new DateTime(2026, 1, 28, 15, 27, 0, 0, DateTimeKind.Utc) },
                    { "9f444aaf-3415-46a9-bffe-67949103cc53", "f2bbafab-da23-469a-b095-b12831b612d6", "That boss fight was insane last time.", "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef", "Clara Fischer", new DateTime(2026, 1, 29, 0, 33, 0, 0, DateTimeKind.Utc) },
                    { "f47a50ce-b959-46c1-967b-697d9f6bb57f", "f2bbafab-da23-469a-b095-b12831b612d6", "Who has the healing potions?", "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e", "Daniel Ivanov", new DateTime(2026, 1, 28, 13, 26, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "CampaignMembers",
                columns: new[] { "Id", "ArchetypeSnapshot", "AttributesSnapshot", "CampaignId", "CharacterId", "CharacterNameSnapshot", "JoinedAt", "LeftAt", "LevelSnapshot", "Role", "Status", "UserId", "UsernameSnapshot" },
                values: new object[] { "ca0b989f-a305-4a31-8567-9ae745873945", "Game Master", "{}", "f2bbafab-da23-469a-b095-b12831b612d6", null, "Game Master", new DateTime(2026, 1, 25, 10, 0, 0, 0, DateTimeKind.Utc), null, 0, 2, 1, null, "Deleted User" });

            migrationBuilder.InsertData(
                table: "CampaignTasks",
                columns: new[] { "Id", "CampaignId", "CompletedAt", "CreatedAt", "Description", "DueAt", "Status", "Title" },
                values: new object[,]
                {
                    { "8f932ed6-0c90-41b6-80fd-0c46e6bf4e91", "f2bbafab-da23-469a-b095-b12831b612d6", null, new DateTime(2026, 2, 24, 10, 0, 0, 0, DateTimeKind.Utc), "Sketch what your character remembers of the caves.", new DateTime(2026, 3, 10, 10, 0, 0, 0, DateTimeKind.Utc), 4, "Map the eastern caves" },
                    { "96261909-8498-4e50-a53d-ddedea463cce", "f2bbafab-da23-469a-b095-b12831b612d6", new DateTime(2026, 2, 18, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 13, 10, 0, 0, 0, DateTimeKind.Utc), "Vote in the chat for Friday or Saturday.", new DateTime(2026, 2, 19, 10, 0, 0, 0, DateTimeKind.Utc), 3, "Confirm availability for next session" },
                    { "f26f971e-e28e-483a-b46c-07ab7613c67f", "f2bbafab-da23-469a-b095-b12831b612d6", new DateTime(2026, 2, 2, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 30, 10, 0, 0, 0, DateTimeKind.Utc), "Apply the experience and loot from last session before we meet again.", new DateTime(2026, 2, 13, 10, 0, 0, 0, DateTimeKind.Utc), 3, "Update your character sheet" }
                });

            migrationBuilder.InsertData(
                table: "Campaigns",
                columns: new[] { "Id", "CompletedAt", "CreatedAt", "CreatorId", "Description", "IsPublic", "MaxPlayers", "Name", "Status" },
                values: new object[,]
                {
                    { "45b7639d-1e87-4333-8d72-1aa432e65985", null, new DateTime(2026, 8, 14, 10, 0, 0, 0, DateTimeKind.Utc), "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c", "Escort a caravan of pilgrims across a cursed desert to a forgotten temple.", true, 4, "Pilgrims of the Sun", 1 },
                    { "4dbeb0ae-6a3b-40a9-861a-970806a587a5", null, new DateTime(2026, 11, 5, 10, 0, 0, 0, DateTimeKind.Utc), "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef", "A new dungeon every week, beginner friendly and casual.", true, 6, "Dungeon Delvers Weekly", 0 },
                    { "5ae95d20-6215-4afc-86d4-7b29ff168698", null, new DateTime(2026, 10, 28, 10, 0, 0, 0, DateTimeKind.Utc), "988e8c69-7699-43b7-a4f4-8e81dbfecb24", "Every blood moon, someone in Ravenhollow disappears. This year it might be you.", true, 4, "Blood Moon Over Ravenhollow", 0 },
                    { "5c40eeb6-0083-4d03-9a90-55e47566d7ae", null, new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Utc), "ccdc816f-2a5b-4777-88f8-83139ef0309f", "Automatons in the city have begun acting on their own. Someone is pulling the strings.", true, 4, "The Clockwork Conspiracy", 1 },
                    { "779450e6-0525-4b96-8f27-db90df70b9d7", null, new DateTime(2026, 6, 11, 10, 0, 0, 0, DateTimeKind.Utc), "146d170c-eafd-4fcf-863b-f09a1f538c77", "A season of balls in the capital, where every smile hides a dagger.", true, 5, "Masquerade of Masks", 1 },
                    { "81cb9eb5-cfc8-4ddd-b997-21589165dca9", null, new DateTime(2026, 3, 1, 10, 0, 0, 0, DateTimeKind.Utc), "988e8c69-7699-43b7-a4f4-8e81dbfecb24", "The king is dead and the crown broken into five shards. Rival houses race to reunite it before winter.", true, 5, "The Shattered Crown", 1 },
                    { "a662e053-254f-4a2d-a87b-6e1bbbbabbdd", null, new DateTime(2026, 11, 12, 10, 0, 0, 0, DateTimeKind.Utc), "c6cb176b-fb25-4365-80af-ec885bc95a5e", "A gentle campaign about restoring a swamp village and befriending its spirits.", true, 5, "Spirits of the Fen", 0 },
                    { "b19551f9-2da2-4a07-9c5b-b30d13656888", null, new DateTime(2026, 3, 10, 10, 0, 0, 0, DateTimeKind.Utc), "7bb839c8-22a2-416d-a0fe-677b60692e9c", "An ancient forest is dying from the inside. The druids ask for help, but not everything in the woods wants to be saved.", true, 4, "Whispers of the Deepwood", 1 },
                    { "b5ac8e96-3713-44e7-8fda-3da43141cda4", null, new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e", "Students of a magical academy uncover why stars keep falling on the campus.", true, 4, "Starfall Academy", 0 },
                    { "c5280f4f-e897-42cc-884c-488e2c583e2f", null, new DateTime(2026, 5, 2, 10, 0, 0, 0, DateTimeKind.Utc), "56a2c3fe-ca09-4c01-9858-849bcb90ae69", "Retrace the steps of a vanished cartographer into the frozen north.", false, 4, "The Lost Expedition", 1 },
                    { "d5483d7e-0fab-41fe-8656-db2e04f18d30", new DateTime(2026, 5, 20, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 20, 10, 0, 0, 0, DateTimeKind.Utc), "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5", "A fallen order of knights seeks redemption by hunting the demon they once served.", true, 4, "Oathbreakers", 2 },
                    { "e3e281dd-ca0b-4f10-a9d9-38258152fbd1", null, new DateTime(2026, 10, 20, 10, 0, 0, 0, DateTimeKind.Utc), "f7f28138-d10f-4fe4-b92e-9b451a0a6112", "A derelict colony ship drifts back into known space, broadcasting a distress signal from 300 years ago.", true, 4, "Echoes of the Void", 0 },
                    { "e890519a-154b-4fa8-aab9-eca020621055", new DateTime(2026, 4, 3, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 15, 10, 0, 0, 0, DateTimeKind.Utc), "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e", "A crumbling tower full of traps, puzzles and a mage who refuses to die.", true, 4, "Tower of the Storm Mage", 2 },
                    { "f04a43aa-6170-4df0-905b-233f09680f86", null, new DateTime(2026, 2, 20, 10, 0, 0, 0, DateTimeKind.Utc), "aff71647-ab27-43e7-a4fc-622a519b04b9", "A sandbox campaign centered on a tavern at the crossroads of three kingdoms.", true, 6, "The Gilded Flagon Chronicles", 1 }
                });

            migrationBuilder.InsertData(
                table: "Characters",
                columns: new[] { "Id", "ArchetypeId", "AvailableStatPoints", "CreatedAt", "ExperiencePoints", "Level", "Name", "PortraitUrl", "UserId" },
                values: new object[,]
                {
                    { "37ee8c76-cec6-4506-8984-54064d598eb7", "62554544-3427-4888-b586-2889602d1d77", 4, new DateTime(2026, 1, 16, 10, 0, 0, 0, DateTimeKind.Utc), 7742, 8, "Garrick Stonefist", null, "988e8c69-7699-43b7-a4f4-8e81dbfecb24" },
                    { "39ffb601-e40e-481a-89d1-0af853d4009c", "a3ef3d0b-34ec-4d55-87b4-ebcc89450185", 3, new DateTime(2026, 2, 12, 10, 0, 0, 0, DateTimeKind.Utc), 4699, 5, "Astrid Valkyr", null, "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5" },
                    { "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "be5c6a37-37d5-47e3-9f27-eaf664f44a0d", 1, new DateTime(2026, 1, 24, 10, 0, 0, 0, DateTimeKind.Utc), 4361, 5, "Seraphine Dawn", null, "56a2c3fe-ca09-4c01-9858-849bcb90ae69" },
                    { "48725471-9d1c-43f4-939f-1c007393a169", "86f1c0df-49ec-4c24-a480-b2ae4868a6dd", 4, new DateTime(2026, 2, 23, 10, 0, 0, 0, DateTimeKind.Utc), 5738, 6, "Pip Tumbledown", null, "c59803da-e984-4774-b882-9bda4b49d18b" },
                    { "65163077-856e-441c-b693-fc10a5adf5df", "6da3ee90-4755-43db-b385-1c17753a1cd0", 4, new DateTime(2026, 2, 15, 10, 0, 0, 0, DateTimeKind.Utc), 3707, 4, "Mortimer Crow", null, "a258d09f-4955-47cb-828a-bd1ba0002639" },
                    { "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "f7015789-0efa-4b3a-91f8-b9d7c3595830", 0, new DateTime(2026, 2, 25, 10, 0, 0, 0, DateTimeKind.Utc), 6073, 7, "Nyx", null, "7bfc376b-1c76-4a27-aacc-ecb04b5ad244" },
                    { "77aa4528-eab4-4051-a274-4eae72e3ab08", "8a65286d-3e7f-4675-a2e6-173ba41a6d6b", 1, new DateTime(2026, 3, 13, 10, 0, 0, 0, DateTimeKind.Utc), 6306, 7, "Rowan Thistle", null, "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c" },
                    { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "62554544-3427-4888-b586-2889602d1d77", 2, new DateTime(2026, 2, 8, 10, 0, 0, 0, DateTimeKind.Utc), 4350, 5, "Borin Ironhide", null, "2a868a0a-ca9d-4ad7-9018-e8c4036e629b" },
                    { "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "a3ef3d0b-34ec-4d55-87b4-ebcc89450185", 1, new DateTime(2026, 2, 3, 10, 0, 0, 0, DateTimeKind.Utc), 1443, 2, "Thane Ashguard", null, "2a868a0a-ca9d-4ad7-9018-e8c4036e629b" },
                    { "7bed9681-2c6d-43b5-a7f6-20fe452348f6", "7a48550e-dc0b-4b70-8327-a244546668ba", 2, new DateTime(2026, 2, 24, 10, 0, 0, 0, DateTimeKind.Utc), 1456, 2, "Bramble", null, "c6cb176b-fb25-4365-80af-ec885bc95a5e" },
                    { "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "86f1c0df-49ec-4c24-a480-b2ae4868a6dd", 0, new DateTime(2026, 2, 21, 10, 0, 0, 0, DateTimeKind.Utc), 4680, 5, "Melody Silvertongue", null, "146d170c-eafd-4fcf-863b-f09a1f538c77" },
                    { "81e0e563-67c9-49d6-a77d-da9a56b53444", "f7015789-0efa-4b3a-91f8-b9d7c3595830", 1, new DateTime(2026, 1, 23, 10, 0, 0, 0, DateTimeKind.Utc), 5878, 6, "Grub the Unlucky", null, "5395dda5-7719-480c-affe-d7aedb5b9619" },
                    { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "6da3ee90-4755-43db-b385-1c17753a1cd0", 0, new DateTime(2026, 2, 14, 10, 0, 0, 0, DateTimeKind.Utc), 1266, 2, "Aldric the Grey", null, "cfe59db6-d4cb-4cc4-a9be-04bb0d7cb29d" },
                    { "9abd8b63-b98b-46f7-a523-de44ce70e38f", "86f1c0df-49ec-4c24-a480-b2ae4868a6dd", 0, new DateTime(2026, 3, 6, 10, 0, 0, 0, DateTimeKind.Utc), 4706, 5, "Old Barnaby", null, "aff71647-ab27-43e7-a4fc-622a519b04b9" },
                    { "a400933c-19ca-49af-bfbe-3b0abb1297d4", "f7015789-0efa-4b3a-91f8-b9d7c3595830", 2, new DateTime(2026, 2, 12, 10, 0, 0, 0, DateTimeKind.Utc), 3577, 4, "Vex Quickfingers", null, "9a9b52bd-fda3-4770-97d3-1127aa2f84d5" },
                    { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "6da3ee90-4755-43db-b385-1c17753a1cd0", 1, new DateTime(2026, 3, 12, 10, 0, 0, 0, DateTimeKind.Utc), 1536, 2, "Elara Moonshadow", null, "f7f28138-d10f-4fe4-b92e-9b451a0a6112" },
                    { "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "8a65286d-3e7f-4675-a2e6-173ba41a6d6b", 2, new DateTime(2026, 2, 18, 10, 0, 0, 0, DateTimeKind.Utc), 6157, 7, "Fern Oakenheart", null, "c6cb176b-fb25-4365-80af-ec885bc95a5e" },
                    { "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "8a65286d-3e7f-4675-a2e6-173ba41a6d6b", 3, new DateTime(2026, 1, 31, 10, 0, 0, 0, DateTimeKind.Utc), 4173, 5, "Isolde Nightbloom", null, "7bb839c8-22a2-416d-a0fe-677b60692e9c" },
                    { "b831ff08-eaab-4756-bec3-b1c1224585b0", "62554544-3427-4888-b586-2889602d1d77", 2, new DateTime(2026, 3, 4, 10, 0, 0, 0, DateTimeKind.Utc), 682, 1, "Kael Duskblade", null, "7bfc376b-1c76-4a27-aacc-ecb04b5ad244" },
                    { "bba84457-0286-4488-8260-686176d9e267", "be5c6a37-37d5-47e3-9f27-eaf664f44a0d", 3, new DateTime(2026, 2, 19, 10, 0, 0, 0, DateTimeKind.Utc), 2383, 3, "Cedric Lawson", null, "ccdc816f-2a5b-4777-88f8-83139ef0309f" },
                    { "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "6da3ee90-4755-43db-b385-1c17753a1cd0", 2, new DateTime(2026, 2, 18, 10, 0, 0, 0, DateTimeKind.Utc), 2274, 3, "Zephyr Stormborn", null, "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e" },
                    { "d00f9989-9d58-4ff2-a711-0685798c3490", "be5c6a37-37d5-47e3-9f27-eaf664f44a0d", 2, new DateTime(2026, 3, 5, 10, 0, 0, 0, DateTimeKind.Utc), 1021, 2, "Brother Anselm", null, "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c" },
                    { "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "7a48550e-dc0b-4b70-8327-a244546668ba", 3, new DateTime(2026, 3, 6, 10, 0, 0, 0, DateTimeKind.Utc), 1729, 2, "Wren Cartwright", null, "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef" },
                    { "ebedb21f-e5c4-4955-bf9b-6d0200928206", "7a48550e-dc0b-4b70-8327-a244546668ba", 4, new DateTime(2026, 1, 29, 10, 0, 0, 0, DateTimeKind.Utc), 7137, 8, "Lyra Swiftwind", null, "56a2c3fe-ca09-4c01-9858-849bcb90ae69" },
                    { "fa25dfe6-74e1-4613-9224-d5d8873d6f31", "a3ef3d0b-34ec-4d55-87b4-ebcc89450185", 0, new DateTime(2026, 1, 21, 10, 0, 0, 0, DateTimeKind.Utc), 2425, 3, "Hilda Brewbelly", null, "5395dda5-7719-480c-affe-d7aedb5b9619" }
                });

            migrationBuilder.InsertData(
                table: "ItemAttributeBonus",
                columns: new[] { "ItemId", "StatId", "BonusValue" },
                values: new object[,]
                {
                    { "0026d3ce-1d64-4af8-8b43-9f845db717f7", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 30 },
                    { "0f4e268d-ecac-4e28-a050-88dd0864185c", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 1 },
                    { "0f4e268d-ecac-4e28-a050-88dd0864185c", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 1 },
                    { "22abfdd3-d965-427e-b1a6-634be2353d5e", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 15 },
                    { "28c3b678-86ee-4d76-bd89-8668d48caad4", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 3 },
                    { "3c279956-69b1-4e1e-b806-c6c44d311f70", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 2 },
                    { "3d6f9d64-7239-48e4-a69a-3a8d08f42f05", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 1 },
                    { "3d6f9d64-7239-48e4-a69a-3a8d08f42f05", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 15 },
                    { "3e4b20c4-c22c-4f45-ba95-23a3b333105f", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 1 },
                    { "4ff5de11-d7c4-4bf7-a5f0-cb5a5e5905ff", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 2 },
                    { "510bcc38-91f6-42d1-816d-1b78ddc9fac6", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 25 },
                    { "59eee640-1cd0-4841-be33-39f5e21daacc", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 4 },
                    { "8d72e371-ad39-447f-a6a3-17c003848fc9", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 2 },
                    { "8d72e371-ad39-447f-a6a3-17c003848fc9", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 10 },
                    { "aabd673c-482c-4a65-a8cd-69a11f1dc2c9", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 10 },
                    { "b22002f4-dc89-46d2-9438-dd8a77b2dc10", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 3 },
                    { "b6c45f50-8142-4b9b-8d81-8a837ffc4dfe", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 25 },
                    { "be7f8a5c-0d15-4e1a-8281-20bab3295390", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 2 },
                    { "c4b3dfbe-1557-4b65-8c53-25796f29a603", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 20 },
                    { "cb5f099c-aca2-4b94-a992-e170135d0ef5", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 20 },
                    { "cb5f099c-aca2-4b94-a992-e170135d0ef5", "e885fed5-7b71-4394-b9cb-a86dd5bad121", -1 },
                    { "d23433ed-7afe-4b87-bbd2-fbd465d2e479", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 1 },
                    { "e012b215-35bd-4dab-8963-11cd19e26722", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 15 },
                    { "fc9ac4aa-ff9f-4865-96fc-6c0b6b4714cc", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 2 }
                });

            migrationBuilder.InsertData(
                table: "JournalEntries",
                columns: new[] { "Id", "AuthorId", "AuthorNameSnapshot", "CampaignId", "Content", "CreatedAt", "Title" },
                values: new object[,]
                {
                    { "3307dc38-66e3-4aba-b55d-be6cb7f8e5cb", "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef", "Clara Fischer", "f2bbafab-da23-469a-b095-b12831b612d6", "The party met at the crossroads inn and agreed to travel together. A hooded stranger paid for their drinks and vanished before anyone could ask why.", new DateTime(2026, 2, 9, 10, 0, 0, 0, DateTimeKind.Utc), "Session 1: Arrival" },
                    { "8b49e62a-36ca-44b1-b9a3-b80edfffb4b1", "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef", "Clara Fischer", "f2bbafab-da23-469a-b095-b12831b612d6", "We tried to sell the relic to the fence. It turned out to be a setup. Two of us spent the night in the city jail.", new DateTime(2026, 2, 19, 10, 0, 0, 0, DateTimeKind.Utc), "Session 4: A Deal Gone Wrong" }
                });

            migrationBuilder.InsertData(
                table: "Notification",
                columns: new[] { "Id", "CreatedAt", "IsRead", "Message", "UserId" },
                values: new object[,]
                {
                    { "19075493-ac77-4a4c-93c2-2a8777e128fc", new DateTime(2026, 10, 30, 10, 0, 0, 0, DateTimeKind.Utc), false, "Sophie Lin applied to \"Blood Moon Over Ravenhollow\" with Lyra Swiftwind.", "988e8c69-7699-43b7-a4f4-8e81dbfecb24" },
                    { "1b46fadd-6124-4ee3-9e80-5af8337a46d0", new DateTime(2026, 10, 31, 10, 0, 0, 0, DateTimeKind.Utc), true, "Ivan Petkov applied to \"Echoes of the Void\" with Rowan Thistle.", "f7f28138-d10f-4fe4-b92e-9b451a0a6112" },
                    { "1f639be4-452c-45b3-a6f7-3f474f8c7f8e", new DateTime(2026, 3, 15, 10, 0, 0, 0, DateTimeKind.Utc), false, "New task assigned: \"Pick a starting item\".", "5395dda5-7719-480c-affe-d7aedb5b9619" },
                    { "20e31714-0b58-46c0-8128-22d5b285b4bb", new DateTime(2026, 11, 26, 10, 0, 0, 0, DateTimeKind.Utc), true, "Clara Fischer invited you to join \"Dungeon Delvers Weekly\".", "c59803da-e984-4774-b882-9bda4b49d18b" },
                    { "3503166d-7184-4e20-97eb-5e542c3b2ae4", new DateTime(2026, 11, 12, 10, 0, 0, 0, DateTimeKind.Utc), false, "Nina Horvat applied to \"Dungeon Delvers Weekly\" with Kael Duskblade.", "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef" },
                    { "38758817-83b6-4430-b09e-5e791c91c31f", new DateTime(2026, 12, 5, 10, 0, 0, 0, DateTimeKind.Utc), false, "Rachel Adams invited you to join \"Echoes of the Void\".", "ccdc816f-2a5b-4777-88f8-83139ef0309f" },
                    { "3cd83a0b-ddab-481a-9a87-00f538a1c8f8", new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), false, "Alex Morgan applied to \"Starfall Academy\" with Pip Tumbledown.", "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e" },
                    { "42774de7-af83-4ccf-84a7-bccbe19238fc", new DateTime(2026, 11, 9, 10, 0, 0, 0, DateTimeKind.Utc), false, "Elena Petrova applied to \"Blood Moon Over Ravenhollow\" with Isolde Nightbloom.", "988e8c69-7699-43b7-a4f4-8e81dbfecb24" },
                    { "4938da52-a846-4331-b32e-3271e938b0f6", new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), false, "Marcus Vale invited you to join \"The Shattered Crown\".", "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5" },
                    { "4beeb245-5712-4fba-ac86-2d4d02e158e6", new DateTime(2026, 11, 26, 10, 0, 0, 0, DateTimeKind.Utc), true, "Ivan Petkov invited you to join \"Pilgrims of the Sun\".", "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef" },
                    { "4c4ef73e-53d8-4b50-a1c1-513047c92ae7", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), true, "Ingrid Larsen applied to \"Spirits of the Fen\" with Astrid Valkyr.", "c6cb176b-fb25-4365-80af-ec885bc95a5e" },
                    { "4d3dddef-cf83-44db-9dae-9e15cce3e1c7", new DateTime(2026, 3, 27, 10, 0, 0, 0, DateTimeKind.Utc), false, "New task assigned: \"Confirm availability for next session\".", "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c" },
                    { "507a1e82-a12d-430c-bd2b-f9dc15615fbc", new DateTime(2026, 4, 6, 10, 0, 0, 0, DateTimeKind.Utc), true, "New task assigned: \"Update your character sheet\".", "5395dda5-7719-480c-affe-d7aedb5b9619" },
                    { "5a0c90ac-1dc2-4b6e-921b-702ad5e87c25", new DateTime(2026, 11, 3, 10, 0, 0, 0, DateTimeKind.Utc), true, "Simon Baker applied to \"Blood Moon Over Ravenhollow\" with Cedric Lawson.", "988e8c69-7699-43b7-a4f4-8e81dbfecb24" },
                    { "616d59dd-0ce9-423a-b4df-1e8facb1cfa1", new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Utc), false, "Lucia Moreno applied to \"Starfall Academy\" with Melody Silvertongue.", "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e" },
                    { "6fdbfa67-55dc-4b0a-8d50-c6fb7fefbf29", new DateTime(2026, 11, 24, 10, 0, 0, 0, DateTimeKind.Utc), false, "Sophie Lin invited you to join \"The Lost Expedition\".", "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c" },
                    { "70f79c72-0626-4a80-888d-2ced3b89fbff", new DateTime(2026, 4, 6, 10, 0, 0, 0, DateTimeKind.Utc), true, "New task assigned: \"Update your character sheet\".", "f7f28138-d10f-4fe4-b92e-9b451a0a6112" },
                    { "76097a6b-98e7-492d-9748-b5b5269fe324", new DateTime(2026, 3, 15, 10, 0, 0, 0, DateTimeKind.Utc), false, "New task assigned: \"Pick a starting item\".", "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e" },
                    { "7cb7dc8a-b24b-46e7-8379-060f92cca964", new DateTime(2026, 11, 7, 10, 0, 0, 0, DateTimeKind.Utc), false, "Ivan Petkov applied to \"Dungeon Delvers Weekly\" with Rowan Thistle.", "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef" },
                    { "8a6bc1f1-ffca-4247-930e-51e657971416", new DateTime(2026, 11, 29, 10, 0, 0, 0, DateTimeKind.Utc), false, "Elena Petrova invited you to join \"Whispers of the Deepwood\".", "ccdc816f-2a5b-4777-88f8-83139ef0309f" },
                    { "8e73b646-7ffd-4106-8426-2238810bb46e", new DateTime(2026, 11, 18, 10, 0, 0, 0, DateTimeKind.Utc), false, "Elena Petrova invited you to join \"Whispers of the Deepwood\".", "cfe59db6-d4cb-4cc4-a9be-04bb0d7cb29d" },
                    { "938590d6-a3a6-4d1e-91a4-42385a62a9e8", new DateTime(2026, 11, 1, 10, 0, 0, 0, DateTimeKind.Utc), true, "Ingrid Larsen applied to \"Echoes of the Void\" with Astrid Valkyr.", "f7f28138-d10f-4fe4-b92e-9b451a0a6112" },
                    { "96b0d46b-eabb-40bb-8a2a-a29ce6802696", new DateTime(2026, 12, 2, 10, 0, 0, 0, DateTimeKind.Utc), true, "Maya Kostova invited you to join \"Spirits of the Fen\".", "a258d09f-4955-47cb-828a-bd1ba0002639" },
                    { "98f063d6-8b14-4122-a3d2-d294ebde128b", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), true, "Georgi Dimitrov invited you to join \"The Gilded Flagon Chronicles\".", "c59803da-e984-4774-b882-9bda4b49d18b" },
                    { "99d7be5b-0c23-4fe4-ade7-932c7a232455", new DateTime(2026, 3, 27, 10, 0, 0, 0, DateTimeKind.Utc), false, "New task assigned: \"Confirm availability for next session\".", "7bfc376b-1c76-4a27-aacc-ecb04b5ad244" },
                    { "9c8ebc7e-161a-4a2a-96b6-d93805a18127", new DateTime(2026, 11, 22, 10, 0, 0, 0, DateTimeKind.Utc), false, "Sophie Lin applied to \"Starfall Academy\" with Seraphine Dawn.", "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e" },
                    { "aaa3c101-0e72-4283-bc74-79006179b864", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), false, "Lucia Moreno invited you to join \"Masquerade of Masks\".", "ccdc816f-2a5b-4777-88f8-83139ef0309f" },
                    { "ab3b0357-ea2c-4acf-8695-347a2a6001fc", new DateTime(2026, 11, 6, 10, 0, 0, 0, DateTimeKind.Utc), true, "Oliver Grant applied to \"Dungeon Delvers Weekly\" with Mortimer Crow.", "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef" },
                    { "ac16715b-2dd4-4bed-b0a4-6022f8712c1b", new DateTime(2026, 3, 11, 10, 0, 0, 0, DateTimeKind.Utc), false, "New task assigned: \"Choose a faction to support\".", "146d170c-eafd-4fcf-863b-f09a1f538c77" },
                    { "b286b204-7791-4197-bb6f-ad15672ab59e", new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), false, "Simon Baker invited you to join \"The Clockwork Conspiracy\".", "c6cb176b-fb25-4365-80af-ec885bc95a5e" },
                    { "b2b22cff-90bd-4c56-983d-742b070c3ace", new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), true, "Daniel Ivanov applied to \"Spirits of the Fen\" with Zephyr Stormborn.", "c6cb176b-fb25-4365-80af-ec885bc95a5e" },
                    { "bc895d5c-da61-4768-82c0-bd1866d7d516", new DateTime(2026, 3, 16, 10, 0, 0, 0, DateTimeKind.Utc), true, "New task assigned: \"Choose a faction to support\".", "a258d09f-4955-47cb-828a-bd1ba0002639" },
                    { "cb905fd0-83da-45d7-a759-1b292ad15f85", new DateTime(2026, 10, 23, 10, 0, 0, 0, DateTimeKind.Utc), true, "Elena Petrova applied to \"Echoes of the Void\" with Isolde Nightbloom.", "f7f28138-d10f-4fe4-b92e-9b451a0a6112" },
                    { "d4430214-de46-41ca-b983-1df76de43e86", new DateTime(2026, 3, 3, 10, 0, 0, 0, DateTimeKind.Utc), true, "New task assigned: \"Write a short backstory\".", "56a2c3fe-ca09-4c01-9858-849bcb90ae69" },
                    { "e775635d-5733-4008-9e9d-76a515394a43", new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), false, "Marcus Vale invited you to join \"Blood Moon Over Ravenhollow\".", "9a9b52bd-fda3-4770-97d3-1127aa2f84d5" },
                    { "e9683aca-ecc1-467a-b46e-02ab132eba14", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), false, "Daniel Ivanov invited you to join \"Starfall Academy\".", "ccdc816f-2a5b-4777-88f8-83139ef0309f" },
                    { "eb18616b-9e6a-45e6-a6df-8ea11d433602", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), true, "Marcus Vale invited you to join \"The Shattered Crown\".", "c6cb176b-fb25-4365-80af-ec885bc95a5e" },
                    { "f6deae13-ae1c-4c3b-b404-1d998f147902", new DateTime(2026, 11, 18, 10, 0, 0, 0, DateTimeKind.Utc), true, "Georgi Dimitrov invited you to join \"The Gilded Flagon Chronicles\".", "56a2c3fe-ca09-4c01-9858-849bcb90ae69" },
                    { "fe736c52-cf4d-4ab9-ba20-bbab73eda55a", new DateTime(2026, 11, 17, 10, 0, 0, 0, DateTimeKind.Utc), true, "Viktor Stoyanov applied to \"Spirits of the Fen\" with Thane Ashguard.", "c6cb176b-fb25-4365-80af-ec885bc95a5e" },
                    { "ffcf5eca-1894-416a-82ce-1277855742ba", new DateTime(2026, 3, 11, 10, 0, 0, 0, DateTimeKind.Utc), false, "New task assigned: \"Choose a faction to support\".", "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c" }
                });

            migrationBuilder.InsertData(
                table: "campaignTagAssignments",
                columns: new[] { "CampaignId", "CampaignTagId" },
                values: new object[,]
                {
                    { "f2bbafab-da23-469a-b095-b12831b612d6", "1bcd34e5-36de-4e81-922c-83ab88884b45" },
                    { "f2bbafab-da23-469a-b095-b12831b612d6", "72c7de63-227b-43cf-bab1-78381458cfea" }
                });

            migrationBuilder.InsertData(
                table: "CampaignApplications",
                columns: new[] { "Id", "AppliedAt", "CampaignId", "CharacterId", "Message", "UserId" },
                values: new object[,]
                {
                    { "082b02c3-631f-4818-8f41-d0e8e08d2c94", new DateTime(2026, 10, 30, 10, 0, 0, 0, DateTimeKind.Utc), "5ae95d20-6215-4afc-86d4-7b29ff168698", "ebedb21f-e5c4-4955-bf9b-6d0200928206", null, "56a2c3fe-ca09-4c01-9858-849bcb90ae69" },
                    { "13d6d8e6-e6bf-4c96-9d96-0d4c28dfb750", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), "a662e053-254f-4a2d-a87b-6e1bbbbabbdd", "39ffb601-e40e-481a-89d1-0af853d4009c", "Hi! I have been looking for a campaign like this for ages. My character would fit right in.", "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5" },
                    { "1d9d6a94-5d9d-476c-b088-bc7dc5be0896", new DateTime(2026, 11, 17, 10, 0, 0, 0, DateTimeKind.Utc), "a662e053-254f-4a2d-a87b-6e1bbbbabbdd", "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "My character has a personal grudge that ties into your setting nicely.", "2a868a0a-ca9d-4ad7-9018-e8c4036e629b" },
                    { "21808ace-78ad-4e3b-be6e-e5469637bd7e", new DateTime(2026, 11, 6, 10, 0, 0, 0, DateTimeKind.Utc), "4dbeb0ae-6a3b-40a9-861a-970806a587a5", "65163077-856e-441c-b693-fc10a5adf5df", "My character has a personal grudge that ties into your setting nicely.", "a258d09f-4955-47cb-828a-bd1ba0002639" },
                    { "24ea06c9-e33f-485a-99f7-18ea1538002c", new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), "a662e053-254f-4a2d-a87b-6e1bbbbabbdd", "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", null, "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e" },
                    { "4f4a29bd-0a90-46a4-a9a8-f056cb8e483f", new DateTime(2026, 11, 7, 10, 0, 0, 0, DateTimeKind.Utc), "4dbeb0ae-6a3b-40a9-861a-970806a587a5", "77aa4528-eab4-4051-a274-4eae72e3ab08", "Hi! I have been looking for a campaign like this for ages. My character would fit right in.", "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c" },
                    { "58263d81-8918-4103-95d4-a6817b3e138d", new DateTime(2026, 11, 12, 10, 0, 0, 0, DateTimeKind.Utc), "4dbeb0ae-6a3b-40a9-861a-970806a587a5", "b831ff08-eaab-4756-bec3-b1c1224585b0", "Experienced player, available most weekday evenings.", "7bfc376b-1c76-4a27-aacc-ecb04b5ad244" },
                    { "86694397-a1be-459e-8bf6-55f7bfc4a20e", new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), "b5ac8e96-3713-44e7-8fda-3da43141cda4", "48725471-9d1c-43f4-939f-1c007393a169", "Love the premise. I can adapt the backstory to your world if needed.", "c59803da-e984-4774-b882-9bda4b49d18b" },
                    { "9040f67b-090b-490f-85e6-33cd99a95f68", new DateTime(2026, 11, 1, 10, 0, 0, 0, DateTimeKind.Utc), "e3e281dd-ca0b-4f10-a9d9-38258152fbd1", "39ffb601-e40e-481a-89d1-0af853d4009c", "I play support characters and enjoy roleplay-heavy tables.", "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5" },
                    { "94cd4a52-6a1a-4709-910e-d4eae5e65001", new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Utc), "b5ac8e96-3713-44e7-8fda-3da43141cda4", "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "I play support characters and enjoy roleplay-heavy tables.", "146d170c-eafd-4fcf-863b-f09a1f538c77" },
                    { "abdc2992-ced6-472b-9b4e-a051f725c093", new DateTime(2026, 11, 9, 10, 0, 0, 0, DateTimeKind.Utc), "5ae95d20-6215-4afc-86d4-7b29ff168698", "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "Hi! I have been looking for a campaign like this for ages. My character would fit right in.", "7bb839c8-22a2-416d-a0fe-677b60692e9c" },
                    { "b619a6f0-d323-42cb-830d-a89a636ca4b8", new DateTime(2026, 10, 31, 10, 0, 0, 0, DateTimeKind.Utc), "e3e281dd-ca0b-4f10-a9d9-38258152fbd1", "77aa4528-eab4-4051-a274-4eae72e3ab08", "Hi! I have been looking for a campaign like this for ages. My character would fit right in.", "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c" },
                    { "ba6cffd0-0c5b-45a2-97a6-df03cb44ebd6", new DateTime(2026, 11, 3, 10, 0, 0, 0, DateTimeKind.Utc), "5ae95d20-6215-4afc-86d4-7b29ff168698", "bba84457-0286-4488-8260-686176d9e267", "I play support characters and enjoy roleplay-heavy tables.", "ccdc816f-2a5b-4777-88f8-83139ef0309f" },
                    { "d097795e-285c-46f9-9890-aa3828ff35b2", new DateTime(2026, 10, 23, 10, 0, 0, 0, DateTimeKind.Utc), "e3e281dd-ca0b-4f10-a9d9-38258152fbd1", "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", null, "7bb839c8-22a2-416d-a0fe-677b60692e9c" },
                    { "e4953508-a4a4-4bde-9df1-d4677320e777", new DateTime(2026, 11, 22, 10, 0, 0, 0, DateTimeKind.Utc), "b5ac8e96-3713-44e7-8fda-3da43141cda4", "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "Love the premise. I can adapt the backstory to your world if needed.", "56a2c3fe-ca09-4c01-9858-849bcb90ae69" }
                });

            migrationBuilder.InsertData(
                table: "CampaignChatMessages",
                columns: new[] { "Id", "CampaignId", "Content", "SenderId", "SenderNameSnapshot", "SentAt" },
                values: new object[,]
                {
                    { "022fe260-dab6-44bb-9d79-10121df5db1d", "e890519a-154b-4fa8-aab9-eca020621055", "Hey everyone, are we still on for Friday?", "c6cb176b-fb25-4365-80af-ec885bc95a5e", "Maya Kostova", new DateTime(2026, 2, 18, 19, 28, 0, 0, DateTimeKind.Utc) },
                    { "02ba951e-4c6b-4eb1-9565-f72009e7cada", "f04a43aa-6170-4df0-905b-233f09680f86", "Absolutely not.", "aff71647-ab27-43e7-a4fc-622a519b04b9", "Georgi Dimitrov", new DateTime(2026, 2, 23, 16, 48, 0, 0, DateTimeKind.Utc) },
                    { "0341668a-ba03-4b1a-97fb-b7ff7c806f5d", "e890519a-154b-4fa8-aab9-eca020621055", "Hey everyone, are we still on for Friday?", "c6cb176b-fb25-4365-80af-ec885bc95a5e", "Maya Kostova", new DateTime(2026, 2, 19, 3, 30, 0, 0, DateTimeKind.Utc) },
                    { "16d990a7-5b51-49fd-a13c-81a904ac5b72", "45b7639d-1e87-4333-8d72-1aa432e65985", "I might be 15 minutes late, start without me.", "146d170c-eafd-4fcf-863b-f09a1f538c77", "Lucia Moreno", new DateTime(2026, 8, 17, 19, 19, 0, 0, DateTimeKind.Utc) },
                    { "1d5aede9-6362-42f3-a0a0-8cd2597d0527", "e890519a-154b-4fa8-aab9-eca020621055", "Reminder: session starts at 19:00 sharp.", "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e", "Daniel Ivanov", new DateTime(2026, 2, 19, 6, 35, 0, 0, DateTimeKind.Utc) },
                    { "28b0e5c3-e829-444a-bd1e-496602e80827", "5c40eeb6-0083-4d03-9a90-55e47566d7ae", "I have an idea for the heist. DM me.", "ccdc816f-2a5b-4777-88f8-83139ef0309f", "Simon Baker", new DateTime(2026, 7, 4, 17, 33, 0, 0, DateTimeKind.Utc) },
                    { "2d9a8cc4-1fcf-4bc4-87e7-8d128286695a", "5c40eeb6-0083-4d03-9a90-55e47566d7ae", "I leveled up my character, check the sheet.", "56a2c3fe-ca09-4c01-9858-849bcb90ae69", "Sophie Lin", new DateTime(2026, 7, 5, 1, 50, 0, 0, DateTimeKind.Utc) },
                    { "3eae6876-45ae-474c-a25f-d537a5295ea6", "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "Should we trust the captain?", "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c", "Ivan Petkov", new DateTime(2026, 3, 5, 0, 46, 0, 0, DateTimeKind.Utc) },
                    { "510e0835-aab3-4a00-8ab6-3a3cfb5cb086", "c5280f4f-e897-42cc-884c-488e2c583e2f", "Thanks for running the game, that was great!", "7bfc376b-1c76-4a27-aacc-ecb04b5ad244", "Nina Horvat", new DateTime(2026, 5, 6, 2, 6, 0, 0, DateTimeKind.Utc) },
                    { "559457ea-9203-44b9-a418-b72215a47242", "b19551f9-2da2-4a07-9c5b-b30d13656888", "Can I bring a friend to watch next session?", "c6cb176b-fb25-4365-80af-ec885bc95a5e", "Maya Kostova", new DateTime(2026, 3, 13, 19, 50, 0, 0, DateTimeKind.Utc) },
                    { "55f5f368-5f94-4d5d-9c37-f80b556ad188", "5c40eeb6-0083-4d03-9a90-55e47566d7ae", "I leveled up my character, check the sheet.", "cfe59db6-d4cb-4cc4-a9be-04bb0d7cb29d", "Anna Weiss", new DateTime(2026, 7, 4, 12, 16, 0, 0, DateTimeKind.Utc) },
                    { "5612400b-e63c-41f8-b7bf-4d32343c96fe", "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "I have an idea for the heist. DM me.", "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c", "Ivan Petkov", new DateTime(2026, 3, 4, 14, 22, 0, 0, DateTimeKind.Utc) },
                    { "5a05be97-e02e-4339-824c-05f826e24922", "779450e6-0525-4b96-8f27-db90df70b9d7", "Did anyone write down the name of that merchant?", "c59803da-e984-4774-b882-9bda4b49d18b", "Alex Morgan", new DateTime(2026, 6, 14, 12, 45, 0, 0, DateTimeKind.Utc) },
                    { "5c89ee6a-74cc-47a8-bac9-63b232185a9d", "45b7639d-1e87-4333-8d72-1aa432e65985", "Friday works for me!", "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c", "Ivan Petkov", new DateTime(2026, 8, 18, 11, 32, 0, 0, DateTimeKind.Utc) },
                    { "69290af9-e0ce-4402-af4b-e9663f3b12fc", "e890519a-154b-4fa8-aab9-eca020621055", "Who has the healing potions?", "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e", "Daniel Ivanov", new DateTime(2026, 2, 18, 10, 43, 0, 0, DateTimeKind.Utc) },
                    { "6febade6-f319-45d4-ba4b-298ae4b84e62", "f04a43aa-6170-4df0-905b-233f09680f86", "That boss fight was insane last time.", "9a9b52bd-fda3-4770-97d3-1127aa2f84d5", "Peter Novak", new DateTime(2026, 2, 23, 15, 2, 0, 0, DateTimeKind.Utc) },
                    { "7ed62ce3-3429-420e-945f-c671cb42413b", "d5483d7e-0fab-41fe-8656-db2e04f18d30", "Sure, as long as they don't mind spoilers.", "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c", "Ivan Petkov", new DateTime(2026, 3, 23, 16, 55, 0, 0, DateTimeKind.Utc) },
                    { "83139f81-3e9c-4538-88b0-0ea7132404d0", "c5280f4f-e897-42cc-884c-488e2c583e2f", "Can I bring a friend to watch next session?", "988e8c69-7699-43b7-a4f4-8e81dbfecb24", "Marcus Vale", new DateTime(2026, 5, 6, 2, 43, 0, 0, DateTimeKind.Utc) },
                    { "8530997a-2443-424f-bd04-3a163ace59ec", "c5280f4f-e897-42cc-884c-488e2c583e2f", "I still can't believe you opened the cursed chest.", "988e8c69-7699-43b7-a4f4-8e81dbfecb24", "Marcus Vale", new DateTime(2026, 5, 5, 16, 32, 0, 0, DateTimeKind.Utc) },
                    { "884370ba-4561-41ce-86e7-e3dfc0b9584a", "b19551f9-2da2-4a07-9c5b-b30d13656888", "I might be 15 minutes late, start without me.", "5395dda5-7719-480c-affe-d7aedb5b9619", "Tom Hartley", new DateTime(2026, 3, 14, 9, 13, 0, 0, DateTimeKind.Utc) },
                    { "8dc69ce9-0dae-4c77-b879-3454ff07b030", "f04a43aa-6170-4df0-905b-233f09680f86", "Should we trust the captain?", "7bb839c8-22a2-416d-a0fe-677b60692e9c", "Elena Petrova", new DateTime(2026, 2, 23, 23, 43, 0, 0, DateTimeKind.Utc) },
                    { "937dfd3f-1afd-49f0-8375-4013a2bb3b54", "45b7639d-1e87-4333-8d72-1aa432e65985", "I leveled up my character, check the sheet.", "c6cb176b-fb25-4365-80af-ec885bc95a5e", "Maya Kostova", new DateTime(2026, 8, 18, 3, 17, 0, 0, DateTimeKind.Utc) },
                    { "937e94fd-7d6b-4e48-81e0-a2a60043385a", "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "Can we spend the first half hour shopping in town?", "146d170c-eafd-4fcf-863b-f09a1f538c77", "Lucia Moreno", new DateTime(2026, 3, 5, 6, 17, 0, 0, DateTimeKind.Utc) },
                    { "9756b576-b99a-4661-8779-23381b81580a", "f04a43aa-6170-4df0-905b-233f09680f86", "That boss fight was insane last time.", "aff71647-ab27-43e7-a4fc-622a519b04b9", "Georgi Dimitrov", new DateTime(2026, 2, 23, 23, 2, 0, 0, DateTimeKind.Utc) },
                    { "9c0844f4-c5c7-4df7-8854-24f7152665a6", "779450e6-0525-4b96-8f27-db90df70b9d7", "I still can't believe you opened the cursed chest.", "c59803da-e984-4774-b882-9bda4b49d18b", "Alex Morgan", new DateTime(2026, 6, 15, 5, 46, 0, 0, DateTimeKind.Utc) },
                    { "a4dbbf3e-3701-4cfe-9218-f836f9f34f03", "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "That boss fight was insane last time.", "7bfc376b-1c76-4a27-aacc-ecb04b5ad244", "Nina Horvat", new DateTime(2026, 3, 4, 16, 10, 0, 0, DateTimeKind.Utc) },
                    { "a535c969-5d4b-481b-b679-72e6f84dd94f", "b19551f9-2da2-4a07-9c5b-b30d13656888", "I still can't believe you opened the cursed chest.", "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e", "Daniel Ivanov", new DateTime(2026, 3, 14, 5, 5, 0, 0, DateTimeKind.Utc) },
                    { "af1231b8-0299-41b4-bd40-bada4718838a", "d5483d7e-0fab-41fe-8656-db2e04f18d30", "I have an idea for the heist. DM me.", "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5", "Ingrid Larsen", new DateTime(2026, 3, 24, 2, 39, 0, 0, DateTimeKind.Utc) },
                    { "c505b762-bc9d-4b8c-8074-d257676adbf7", "c5280f4f-e897-42cc-884c-488e2c583e2f", "Absolutely not.", "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef", "Clara Fischer", new DateTime(2026, 5, 6, 12, 43, 0, 0, DateTimeKind.Utc) },
                    { "cbe44c4e-3565-4486-9f33-443848c4b5cf", "d5483d7e-0fab-41fe-8656-db2e04f18d30", "Can we spend the first half hour shopping in town?", "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5", "Ingrid Larsen", new DateTime(2026, 3, 24, 6, 37, 0, 0, DateTimeKind.Utc) },
                    { "d2c54963-ef1b-4575-bb8f-3af89833a4f1", "779450e6-0525-4b96-8f27-db90df70b9d7", "I still can't believe you opened the cursed chest.", "56a2c3fe-ca09-4c01-9858-849bcb90ae69", "Sophie Lin", new DateTime(2026, 6, 14, 23, 17, 0, 0, DateTimeKind.Utc) },
                    { "d48663cb-4e64-4a8b-9f31-eedacbebc7b8", "b19551f9-2da2-4a07-9c5b-b30d13656888", "I leveled up my character, check the sheet.", "f7f28138-d10f-4fe4-b92e-9b451a0a6112", "Rachel Adams", new DateTime(2026, 3, 14, 13, 15, 0, 0, DateTimeKind.Utc) },
                    { "f936da1d-48d8-4d29-892a-3b226fb60ef1", "779450e6-0525-4b96-8f27-db90df70b9d7", "That boss fight was insane last time.", "146d170c-eafd-4fcf-863b-f09a1f538c77", "Lucia Moreno", new DateTime(2026, 6, 14, 20, 12, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "CampaignInvitations",
                columns: new[] { "Id", "CampaignId", "CreatedAt", "ExpiresAt", "InvitedByUserId", "InvitedUserId" },
                values: new object[,]
                {
                    { "02e228da-9933-4593-81f4-02b5b8de5b77", "a662e053-254f-4a2d-a87b-6e1bbbbabbdd", new DateTime(2026, 12, 2, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 9, 10, 0, 0, 0, DateTimeKind.Utc), "c6cb176b-fb25-4365-80af-ec885bc95a5e", "a258d09f-4955-47cb-828a-bd1ba0002639" },
                    { "1787b6a7-7fa9-4724-ac3f-e3a3c711f8e9", "5ae95d20-6215-4afc-86d4-7b29ff168698", new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), "988e8c69-7699-43b7-a4f4-8e81dbfecb24", "9a9b52bd-fda3-4770-97d3-1127aa2f84d5" },
                    { "527f07c4-7584-4183-bcb5-bad9f4443b67", "81cb9eb5-cfc8-4ddd-b997-21589165dca9", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), "988e8c69-7699-43b7-a4f4-8e81dbfecb24", "c6cb176b-fb25-4365-80af-ec885bc95a5e" },
                    { "68cc3caa-424a-45cf-977a-fbaada05ef1b", "779450e6-0525-4b96-8f27-db90df70b9d7", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 10, 0, 0, 0, DateTimeKind.Utc), "146d170c-eafd-4fcf-863b-f09a1f538c77", "ccdc816f-2a5b-4777-88f8-83139ef0309f" },
                    { "787e34ee-ee5b-438a-98de-f3c250b27a19", "e3e281dd-ca0b-4f10-a9d9-38258152fbd1", new DateTime(2026, 12, 5, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 12, 10, 0, 0, 0, DateTimeKind.Utc), "f7f28138-d10f-4fe4-b92e-9b451a0a6112", "ccdc816f-2a5b-4777-88f8-83139ef0309f" },
                    { "842176c8-2cbf-4f97-b753-3afcf16e7aaf", "f04a43aa-6170-4df0-905b-233f09680f86", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), "aff71647-ab27-43e7-a4fc-622a519b04b9", "c59803da-e984-4774-b882-9bda4b49d18b" },
                    { "86dde4e4-9e12-4663-aea1-d953478c63a7", "b19551f9-2da2-4a07-9c5b-b30d13656888", new DateTime(2026, 11, 18, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), "7bb839c8-22a2-416d-a0fe-677b60692e9c", "cfe59db6-d4cb-4cc4-a9be-04bb0d7cb29d" },
                    { "8a413ba0-19dd-40c7-a028-3b56100756b2", "45b7639d-1e87-4333-8d72-1aa432e65985", new DateTime(2026, 11, 26, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c", "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef" },
                    { "8c581454-579f-4743-8d80-ab5236dccc1f", "4dbeb0ae-6a3b-40a9-861a-970806a587a5", new DateTime(2026, 11, 26, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef", "c59803da-e984-4774-b882-9bda4b49d18b" },
                    { "a2a4434b-771d-4bbd-b824-0ab493e660dd", "81cb9eb5-cfc8-4ddd-b997-21589165dca9", new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 2, 10, 0, 0, 0, DateTimeKind.Utc), "988e8c69-7699-43b7-a4f4-8e81dbfecb24", "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5" },
                    { "a2d5bc50-ee48-46f9-82ab-edc6b6385716", "f04a43aa-6170-4df0-905b-233f09680f86", new DateTime(2026, 11, 18, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), "aff71647-ab27-43e7-a4fc-622a519b04b9", "56a2c3fe-ca09-4c01-9858-849bcb90ae69" },
                    { "b72354fb-7bd3-44a4-8fd4-220d04690112", "c5280f4f-e897-42cc-884c-488e2c583e2f", new DateTime(2026, 11, 24, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), "56a2c3fe-ca09-4c01-9858-849bcb90ae69", "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c" },
                    { "cc07d0e9-707b-425f-ad88-73efc69a2381", "5c40eeb6-0083-4d03-9a90-55e47566d7ae", new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 27, 10, 0, 0, 0, DateTimeKind.Utc), "ccdc816f-2a5b-4777-88f8-83139ef0309f", "c6cb176b-fb25-4365-80af-ec885bc95a5e" },
                    { "f06f49a2-23c2-432f-be78-410e1a0b5d6b", "b5ac8e96-3713-44e7-8fda-3da43141cda4", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 10, 0, 0, 0, DateTimeKind.Utc), "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e", "ccdc816f-2a5b-4777-88f8-83139ef0309f" },
                    { "fa7c6d99-4d58-4d73-b48c-67bf9d575bf0", "b19551f9-2da2-4a07-9c5b-b30d13656888", new DateTime(2026, 11, 29, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 6, 10, 0, 0, 0, DateTimeKind.Utc), "7bb839c8-22a2-416d-a0fe-677b60692e9c", "ccdc816f-2a5b-4777-88f8-83139ef0309f" }
                });

            migrationBuilder.InsertData(
                table: "CampaignMembers",
                columns: new[] { "Id", "ArchetypeSnapshot", "AttributesSnapshot", "CampaignId", "CharacterId", "CharacterNameSnapshot", "JoinedAt", "LeftAt", "LevelSnapshot", "Role", "Status", "UserId", "UsernameSnapshot" },
                values: new object[,]
                {
                    { "00656682-c127-4b47-8d59-d04bfa5b0dcd", "Mage", "{\"Strength\":8,\"Dexterity\":14,\"Wisdom\":15,\"Health\":63,\"Mana\":123}", "a662e053-254f-4a2d-a87b-6e1bbbbabbdd", "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "Elara Moonshadow", new DateTime(2026, 11, 17, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, 1, 1, "f7f28138-d10f-4fe4-b92e-9b451a0a6112", "questgiver" },
                    { "0345bff9-6d82-4f17-a7b3-c2404643681f", "Rogue", "{\"Strength\":11,\"Dexterity\":20,\"Wisdom\":11,\"Health\":122,\"Mana\":62}", "a662e053-254f-4a2d-a87b-6e1bbbbabbdd", "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "Nyx", new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Utc), null, 7, 1, 1, "7bfc376b-1c76-4a27-aacc-ecb04b5ad244", "shadowstep" },
                    { "051a2f31-2f6e-40df-9be8-a34796c4de58", "Bard", "{\"Strength\":13,\"Dexterity\":15,\"Wisdom\":13,\"Health\":95,\"Mana\":96}", "779450e6-0525-4b96-8f27-db90df70b9d7", "9abd8b63-b98b-46f7-a523-de44ce70e38f", "Old Barnaby", new DateTime(2026, 6, 19, 10, 0, 0, 0, DateTimeKind.Utc), null, 5, 1, 1, "aff71647-ab27-43e7-a4fc-622a519b04b9", "tavernkeep" },
                    { "0c6ae536-3163-480d-a733-40b085b5a956", "Game Master", "{}", "b5ac8e96-3713-44e7-8fda-3da43141cda4", null, "Game Master", new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, 0, 2, 1, "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e", "stormcaller" },
                    { "10c25d66-eb3a-4089-a7c5-828e2f088635", "Rogue", "{\"Strength\":14,\"Dexterity\":20,\"Wisdom\":15,\"Health\":104,\"Mana\":44}", "d5483d7e-0fab-41fe-8656-db2e04f18d30", "a400933c-19ca-49af-bfbe-3b0abb1297d4", "Vex Quickfingers", new DateTime(2026, 3, 22, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 6, 10, 0, 0, 0, DateTimeKind.Utc), 4, 1, 2, "9a9b52bd-fda3-4770-97d3-1127aa2f84d5", "sneakypete" },
                    { "12fac003-7312-4347-b01a-8f869526b576", "Druid", "{\"Strength\":14,\"Dexterity\":12,\"Wisdom\":18,\"Health\":109,\"Mana\":103}", "5c40eeb6-0083-4d03-9a90-55e47566d7ae", "77aa4528-eab4-4051-a274-4eae72e3ab08", "Rowan Thistle", new DateTime(2026, 7, 9, 10, 0, 0, 0, DateTimeKind.Utc), null, 7, 1, 1, "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c", "healbot" },
                    { "1f5aae59-30a1-4a46-b121-263c71002bc3", "Ranger", "{\"Strength\":16,\"Dexterity\":18,\"Wisdom\":15,\"Health\":118,\"Mana\":89}", "5c40eeb6-0083-4d03-9a90-55e47566d7ae", "ebedb21f-e5c4-4955-bf9b-6d0200928206", "Lyra Swiftwind", new DateTime(2026, 7, 4, 10, 0, 0, 0, DateTimeKind.Utc), null, 8, 1, 1, "56a2c3fe-ca09-4c01-9858-849bcb90ae69", "elvenarcher" },
                    { "22866373-a764-4535-a4d1-087c2ec29233", "Druid", "{\"Strength\":14,\"Dexterity\":12,\"Wisdom\":18,\"Health\":109,\"Mana\":103}", "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "77aa4528-eab4-4051-a274-4eae72e3ab08", "Rowan Thistle", new DateTime(2026, 3, 5, 10, 0, 0, 0, DateTimeKind.Utc), null, 7, 1, 1, "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c", "healbot" },
                    { "243a7e78-bc02-47a3-b5b1-e724ed62a43d", "Paladin", "{\"Strength\":19,\"Dexterity\":14,\"Wisdom\":16,\"Health\":142,\"Mana\":82}", "5c40eeb6-0083-4d03-9a90-55e47566d7ae", "39ffb601-e40e-481a-89d1-0af853d4009c", "Astrid Valkyr", new DateTime(2026, 7, 6, 10, 0, 0, 0, DateTimeKind.Utc), null, 5, 1, 1, "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5", "shieldmaiden" },
                    { "2c8af232-9043-406d-9926-83c560cbe79f", "Mage", "{\"Strength\":12,\"Dexterity\":13,\"Wisdom\":16,\"Health\":69,\"Mana\":144}", "e890519a-154b-4fa8-aab9-eca020621055", "65163077-856e-441c-b693-fc10a5adf5df", "Mortimer Crow", new DateTime(2026, 2, 21, 10, 0, 0, 0, DateTimeKind.Utc), null, 4, 1, 1, "a258d09f-4955-47cb-828a-bd1ba0002639", "necrofan" },
                    { "2d70438b-2d72-4839-b268-25a396ddacd7", "Bard", "{\"Strength\":13,\"Dexterity\":15,\"Wisdom\":13,\"Health\":95,\"Mana\":96}", "45b7639d-1e87-4333-8d72-1aa432e65985", "9abd8b63-b98b-46f7-a523-de44ce70e38f", "Old Barnaby", new DateTime(2026, 8, 18, 10, 0, 0, 0, DateTimeKind.Utc), null, 5, 1, 1, "aff71647-ab27-43e7-a4fc-622a519b04b9", "tavernkeep" },
                    { "2e8e8bb7-dd43-432c-8d53-1d14c00d9be9", "Mage", "{\"Strength\":8,\"Dexterity\":14,\"Wisdom\":15,\"Health\":63,\"Mana\":123}", "b19551f9-2da2-4a07-9c5b-b30d13656888", "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "Elara Moonshadow", new DateTime(2026, 3, 14, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, 1, 1, "f7f28138-d10f-4fe4-b92e-9b451a0a6112", "questgiver" },
                    { "395b3385-3de8-4511-85d4-cc7e710e79c5", "Rogue", "{\"Strength\":13,\"Dexterity\":19,\"Wisdom\":11,\"Health\":115,\"Mana\":40}", "45b7639d-1e87-4333-8d72-1aa432e65985", "81e0e563-67c9-49d6-a77d-da9a56b53444", "Grub the Unlucky", new DateTime(2026, 8, 19, 10, 0, 0, 0, DateTimeKind.Utc), null, 6, 1, 1, "5395dda5-7719-480c-affe-d7aedb5b9619", "dicegoblin" },
                    { "4af4572f-72ec-4e76-9e34-a471bdfa34e9", "Game Master", "{}", "45b7639d-1e87-4333-8d72-1aa432e65985", null, "Game Master", new DateTime(2026, 8, 14, 10, 0, 0, 0, DateTimeKind.Utc), null, 0, 2, 1, "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c", "healbot" },
                    { "4ebe168a-85c1-429a-98bb-23d43bbfa43f", "Warrior", "{\"Strength\":20,\"Dexterity\":14,\"Wisdom\":10,\"Health\":155,\"Mana\":45}", "c5280f4f-e897-42cc-884c-488e2c583e2f", "37ee8c76-cec6-4506-8984-54064d598eb7", "Garrick Stonefist", new DateTime(2026, 5, 7, 10, 0, 0, 0, DateTimeKind.Utc), null, 8, 1, 1, "988e8c69-7699-43b7-a4f4-8e81dbfecb24", "dragonlord88" },
                    { "50471d80-099c-44ee-ba03-5edbc6be7b6a", "Warrior", "{\"Strength\":17,\"Dexterity\":16,\"Wisdom\":14,\"Health\":136,\"Mana\":30}", "c5280f4f-e897-42cc-884c-488e2c583e2f", "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "Borin Ironhide", new DateTime(2026, 5, 8, 10, 0, 0, 0, DateTimeKind.Utc), null, 5, 1, 1, "2a868a0a-ca9d-4ad7-9018-e8c4036e629b", "ironhide" },
                    { "55577485-dda0-4425-878e-2314910de3e9", "Paladin", "{\"Strength\":16,\"Dexterity\":10,\"Wisdom\":12,\"Health\":113,\"Mana\":56}", "4dbeb0ae-6a3b-40a9-861a-970806a587a5", "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "Thane Ashguard", new DateTime(2026, 11, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, 1, 1, "2a868a0a-ca9d-4ad7-9018-e8c4036e629b", "ironhide" },
                    { "5bec6f2e-f2ff-44c8-b05c-22f053901188", "Druid", "{\"Strength\":11,\"Dexterity\":12,\"Wisdom\":16,\"Health\":127,\"Mana\":115}", "b19551f9-2da2-4a07-9c5b-b30d13656888", "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "Fern Oakenheart", new DateTime(2026, 3, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, 7, 1, 1, "c6cb176b-fb25-4365-80af-ec885bc95a5e", "wildshape" },
                    { "604ac9a0-db70-49b9-8cf0-f10415a71180", "Cleric", "{\"Strength\":14,\"Dexterity\":11,\"Wisdom\":20,\"Health\":107,\"Mana\":110}", "f2bbafab-da23-469a-b095-b12831b612d6", "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "Seraphine Dawn", new DateTime(2026, 2, 2, 10, 0, 0, 0, DateTimeKind.Utc), null, 5, 1, 1, "56a2c3fe-ca09-4c01-9858-849bcb90ae69", "elvenarcher" },
                    { "62c3cefd-0b0b-4389-9fa8-58ee791942b3", "Cleric", "{\"Strength\":14,\"Dexterity\":11,\"Wisdom\":20,\"Health\":107,\"Mana\":110}", "779450e6-0525-4b96-8f27-db90df70b9d7", "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "Seraphine Dawn", new DateTime(2026, 6, 17, 10, 0, 0, 0, DateTimeKind.Utc), null, 5, 1, 1, "56a2c3fe-ca09-4c01-9858-849bcb90ae69", "elvenarcher" },
                    { "6bccb580-6dea-42ed-8307-e7c8f7cdcc8e", "Ranger", "{\"Strength\":14,\"Dexterity\":16,\"Wisdom\":16,\"Health\":97,\"Mana\":45}", "e890519a-154b-4fa8-aab9-eca020621055", "7bed9681-2c6d-43b5-a7f6-20fe452348f6", "Bramble", new DateTime(2026, 2, 22, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, 1, 1, "c6cb176b-fb25-4365-80af-ec885bc95a5e", "wildshape" },
                    { "6c0f3eca-21c5-4f39-aba5-7af239d623a9", "Paladin", "{\"Strength\":19,\"Dexterity\":14,\"Wisdom\":16,\"Health\":142,\"Mana\":82}", "5ae95d20-6215-4afc-86d4-7b29ff168698", "39ffb601-e40e-481a-89d1-0af853d4009c", "Astrid Valkyr", new DateTime(2026, 10, 31, 10, 0, 0, 0, DateTimeKind.Utc), null, 5, 1, 1, "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5", "shieldmaiden" },
                    { "6c293956-4910-4e72-b86e-a7319f6ba56d", "Rogue", "{\"Strength\":11,\"Dexterity\":20,\"Wisdom\":11,\"Health\":122,\"Mana\":62}", "c5280f4f-e897-42cc-884c-488e2c583e2f", "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "Nyx", new DateTime(2026, 5, 5, 10, 0, 0, 0, DateTimeKind.Utc), null, 7, 1, 1, "7bfc376b-1c76-4a27-aacc-ecb04b5ad244", "shadowstep" },
                    { "7122674b-e34c-4b6a-9322-27e0af2e3ca1", "Mage", "{\"Strength\":8,\"Dexterity\":12,\"Wisdom\":13,\"Health\":65,\"Mana\":123}", "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "Aldric the Grey", new DateTime(2026, 3, 4, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 20, 10, 0, 0, 0, DateTimeKind.Utc), 2, 1, 2, "cfe59db6-d4cb-4cc4-a9be-04bb0d7cb29d", "lorekeeper" },
                    { "77220d5b-c78e-4fb4-b64f-70d4f8e4701c", "Ranger", "{\"Strength\":16,\"Dexterity\":18,\"Wisdom\":15,\"Health\":118,\"Mana\":89}", "e890519a-154b-4fa8-aab9-eca020621055", "ebedb21f-e5c4-4955-bf9b-6d0200928206", "Lyra Swiftwind", new DateTime(2026, 2, 16, 10, 0, 0, 0, DateTimeKind.Utc), null, 8, 1, 1, "56a2c3fe-ca09-4c01-9858-849bcb90ae69", "elvenarcher" },
                    { "785bf449-baeb-485b-ad09-02bd5821dd01", "Bard", "{\"Strength\":13,\"Dexterity\":14,\"Wisdom\":14,\"Health\":103,\"Mana\":104}", "45b7639d-1e87-4333-8d72-1aa432e65985", "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "Melody Silvertongue", new DateTime(2026, 8, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, 5, 1, 1, "146d170c-eafd-4fcf-863b-f09a1f538c77", "bardicsoul" },
                    { "7b9cb335-a50f-4163-b1ec-cd1b0609ddb6", "Game Master", "{}", "5c40eeb6-0083-4d03-9a90-55e47566d7ae", null, "Game Master", new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, 0, 2, 1, "ccdc816f-2a5b-4777-88f8-83139ef0309f", "rulesguru" },
                    { "8fe0ec2e-f8fa-4144-8ac0-1c391c08883b", "Ranger", "{\"Strength\":14,\"Dexterity\":17,\"Wisdom\":15,\"Health\":94,\"Mana\":46}", "c5280f4f-e897-42cc-884c-488e2c583e2f", "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "Wren Cartwright", new DateTime(2026, 5, 8, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, 1, 1, "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef", "mapmaker" },
                    { "91ddafa6-afe1-47a6-945c-4353474bfef7", "Druid", "{\"Strength\":11,\"Dexterity\":12,\"Wisdom\":16,\"Health\":127,\"Mana\":115}", "45b7639d-1e87-4333-8d72-1aa432e65985", "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "Fern Oakenheart", new DateTime(2026, 8, 18, 10, 0, 0, 0, DateTimeKind.Utc), null, 7, 1, 1, "c6cb176b-fb25-4365-80af-ec885bc95a5e", "wildshape" },
                    { "9b1c0cf4-490c-40dc-8753-03ce4216fe08", "Game Master", "{}", "e3e281dd-ca0b-4f10-a9d9-38258152fbd1", null, "Game Master", new DateTime(2026, 10, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, 0, 2, 1, "f7f28138-d10f-4fe4-b92e-9b451a0a6112", "questgiver" },
                    { "a081220c-61ba-4cc8-ba2f-6f4bf753c4ba", "Ranger", "{\"Strength\":14,\"Dexterity\":17,\"Wisdom\":15,\"Health\":94,\"Mana\":46}", "f2bbafab-da23-469a-b095-b12831b612d6", "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "Wren Cartwright", new DateTime(2026, 2, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, 1, 1, "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef", "mapmaker" },
                    { "a0e5dd55-8c43-4dc0-8198-4ac0ed26cca8", "Game Master", "{}", "a662e053-254f-4a2d-a87b-6e1bbbbabbdd", null, "Game Master", new DateTime(2026, 11, 12, 10, 0, 0, 0, DateTimeKind.Utc), null, 0, 2, 1, "c6cb176b-fb25-4365-80af-ec885bc95a5e", "wildshape" },
                    { "a19d2bc6-0dbc-4145-9a1b-bd8b7ebc688e", "Cleric", "{\"Strength\":15,\"Dexterity\":10,\"Wisdom\":19,\"Health\":103,\"Mana\":104}", "f04a43aa-6170-4df0-905b-233f09680f86", "bba84457-0286-4488-8260-686176d9e267", "Cedric Lawson", new DateTime(2026, 2, 28, 10, 0, 0, 0, DateTimeKind.Utc), null, 3, 1, 1, "ccdc816f-2a5b-4777-88f8-83139ef0309f", "rulesguru" },
                    { "a2702c2b-596e-4cb4-9840-554d0895cc75", "Warrior", "{\"Strength\":16,\"Dexterity\":13,\"Wisdom\":10,\"Health\":120,\"Mana\":10}", "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "b831ff08-eaab-4756-bec3-b1c1224585b0", "Kael Duskblade", new DateTime(2026, 3, 5, 10, 0, 0, 0, DateTimeKind.Utc), null, 1, 1, 1, "7bfc376b-1c76-4a27-aacc-ecb04b5ad244", "shadowstep" },
                    { "a4a4b347-25aa-4a49-a1ad-518e4e9113f7", "Bard", "{\"Strength\":9,\"Dexterity\":18,\"Wisdom\":10,\"Health\":110,\"Mana\":115}", "779450e6-0525-4b96-8f27-db90df70b9d7", "48725471-9d1c-43f4-939f-1c007393a169", "Pip Tumbledown", new DateTime(2026, 6, 16, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 20, 10, 0, 0, 0, DateTimeKind.Utc), 6, 1, 2, "c59803da-e984-4774-b882-9bda4b49d18b", "crittycrit" },
                    { "a6bb8b4d-ab81-477f-ba9b-743f3203ed19", "Paladin", "{\"Strength\":18,\"Dexterity\":11,\"Wisdom\":15,\"Health\":126,\"Mana\":66}", "b19551f9-2da2-4a07-9c5b-b30d13656888", "fa25dfe6-74e1-4613-9224-d5d8873d6f31", "Hilda Brewbelly", new DateTime(2026, 3, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, 3, 1, 1, "5395dda5-7719-480c-affe-d7aedb5b9619", "dicegoblin" },
                    { "b0aa6a9b-e20c-4889-982a-f163922595d3", "Game Master", "{}", "b19551f9-2da2-4a07-9c5b-b30d13656888", null, "Game Master", new DateTime(2026, 3, 10, 10, 0, 0, 0, DateTimeKind.Utc), null, 0, 2, 1, "7bb839c8-22a2-416d-a0fe-677b60692e9c", "moonweaver" },
                    { "b33c85a0-140f-4016-ae72-004a65cdb38a", "Game Master", "{}", "d5483d7e-0fab-41fe-8656-db2e04f18d30", null, "Game Master", new DateTime(2026, 3, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, 0, 2, 1, "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5", "shieldmaiden" },
                    { "b5064966-e223-46c1-8968-72ef1690f6c1", "Game Master", "{}", "5ae95d20-6215-4afc-86d4-7b29ff168698", null, "Game Master", new DateTime(2026, 10, 28, 10, 0, 0, 0, DateTimeKind.Utc), null, 0, 2, 1, "988e8c69-7699-43b7-a4f4-8e81dbfecb24", "dragonlord88" },
                    { "b9ff56d4-fd50-404f-b587-9c9f6c0f5598", "Game Master", "{}", "f04a43aa-6170-4df0-905b-233f09680f86", null, "Game Master", new DateTime(2026, 2, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, 0, 2, 1, "aff71647-ab27-43e7-a4fc-622a519b04b9", "tavernkeep" },
                    { "c6eadbc4-9dc4-4ee9-96de-a27abc5738d9", "Rogue", "{\"Strength\":13,\"Dexterity\":19,\"Wisdom\":11,\"Health\":115,\"Mana\":40}", "779450e6-0525-4b96-8f27-db90df70b9d7", "81e0e563-67c9-49d6-a77d-da9a56b53444", "Grub the Unlucky", new DateTime(2026, 6, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, 6, 1, 1, "5395dda5-7719-480c-affe-d7aedb5b9619", "dicegoblin" },
                    { "d27a67ac-34f5-4323-bb9d-a0f0db07a749", "Rogue", "{\"Strength\":14,\"Dexterity\":20,\"Wisdom\":15,\"Health\":104,\"Mana\":44}", "f04a43aa-6170-4df0-905b-233f09680f86", "a400933c-19ca-49af-bfbe-3b0abb1297d4", "Vex Quickfingers", new DateTime(2026, 2, 25, 10, 0, 0, 0, DateTimeKind.Utc), null, 4, 1, 1, "9a9b52bd-fda3-4770-97d3-1127aa2f84d5", "sneakypete" },
                    { "d69a00b3-24e7-4898-b2b3-7d059e0b6c48", "Game Master", "{}", "4dbeb0ae-6a3b-40a9-861a-970806a587a5", null, "Game Master", new DateTime(2026, 11, 5, 10, 0, 0, 0, DateTimeKind.Utc), null, 0, 2, 1, "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef", "mapmaker" },
                    { "d78c6d49-6080-4e10-94d9-60637b915de9", "Game Master", "{}", "81cb9eb5-cfc8-4ddd-b997-21589165dca9", null, "Game Master", new DateTime(2026, 3, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, 0, 2, 1, "988e8c69-7699-43b7-a4f4-8e81dbfecb24", "dragonlord88" },
                    { "d905cc01-687c-4b27-9720-e1f6bc233704", "Game Master", "{}", "e890519a-154b-4fa8-aab9-eca020621055", null, "Game Master", new DateTime(2026, 2, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, 0, 2, 1, "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e", "stormcaller" },
                    { "dec58c77-5d69-4cca-848c-e9fa5045ed92", "Cleric", "{\"Strength\":13,\"Dexterity\":11,\"Wisdom\":18,\"Health\":99,\"Mana\":96}", "d5483d7e-0fab-41fe-8656-db2e04f18d30", "d00f9989-9d58-4ff2-a711-0685798c3490", "Brother Anselm", new DateTime(2026, 3, 23, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, 1, 1, "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c", "healbot" },
                    { "e4911cf9-046f-4a70-8b6f-450b9370cc01", "Mage", "{\"Strength\":10,\"Dexterity\":14,\"Wisdom\":16,\"Health\":70,\"Mana\":134}", "b19551f9-2da2-4a07-9c5b-b30d13656888", "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "Zephyr Stormborn", new DateTime(2026, 3, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, 3, 1, 1, "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e", "stormcaller" },
                    { "e5992e24-078b-49c7-abde-53af48983d01", "Druid", "{\"Strength\":12,\"Dexterity\":12,\"Wisdom\":19,\"Health\":101,\"Mana\":109}", "f04a43aa-6170-4df0-905b-233f09680f86", "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "Isolde Nightbloom", new DateTime(2026, 3, 1, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 16, 10, 0, 0, 0, DateTimeKind.Utc), 5, 1, 3, "7bb839c8-22a2-416d-a0fe-677b60692e9c", "moonweaver" },
                    { "e5b05489-9018-47a2-9373-ba46773c9aee", "Bard", "{\"Strength\":13,\"Dexterity\":14,\"Wisdom\":14,\"Health\":103,\"Mana\":104}", "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "Melody Silvertongue", new DateTime(2026, 3, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, 5, 1, 1, "146d170c-eafd-4fcf-863b-f09a1f538c77", "bardicsoul" },
                    { "e7e40489-2c27-4f43-8bba-1566e392af49", "Game Master", "{}", "c5280f4f-e897-42cc-884c-488e2c583e2f", null, "Game Master", new DateTime(2026, 5, 2, 10, 0, 0, 0, DateTimeKind.Utc), null, 0, 2, 1, "56a2c3fe-ca09-4c01-9858-849bcb90ae69", "elvenarcher" },
                    { "f0aa13aa-f90e-48a3-b863-0d34138887d9", "Mage", "{\"Strength\":8,\"Dexterity\":12,\"Wisdom\":13,\"Health\":65,\"Mana\":123}", "5c40eeb6-0083-4d03-9a90-55e47566d7ae", "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "Aldric the Grey", new DateTime(2026, 7, 4, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, 1, 1, "cfe59db6-d4cb-4cc4-a9be-04bb0d7cb29d", "lorekeeper" },
                    { "f367e9af-7885-463a-8bfa-8798956a2368", "Paladin", "{\"Strength\":16,\"Dexterity\":10,\"Wisdom\":12,\"Health\":113,\"Mana\":56}", "d5483d7e-0fab-41fe-8656-db2e04f18d30", "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "Thane Ashguard", new DateTime(2026, 3, 27, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, 1, 1, "2a868a0a-ca9d-4ad7-9018-e8c4036e629b", "ironhide" },
                    { "fabedb33-bfcb-4357-b2e3-2f35bc943f5b", "Mage", "{\"Strength\":10,\"Dexterity\":14,\"Wisdom\":16,\"Health\":70,\"Mana\":134}", "f2bbafab-da23-469a-b095-b12831b612d6", "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "Zephyr Stormborn", new DateTime(2026, 2, 4, 10, 0, 0, 0, DateTimeKind.Utc), null, 3, 1, 1, "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e", "stormcaller" },
                    { "fb569295-3ac6-4324-a4b2-94338d682a25", "Game Master", "{}", "779450e6-0525-4b96-8f27-db90df70b9d7", null, "Game Master", new DateTime(2026, 6, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, 0, 2, 1, "146d170c-eafd-4fcf-863b-f09a1f538c77", "bardicsoul" }
                });

            migrationBuilder.InsertData(
                table: "CampaignTasks",
                columns: new[] { "Id", "CampaignId", "CompletedAt", "CreatedAt", "Description", "DueAt", "Status", "Title" },
                values: new object[,]
                {
                    { "01fae2d0-4717-4a8b-a076-d83b694b259e", "5c40eeb6-0083-4d03-9a90-55e47566d7ae", null, new DateTime(2026, 7, 28, 10, 0, 0, 0, DateTimeKind.Utc), "An in-character letter. Bonus inspiration for good ones!", new DateTime(2026, 8, 7, 10, 0, 0, 0, DateTimeKind.Utc), 1, "Write a letter home" },
                    { "056ceacf-b97c-4598-bd65-9ee888f3b7bb", "45b7639d-1e87-4333-8d72-1aa432e65985", null, new DateTime(2026, 9, 8, 10, 0, 0, 0, DateTimeKind.Utc), "An in-character letter. Bonus inspiration for good ones!", new DateTime(2026, 9, 16, 10, 0, 0, 0, DateTimeKind.Utc), 1, "Write a letter home" },
                    { "109d1764-2a33-4fee-990a-557224243b44", "d5483d7e-0fab-41fe-8656-db2e04f18d30", new DateTime(2026, 4, 3, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 31, 10, 0, 0, 0, DateTimeKind.Utc), "Sketch what your character remembers of the caves.", new DateTime(2026, 4, 8, 10, 0, 0, 0, DateTimeKind.Utc), 3, "Map the eastern caves" },
                    { "2ac7ac9a-48cc-4bd5-9fb9-7baa46a96c64", "e890519a-154b-4fa8-aab9-eca020621055", new DateTime(2026, 3, 10, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 6, 10, 0, 0, 0, DateTimeKind.Utc), "Choose one item from the shared stash.", new DateTime(2026, 3, 16, 10, 0, 0, 0, DateTimeKind.Utc), 3, "Pick a starting item" },
                    { "38ad52b0-bac7-4485-83c7-ef3b778cbe81", "779450e6-0525-4b96-8f27-db90df70b9d7", new DateTime(2026, 7, 5, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 4, 10, 0, 0, 0, DateTimeKind.Utc), "An in-character letter. Bonus inspiration for good ones!", new DateTime(2026, 7, 12, 10, 0, 0, 0, DateTimeKind.Utc), 3, "Write a letter home" },
                    { "3eae9e6a-aec4-4b0d-a6d5-89447461fbdd", "e890519a-154b-4fa8-aab9-eca020621055", new DateTime(2026, 3, 21, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 16, 10, 0, 0, 0, DateTimeKind.Utc), "Pick which house your character leans towards.", new DateTime(2026, 3, 27, 10, 0, 0, 0, DateTimeKind.Utc), 3, "Choose a faction to support" },
                    { "49bb99fb-a4c6-4bd0-a9a1-f26ffc584be9", "5c40eeb6-0083-4d03-9a90-55e47566d7ae", null, new DateTime(2026, 7, 29, 10, 0, 0, 0, DateTimeKind.Utc), "Short document pinned in the chat. Please read before session one.", new DateTime(2026, 8, 6, 10, 0, 0, 0, DateTimeKind.Utc), 2, "Review the house rules" },
                    { "5f281eb0-b393-41fe-b3dc-6b280dddf4a6", "b19551f9-2da2-4a07-9c5b-b30d13656888", null, new DateTime(2026, 3, 15, 10, 0, 0, 0, DateTimeKind.Utc), "Choose one item from the shared stash.", new DateTime(2026, 3, 28, 10, 0, 0, 0, DateTimeKind.Utc), 2, "Pick a starting item" },
                    { "67b8d640-4b45-4936-bd10-10dd2c1143a2", "d5483d7e-0fab-41fe-8656-db2e04f18d30", new DateTime(2026, 4, 2, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 31, 10, 0, 0, 0, DateTimeKind.Utc), "Short document pinned in the chat. Please read before session one.", new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Utc), 3, "Review the house rules" },
                    { "81c6c3a5-37dc-49fb-a1d7-e1df66838a42", "f04a43aa-6170-4df0-905b-233f09680f86", null, new DateTime(2026, 3, 7, 10, 0, 0, 0, DateTimeKind.Utc), "Catch up on the journal entry for the last session.", new DateTime(2026, 3, 21, 10, 0, 0, 0, DateTimeKind.Utc), 2, "Read the session recap" },
                    { "84f86d2c-ca40-497a-b91f-a92fa837da94", "d5483d7e-0fab-41fe-8656-db2e04f18d30", new DateTime(2026, 4, 1, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 27, 10, 0, 0, 0, DateTimeKind.Utc), "An in-character letter. Bonus inspiration for good ones!", new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Utc), 3, "Write a letter home" },
                    { "8643154a-424b-4ed6-b234-028a33567bf5", "f04a43aa-6170-4df0-905b-233f09680f86", null, new DateTime(2026, 3, 22, 10, 0, 0, 0, DateTimeKind.Utc), "Everyone reached a new level. Allocate your stat points.", new DateTime(2026, 4, 1, 10, 0, 0, 0, DateTimeKind.Utc), 2, "Level up your character" },
                    { "94eeb493-cc41-4089-87b3-dc648bdd2052", "c5280f4f-e897-42cc-884c-488e2c583e2f", null, new DateTime(2026, 5, 31, 10, 0, 0, 0, DateTimeKind.Utc), "Choose one item from the shared stash.", new DateTime(2026, 6, 7, 10, 0, 0, 0, DateTimeKind.Utc), 2, "Pick a starting item" },
                    { "a4575fba-34c4-4357-bd4f-6e7341d80106", "779450e6-0525-4b96-8f27-db90df70b9d7", new DateTime(2026, 6, 20, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 18, 10, 0, 0, 0, DateTimeKind.Utc), "Choose one item from the shared stash.", new DateTime(2026, 6, 23, 10, 0, 0, 0, DateTimeKind.Utc), 3, "Pick a starting item" },
                    { "c6c9f0f5-37aa-4634-a8b4-6254fb33fe3d", "b19551f9-2da2-4a07-9c5b-b30d13656888", new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 6, 10, 0, 0, 0, DateTimeKind.Utc), "Apply the experience and loot from last session before we meet again.", new DateTime(2026, 4, 14, 10, 0, 0, 0, DateTimeKind.Utc), 3, "Update your character sheet" },
                    { "d42c9cc0-ce40-4cb2-a2ed-7d4fcab20ff4", "45b7639d-1e87-4333-8d72-1aa432e65985", null, new DateTime(2026, 9, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Catch up on the journal entry for the last session.", new DateTime(2026, 9, 12, 10, 0, 0, 0, DateTimeKind.Utc), 2, "Read the session recap" },
                    { "d4ef399a-55c8-49ea-a6b6-2bb606099631", "c5280f4f-e897-42cc-884c-488e2c583e2f", null, new DateTime(2026, 5, 9, 10, 0, 0, 0, DateTimeKind.Utc), "Apply the experience and loot from last session before we meet again.", new DateTime(2026, 5, 17, 10, 0, 0, 0, DateTimeKind.Utc), 2, "Update your character sheet" },
                    { "d8b9cbf2-7f79-40da-b254-28ae5c0381cc", "81cb9eb5-cfc8-4ddd-b997-21589165dca9", null, new DateTime(2026, 3, 27, 10, 0, 0, 0, DateTimeKind.Utc), "Vote in the chat for Friday or Saturday.", new DateTime(2026, 4, 3, 10, 0, 0, 0, DateTimeKind.Utc), 1, "Confirm availability for next session" },
                    { "edf71213-537f-4d46-ba85-463a07abcf95", "779450e6-0525-4b96-8f27-db90df70b9d7", new DateTime(2026, 7, 2, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 29, 10, 0, 0, 0, DateTimeKind.Utc), "A paragraph or two about where your character comes from and what they want.", new DateTime(2026, 7, 8, 10, 0, 0, 0, DateTimeKind.Utc), 3, "Write a short backstory" },
                    { "f63a5121-8529-4d11-8db8-6931b47ba551", "81cb9eb5-cfc8-4ddd-b997-21589165dca9", null, new DateTime(2026, 3, 11, 10, 0, 0, 0, DateTimeKind.Utc), "Pick which house your character leans towards.", new DateTime(2026, 3, 18, 10, 0, 0, 0, DateTimeKind.Utc), 2, "Choose a faction to support" },
                    { "fdd527ba-093f-4461-826e-40aac4a6ea1c", "e890519a-154b-4fa8-aab9-eca020621055", new DateTime(2026, 3, 4, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 3, 10, 0, 0, 0, DateTimeKind.Utc), "A paragraph or two about where your character comes from and what they want.", new DateTime(2026, 3, 16, 10, 0, 0, 0, DateTimeKind.Utc), 3, "Write a short backstory" }
                });

            migrationBuilder.InsertData(
                table: "CharacterItems",
                columns: new[] { "CharacterId", "ItemId", "AcquiredAt", "IsEquipped" },
                values: new object[,]
                {
                    { "37ee8c76-cec6-4506-8984-54064d598eb7", "28c3b678-86ee-4d76-bd89-8668d48caad4", new DateTime(2026, 1, 24, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "37ee8c76-cec6-4506-8984-54064d598eb7", "3d6f9d64-7239-48e4-a69a-3a8d08f42f05", new DateTime(2026, 3, 9, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "37ee8c76-cec6-4506-8984-54064d598eb7", "e012b215-35bd-4dab-8963-11cd19e26722", new DateTime(2026, 3, 15, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "39ffb601-e40e-481a-89d1-0af853d4009c", "0026d3ce-1d64-4af8-8b43-9f845db717f7", new DateTime(2026, 2, 14, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "39ffb601-e40e-481a-89d1-0af853d4009c", "3e4b20c4-c22c-4f45-ba95-23a3b333105f", new DateTime(2026, 3, 24, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "0f4e268d-ecac-4e28-a050-88dd0864185c", new DateTime(2026, 2, 20, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "28c3b678-86ee-4d76-bd89-8668d48caad4", new DateTime(2026, 3, 22, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "48725471-9d1c-43f4-939f-1c007393a169", "e012b215-35bd-4dab-8963-11cd19e26722", new DateTime(2026, 4, 1, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "65163077-856e-441c-b693-fc10a5adf5df", "4ff5de11-d7c4-4bf7-a5f0-cb5a5e5905ff", new DateTime(2026, 3, 17, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "be7f8a5c-0d15-4e1a-8281-20bab3295390", new DateTime(2026, 3, 17, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "c4b3dfbe-1557-4b65-8c53-25796f29a603", new DateTime(2026, 3, 5, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "77aa4528-eab4-4051-a274-4eae72e3ab08", "28c3b678-86ee-4d76-bd89-8668d48caad4", new DateTime(2026, 3, 18, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "77aa4528-eab4-4051-a274-4eae72e3ab08", "3e4b20c4-c22c-4f45-ba95-23a3b333105f", new DateTime(2026, 4, 8, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "28c3b678-86ee-4d76-bd89-8668d48caad4", new DateTime(2026, 2, 13, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "59eee640-1cd0-4841-be33-39f5e21daacc", new DateTime(2026, 4, 2, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "c4b3dfbe-1557-4b65-8c53-25796f29a603", new DateTime(2026, 3, 21, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "fc9ac4aa-ff9f-4865-96fc-6c0b6b4714cc", new DateTime(2026, 2, 8, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "7bed9681-2c6d-43b5-a7f6-20fe452348f6", "e012b215-35bd-4dab-8963-11cd19e26722", new DateTime(2026, 3, 18, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "59eee640-1cd0-4841-be33-39f5e21daacc", new DateTime(2026, 3, 16, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "d23433ed-7afe-4b87-bbd2-fbd465d2e479", new DateTime(2026, 3, 26, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "81e0e563-67c9-49d6-a77d-da9a56b53444", "0026d3ce-1d64-4af8-8b43-9f845db717f7", new DateTime(2026, 2, 28, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "aabd673c-482c-4a65-a8cd-69a11f1dc2c9", new DateTime(2026, 3, 23, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "be7f8a5c-0d15-4e1a-8281-20bab3295390", new DateTime(2026, 2, 27, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "c4b3dfbe-1557-4b65-8c53-25796f29a603", new DateTime(2026, 2, 16, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "9abd8b63-b98b-46f7-a523-de44ce70e38f", "0f4e268d-ecac-4e28-a050-88dd0864185c", new DateTime(2026, 3, 9, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "9abd8b63-b98b-46f7-a523-de44ce70e38f", "8d72e371-ad39-447f-a6a3-17c003848fc9", new DateTime(2026, 4, 14, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "a400933c-19ca-49af-bfbe-3b0abb1297d4", "4ff5de11-d7c4-4bf7-a5f0-cb5a5e5905ff", new DateTime(2026, 3, 22, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "a400933c-19ca-49af-bfbe-3b0abb1297d4", "510bcc38-91f6-42d1-816d-1b78ddc9fac6", new DateTime(2026, 3, 30, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "3c279956-69b1-4e1e-b806-c6c44d311f70", new DateTime(2026, 3, 31, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "aabd673c-482c-4a65-a8cd-69a11f1dc2c9", new DateTime(2026, 5, 7, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "fc9ac4aa-ff9f-4865-96fc-6c0b6b4714cc", new DateTime(2026, 3, 21, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "fc9ac4aa-ff9f-4865-96fc-6c0b6b4714cc", new DateTime(2026, 4, 14, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "3c279956-69b1-4e1e-b806-c6c44d311f70", new DateTime(2026, 3, 11, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "b22002f4-dc89-46d2-9438-dd8a77b2dc10", new DateTime(2026, 2, 25, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "b831ff08-eaab-4756-bec3-b1c1224585b0", "59eee640-1cd0-4841-be33-39f5e21daacc", new DateTime(2026, 4, 30, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "bba84457-0286-4488-8260-686176d9e267", "8d72e371-ad39-447f-a6a3-17c003848fc9", new DateTime(2026, 3, 1, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "bba84457-0286-4488-8260-686176d9e267", "b22002f4-dc89-46d2-9438-dd8a77b2dc10", new DateTime(2026, 3, 13, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "bba84457-0286-4488-8260-686176d9e267", "c4b3dfbe-1557-4b65-8c53-25796f29a603", new DateTime(2026, 3, 2, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "0f4e268d-ecac-4e28-a050-88dd0864185c", new DateTime(2026, 3, 12, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "b6c45f50-8142-4b9b-8d81-8a837ffc4dfe", new DateTime(2026, 3, 13, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "d00f9989-9d58-4ff2-a711-0685798c3490", "aabd673c-482c-4a65-a8cd-69a11f1dc2c9", new DateTime(2026, 4, 22, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "d00f9989-9d58-4ff2-a711-0685798c3490", "c4b3dfbe-1557-4b65-8c53-25796f29a603", new DateTime(2026, 4, 28, 10, 0, 0, 0, DateTimeKind.Utc), false },
                    { "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "59eee640-1cd0-4841-be33-39f5e21daacc", new DateTime(2026, 3, 23, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "ebedb21f-e5c4-4955-bf9b-6d0200928206", "3d6f9d64-7239-48e4-a69a-3a8d08f42f05", new DateTime(2026, 2, 5, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "fa25dfe6-74e1-4613-9224-d5d8873d6f31", "3d6f9d64-7239-48e4-a69a-3a8d08f42f05", new DateTime(2026, 2, 14, 10, 0, 0, 0, DateTimeKind.Utc), true }
                });

            migrationBuilder.InsertData(
                table: "CharacterStats",
                columns: new[] { "CharacterId", "StatId", "Value" },
                values: new object[,]
                {
                    { "37ee8c76-cec6-4506-8984-54064d598eb7", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 10 },
                    { "37ee8c76-cec6-4506-8984-54064d598eb7", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 45 },
                    { "37ee8c76-cec6-4506-8984-54064d598eb7", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 20 },
                    { "37ee8c76-cec6-4506-8984-54064d598eb7", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 155 },
                    { "37ee8c76-cec6-4506-8984-54064d598eb7", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 14 },
                    { "39ffb601-e40e-481a-89d1-0af853d4009c", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 16 },
                    { "39ffb601-e40e-481a-89d1-0af853d4009c", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 82 },
                    { "39ffb601-e40e-481a-89d1-0af853d4009c", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 19 },
                    { "39ffb601-e40e-481a-89d1-0af853d4009c", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 142 },
                    { "39ffb601-e40e-481a-89d1-0af853d4009c", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 14 },
                    { "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 20 },
                    { "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 110 },
                    { "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 14 },
                    { "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 107 },
                    { "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 11 },
                    { "48725471-9d1c-43f4-939f-1c007393a169", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 10 },
                    { "48725471-9d1c-43f4-939f-1c007393a169", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 115 },
                    { "48725471-9d1c-43f4-939f-1c007393a169", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 9 },
                    { "48725471-9d1c-43f4-939f-1c007393a169", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 110 },
                    { "48725471-9d1c-43f4-939f-1c007393a169", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 18 },
                    { "65163077-856e-441c-b693-fc10a5adf5df", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 16 },
                    { "65163077-856e-441c-b693-fc10a5adf5df", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 144 },
                    { "65163077-856e-441c-b693-fc10a5adf5df", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 12 },
                    { "65163077-856e-441c-b693-fc10a5adf5df", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 69 },
                    { "65163077-856e-441c-b693-fc10a5adf5df", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 13 },
                    { "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 11 },
                    { "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 62 },
                    { "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 11 },
                    { "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 122 },
                    { "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 20 },
                    { "77aa4528-eab4-4051-a274-4eae72e3ab08", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 18 },
                    { "77aa4528-eab4-4051-a274-4eae72e3ab08", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 103 },
                    { "77aa4528-eab4-4051-a274-4eae72e3ab08", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 14 },
                    { "77aa4528-eab4-4051-a274-4eae72e3ab08", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 109 },
                    { "77aa4528-eab4-4051-a274-4eae72e3ab08", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 12 },
                    { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 14 },
                    { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 30 },
                    { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 17 },
                    { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 136 },
                    { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 16 },
                    { "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 12 },
                    { "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 56 },
                    { "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 16 },
                    { "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 113 },
                    { "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 10 },
                    { "7bed9681-2c6d-43b5-a7f6-20fe452348f6", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 16 },
                    { "7bed9681-2c6d-43b5-a7f6-20fe452348f6", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 45 },
                    { "7bed9681-2c6d-43b5-a7f6-20fe452348f6", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 14 },
                    { "7bed9681-2c6d-43b5-a7f6-20fe452348f6", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 97 },
                    { "7bed9681-2c6d-43b5-a7f6-20fe452348f6", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 16 },
                    { "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 14 },
                    { "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 104 },
                    { "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 13 },
                    { "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 103 },
                    { "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 14 },
                    { "81e0e563-67c9-49d6-a77d-da9a56b53444", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 11 },
                    { "81e0e563-67c9-49d6-a77d-da9a56b53444", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 40 },
                    { "81e0e563-67c9-49d6-a77d-da9a56b53444", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 13 },
                    { "81e0e563-67c9-49d6-a77d-da9a56b53444", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 115 },
                    { "81e0e563-67c9-49d6-a77d-da9a56b53444", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 19 },
                    { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 13 },
                    { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 123 },
                    { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 8 },
                    { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 65 },
                    { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 12 },
                    { "9abd8b63-b98b-46f7-a523-de44ce70e38f", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 13 },
                    { "9abd8b63-b98b-46f7-a523-de44ce70e38f", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 96 },
                    { "9abd8b63-b98b-46f7-a523-de44ce70e38f", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 13 },
                    { "9abd8b63-b98b-46f7-a523-de44ce70e38f", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 95 },
                    { "9abd8b63-b98b-46f7-a523-de44ce70e38f", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 15 },
                    { "a400933c-19ca-49af-bfbe-3b0abb1297d4", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 15 },
                    { "a400933c-19ca-49af-bfbe-3b0abb1297d4", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 44 },
                    { "a400933c-19ca-49af-bfbe-3b0abb1297d4", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 14 },
                    { "a400933c-19ca-49af-bfbe-3b0abb1297d4", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 104 },
                    { "a400933c-19ca-49af-bfbe-3b0abb1297d4", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 20 },
                    { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 15 },
                    { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 123 },
                    { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 8 },
                    { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 63 },
                    { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 14 },
                    { "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 16 },
                    { "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 115 },
                    { "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 11 },
                    { "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 127 },
                    { "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 12 },
                    { "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 19 },
                    { "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 109 },
                    { "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 12 },
                    { "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 101 },
                    { "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 12 },
                    { "b831ff08-eaab-4756-bec3-b1c1224585b0", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 10 },
                    { "b831ff08-eaab-4756-bec3-b1c1224585b0", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 10 },
                    { "b831ff08-eaab-4756-bec3-b1c1224585b0", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 16 },
                    { "b831ff08-eaab-4756-bec3-b1c1224585b0", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 120 },
                    { "b831ff08-eaab-4756-bec3-b1c1224585b0", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 13 },
                    { "bba84457-0286-4488-8260-686176d9e267", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 19 },
                    { "bba84457-0286-4488-8260-686176d9e267", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 104 },
                    { "bba84457-0286-4488-8260-686176d9e267", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 15 },
                    { "bba84457-0286-4488-8260-686176d9e267", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 103 },
                    { "bba84457-0286-4488-8260-686176d9e267", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 10 },
                    { "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 16 },
                    { "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 134 },
                    { "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 10 },
                    { "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 70 },
                    { "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 14 },
                    { "d00f9989-9d58-4ff2-a711-0685798c3490", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 18 },
                    { "d00f9989-9d58-4ff2-a711-0685798c3490", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 96 },
                    { "d00f9989-9d58-4ff2-a711-0685798c3490", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 13 },
                    { "d00f9989-9d58-4ff2-a711-0685798c3490", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 99 },
                    { "d00f9989-9d58-4ff2-a711-0685798c3490", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 11 },
                    { "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 15 },
                    { "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 46 },
                    { "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 14 },
                    { "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 94 },
                    { "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 17 },
                    { "ebedb21f-e5c4-4955-bf9b-6d0200928206", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 15 },
                    { "ebedb21f-e5c4-4955-bf9b-6d0200928206", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 89 },
                    { "ebedb21f-e5c4-4955-bf9b-6d0200928206", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 16 },
                    { "ebedb21f-e5c4-4955-bf9b-6d0200928206", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 118 },
                    { "ebedb21f-e5c4-4955-bf9b-6d0200928206", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 18 },
                    { "fa25dfe6-74e1-4613-9224-d5d8873d6f31", "13828cf8-76ec-4356-82a0-f8e83a050e8a", 15 },
                    { "fa25dfe6-74e1-4613-9224-d5d8873d6f31", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51", 66 },
                    { "fa25dfe6-74e1-4613-9224-d5d8873d6f31", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257", 18 },
                    { "fa25dfe6-74e1-4613-9224-d5d8873d6f31", "ae8b38e7-f5a4-4615-8c61-a6a665b37921", 126 },
                    { "fa25dfe6-74e1-4613-9224-d5d8873d6f31", "e885fed5-7b71-4394-b9cb-a86dd5bad121", 11 }
                });

            migrationBuilder.InsertData(
                table: "JournalEntries",
                columns: new[] { "Id", "AuthorId", "AuthorNameSnapshot", "CampaignId", "Content", "CreatedAt", "Title" },
                values: new object[,]
                {
                    { "096214e9-d893-4130-99ac-6d6fc0c0f38b", "ccdc816f-2a5b-4777-88f8-83139ef0309f", "Simon Baker", "f04a43aa-6170-4df0-905b-233f09680f86", "The party met at the crossroads inn and agreed to travel together. A hooded stranger paid for their drinks and vanished before anyone could ask why.", new DateTime(2026, 3, 2, 10, 0, 0, 0, DateTimeKind.Utc), "Session 1: Arrival" },
                    { "1fed03f2-2e2d-4957-8d07-016fc96bcff8", "988e8c69-7699-43b7-a4f4-8e81dbfecb24", "Marcus Vale", "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "The party met at the crossroads inn and agreed to travel together. A hooded stranger paid for their drinks and vanished before anyone could ask why.", new DateTime(2026, 3, 8, 10, 0, 0, 0, DateTimeKind.Utc), "Session 1: Arrival" },
                    { "237a4e96-e327-4f0c-a2e8-ee4403d363b5", "c6cb176b-fb25-4365-80af-ec885bc95a5e", "Maya Kostova", "45b7639d-1e87-4333-8d72-1aa432e65985", "House Varn wants the shard for leverage. The temple wants it destroyed. The merchants just want the roads open again.", new DateTime(2026, 9, 9, 10, 0, 0, 0, DateTimeKind.Utc), "Notes on the Factions" },
                    { "3cf8971d-644d-4fb0-9b62-d1b620a3de75", "aff71647-ab27-43e7-a4fc-622a519b04b9", "Georgi Dimitrov", "f04a43aa-6170-4df0-905b-233f09680f86", "House Varn wants the shard for leverage. The temple wants it destroyed. The merchants just want the roads open again.", new DateTime(2026, 3, 12, 10, 0, 0, 0, DateTimeKind.Utc), "Notes on the Factions" },
                    { "41dfce26-e0c7-470c-bbbd-b6f84bc2aac6", "c59803da-e984-4774-b882-9bda4b49d18b", "Alex Morgan", "779450e6-0525-4b96-8f27-db90df70b9d7", "House Varn wants the shard for leverage. The temple wants it destroyed. The merchants just want the roads open again.", new DateTime(2026, 7, 3, 10, 0, 0, 0, DateTimeKind.Utc), "Notes on the Factions" },
                    { "4ac731f6-a28a-4bbf-9fca-b8acb881c9e8", "56a2c3fe-ca09-4c01-9858-849bcb90ae69", "Sophie Lin", "e890519a-154b-4fa8-aab9-eca020621055", "The party met at the crossroads inn and agreed to travel together. A hooded stranger paid for their drinks and vanished before anyone could ask why.", new DateTime(2026, 2, 24, 10, 0, 0, 0, DateTimeKind.Utc), "Session 1: Arrival" },
                    { "625830ee-6fa4-4e71-9d7c-37e035ae2784", "7bfc376b-1c76-4a27-aacc-ecb04b5ad244", "Nina Horvat", "c5280f4f-e897-42cc-884c-488e2c583e2f", "The ruins were older than we expected. Strange glyphs glowed when the mage got close. We camped outside, nobody slept well.", new DateTime(2026, 5, 13, 10, 0, 0, 0, DateTimeKind.Utc), "Session 3: Into the Ruins" },
                    { "6cf29522-eff5-4c28-b50a-1ae15a7b8152", "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c", "Ivan Petkov", "5c40eeb6-0083-4d03-9a90-55e47566d7ae", "Old Maren (innkeeper, knows everything), Captain Hale (city watch, not to be trusted), Brother Tobin (temple scribe, helpful).", new DateTime(2026, 7, 25, 10, 0, 0, 0, DateTimeKind.Utc), "NPC List" },
                    { "80b696af-020c-477e-a043-cc8937e38a69", "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5", "Ingrid Larsen", "d5483d7e-0fab-41fe-8656-db2e04f18d30", "We tried to sell the relic to the fence. It turned out to be a setup. Two of us spent the night in the city jail.", new DateTime(2026, 4, 12, 10, 0, 0, 0, DateTimeKind.Utc), "Session 4: A Deal Gone Wrong" },
                    { "88798644-0056-4924-8a26-20abc1321508", "2a868a0a-ca9d-4ad7-9018-e8c4036e629b", "Viktor Stoyanov", "c5280f4f-e897-42cc-884c-488e2c583e2f", "Old Maren (innkeeper, knows everything), Captain Hale (city watch, not to be trusted), Brother Tobin (temple scribe, helpful).", new DateTime(2026, 5, 23, 10, 0, 0, 0, DateTimeKind.Utc), "NPC List" },
                    { "8d69eb24-6364-4274-873d-d8e6542b26f9", "5395dda5-7719-480c-affe-d7aedb5b9619", "Tom Hartley", "779450e6-0525-4b96-8f27-db90df70b9d7", "Bandits ambushed us at the old bridge. We won, but one of them escaped with a map we really should have kept.", new DateTime(2026, 6, 23, 10, 0, 0, 0, DateTimeKind.Utc), "Session 2: The Road North" },
                    { "a34ec617-d4b0-4fd4-9425-26df96c42e13", "56a2c3fe-ca09-4c01-9858-849bcb90ae69", "Sophie Lin", "5c40eeb6-0083-4d03-9a90-55e47566d7ae", "The ruins were older than we expected. Strange glyphs glowed when the mage got close. We camped outside, nobody slept well.", new DateTime(2026, 7, 15, 10, 0, 0, 0, DateTimeKind.Utc), "Session 3: Into the Ruins" },
                    { "be1a920e-90d9-4565-bd2f-311619f0ac13", "a258d09f-4955-47cb-828a-bd1ba0002639", "Oliver Grant", "e890519a-154b-4fa8-aab9-eca020621055", "We tried to sell the relic to the fence. It turned out to be a setup. Two of us spent the night in the city jail.", new DateTime(2026, 3, 6, 10, 0, 0, 0, DateTimeKind.Utc), "Session 4: A Deal Gone Wrong" },
                    { "c9fbd978-d364-4eb9-8dd1-8ac66ffc4e15", "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5", "Ingrid Larsen", "d5483d7e-0fab-41fe-8656-db2e04f18d30", "The party met at the crossroads inn and agreed to travel together. A hooded stranger paid for their drinks and vanished before anyone could ask why.", new DateTime(2026, 4, 2, 10, 0, 0, 0, DateTimeKind.Utc), "Session 1: Arrival" },
                    { "db51fb43-5610-4d4a-bf68-b7eafabb8dac", "7bb839c8-22a2-416d-a0fe-677b60692e9c", "Elena Petrova", "b19551f9-2da2-4a07-9c5b-b30d13656888", "House Varn wants the shard for leverage. The temple wants it destroyed. The merchants just want the roads open again.", new DateTime(2026, 3, 28, 10, 0, 0, 0, DateTimeKind.Utc), "Notes on the Factions" },
                    { "efc00a10-278b-4125-bd77-afa7bf44d351", "7bfc376b-1c76-4a27-aacc-ecb04b5ad244", "Nina Horvat", "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "Old Maren (innkeeper, knows everything), Captain Hale (city watch, not to be trusted), Brother Tobin (temple scribe, helpful).", new DateTime(2026, 3, 18, 10, 0, 0, 0, DateTimeKind.Utc), "NPC List" },
                    { "f598fef7-bf19-4e6f-bf8f-72b5a22e055e", "aff71647-ab27-43e7-a4fc-622a519b04b9", "Georgi Dimitrov", "45b7639d-1e87-4333-8d72-1aa432e65985", "Bandits ambushed us at the old bridge. We won, but one of them escaped with a map we really should have kept.", new DateTime(2026, 8, 30, 10, 0, 0, 0, DateTimeKind.Utc), "Session 2: The Road North" },
                    { "feaa9a95-cda7-4a1a-83c6-c4d84598360e", "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e", "Daniel Ivanov", "b19551f9-2da2-4a07-9c5b-b30d13656888", "The party met at the crossroads inn and agreed to travel together. A hooded stranger paid for their drinks and vanished before anyone could ask why.", new DateTime(2026, 3, 18, 10, 0, 0, 0, DateTimeKind.Utc), "Session 1: Arrival" }
                });

            migrationBuilder.InsertData(
                table: "campaignTagAssignments",
                columns: new[] { "CampaignId", "CampaignTagId" },
                values: new object[,]
                {
                    { "45b7639d-1e87-4333-8d72-1aa432e65985", "1bcd34e5-36de-4e81-922c-83ab88884b45" },
                    { "45b7639d-1e87-4333-8d72-1aa432e65985", "22b72e8c-3a7e-4791-8f14-41b0520b0ecf" },
                    { "45b7639d-1e87-4333-8d72-1aa432e65985", "5a4c9d15-834e-40d4-8c25-7798f26dc9a9" },
                    { "4dbeb0ae-6a3b-40a9-861a-970806a587a5", "22b72e8c-3a7e-4791-8f14-41b0520b0ecf" },
                    { "4dbeb0ae-6a3b-40a9-861a-970806a587a5", "2bf68bf6-bf1d-4947-9074-09aa9f1a8858" },
                    { "4dbeb0ae-6a3b-40a9-861a-970806a587a5", "72c7de63-227b-43cf-bab1-78381458cfea" },
                    { "5ae95d20-6215-4afc-86d4-7b29ff168698", "0ec5c8b1-3d04-4383-856f-92bbf685fcd1" },
                    { "5ae95d20-6215-4afc-86d4-7b29ff168698", "3361fed9-4cde-49ba-937a-62e765b75f13" },
                    { "5ae95d20-6215-4afc-86d4-7b29ff168698", "e2c9f11b-ea88-4bd9-a446-d71c8d7db318" },
                    { "5c40eeb6-0083-4d03-9a90-55e47566d7ae", "ce9f4607-69b8-436f-87f3-de62b3223ad3" },
                    { "5c40eeb6-0083-4d03-9a90-55e47566d7ae", "e2c9f11b-ea88-4bd9-a446-d71c8d7db318" },
                    { "779450e6-0525-4b96-8f27-db90df70b9d7", "17e7e995-2d9b-421a-aaec-13aeda8d35d5" },
                    { "779450e6-0525-4b96-8f27-db90df70b9d7", "351e8469-cbef-4656-a244-13027be7ddc6" },
                    { "779450e6-0525-4b96-8f27-db90df70b9d7", "ce9f4607-69b8-436f-87f3-de62b3223ad3" },
                    { "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "1bcd34e5-36de-4e81-922c-83ab88884b45" },
                    { "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "5a4c9d15-834e-40d4-8c25-7798f26dc9a9" },
                    { "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "ce9f4607-69b8-436f-87f3-de62b3223ad3" },
                    { "a662e053-254f-4a2d-a87b-6e1bbbbabbdd", "17e7e995-2d9b-421a-aaec-13aeda8d35d5" },
                    { "a662e053-254f-4a2d-a87b-6e1bbbbabbdd", "1bcd34e5-36de-4e81-922c-83ab88884b45" },
                    { "a662e053-254f-4a2d-a87b-6e1bbbbabbdd", "2bf68bf6-bf1d-4947-9074-09aa9f1a8858" },
                    { "b19551f9-2da2-4a07-9c5b-b30d13656888", "17e7e995-2d9b-421a-aaec-13aeda8d35d5" },
                    { "b19551f9-2da2-4a07-9c5b-b30d13656888", "1bcd34e5-36de-4e81-922c-83ab88884b45" },
                    { "b19551f9-2da2-4a07-9c5b-b30d13656888", "22b72e8c-3a7e-4791-8f14-41b0520b0ecf" },
                    { "b5ac8e96-3713-44e7-8fda-3da43141cda4", "1bcd34e5-36de-4e81-922c-83ab88884b45" },
                    { "b5ac8e96-3713-44e7-8fda-3da43141cda4", "2bf68bf6-bf1d-4947-9074-09aa9f1a8858" },
                    { "b5ac8e96-3713-44e7-8fda-3da43141cda4", "351e8469-cbef-4656-a244-13027be7ddc6" },
                    { "b5ac8e96-3713-44e7-8fda-3da43141cda4", "e2c9f11b-ea88-4bd9-a446-d71c8d7db318" },
                    { "c5280f4f-e897-42cc-884c-488e2c583e2f", "1bcd34e5-36de-4e81-922c-83ab88884b45" },
                    { "c5280f4f-e897-42cc-884c-488e2c583e2f", "22b72e8c-3a7e-4791-8f14-41b0520b0ecf" },
                    { "d5483d7e-0fab-41fe-8656-db2e04f18d30", "0ec5c8b1-3d04-4383-856f-92bbf685fcd1" },
                    { "d5483d7e-0fab-41fe-8656-db2e04f18d30", "1bcd34e5-36de-4e81-922c-83ab88884b45" },
                    { "d5483d7e-0fab-41fe-8656-db2e04f18d30", "72c7de63-227b-43cf-bab1-78381458cfea" },
                    { "e3e281dd-ca0b-4f10-a9d9-38258152fbd1", "351e8469-cbef-4656-a244-13027be7ddc6" },
                    { "e3e281dd-ca0b-4f10-a9d9-38258152fbd1", "dac69657-0da8-403f-84ae-b22f795418a1" },
                    { "e3e281dd-ca0b-4f10-a9d9-38258152fbd1", "e2c9f11b-ea88-4bd9-a446-d71c8d7db318" },
                    { "e890519a-154b-4fa8-aab9-eca020621055", "1bcd34e5-36de-4e81-922c-83ab88884b45" },
                    { "e890519a-154b-4fa8-aab9-eca020621055", "72c7de63-227b-43cf-bab1-78381458cfea" },
                    { "e890519a-154b-4fa8-aab9-eca020621055", "9c9dcf8f-ee42-4957-9c6f-f6b67aa7f329" },
                    { "f04a43aa-6170-4df0-905b-233f09680f86", "3fa3d12d-30a5-41ec-93bd-f709790e3657" },
                    { "f04a43aa-6170-4df0-905b-233f09680f86", "5a4c9d15-834e-40d4-8c25-7798f26dc9a9" },
                    { "f04a43aa-6170-4df0-905b-233f09680f86", "abbd918e-0ed2-438f-a5c4-0fc51e2e8c8e" }
                });

            migrationBuilder.InsertData(
                table: "CampaignTaskAssignments",
                columns: new[] { "CampaignMemberId", "CampaignTaskId", "AssignedAt", "CompletedAt", "IsCompleted" },
                values: new object[,]
                {
                    { "243a7e78-bc02-47a3-b5b1-e724ed62a43d", "01fae2d0-4717-4a8b-a076-d83b694b259e", new DateTime(2026, 7, 28, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "785bf449-baeb-485b-ad09-02bd5821dd01", "056ceacf-b97c-4598-bd65-9ee888f3b7bb", new DateTime(2026, 9, 8, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "dec58c77-5d69-4cca-848c-e9fa5045ed92", "109d1764-2a33-4fee-990a-557224243b44", new DateTime(2026, 3, 31, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 3, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "f367e9af-7885-463a-8bfa-8798956a2368", "109d1764-2a33-4fee-990a-557224243b44", new DateTime(2026, 3, 31, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 3, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "2c8af232-9043-406d-9926-83c560cbe79f", "2ac7ac9a-48cc-4bd5-9fb9-7baa46a96c64", new DateTime(2026, 3, 6, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 10, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "051a2f31-2f6e-40df-9be8-a34796c4de58", "38ad52b0-bac7-4485-83c7-ef3b778cbe81", new DateTime(2026, 7, 4, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 5, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "62c3cefd-0b0b-4389-9fa8-58ee791942b3", "38ad52b0-bac7-4485-83c7-ef3b778cbe81", new DateTime(2026, 7, 4, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 5, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "2c8af232-9043-406d-9926-83c560cbe79f", "3eae9e6a-aec4-4b0d-a6d5-89447461fbdd", new DateTime(2026, 3, 16, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 21, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "6bccb580-6dea-42ed-8307-e7c8f7cdcc8e", "3eae9e6a-aec4-4b0d-a6d5-89447461fbdd", new DateTime(2026, 3, 16, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 21, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "1f5aae59-30a1-4a46-b121-263c71002bc3", "49bb99fb-a4c6-4bd0-a9a1-f26ffc584be9", new DateTime(2026, 7, 29, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "f0aa13aa-f90e-48a3-b863-0d34138887d9", "49bb99fb-a4c6-4bd0-a9a1-f26ffc584be9", new DateTime(2026, 7, 29, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "a6bb8b4d-ab81-477f-ba9b-743f3203ed19", "5f281eb0-b393-41fe-b3dc-6b280dddf4a6", new DateTime(2026, 3, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "e4911cf9-046f-4a70-8b6f-450b9370cc01", "5f281eb0-b393-41fe-b3dc-6b280dddf4a6", new DateTime(2026, 3, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "dec58c77-5d69-4cca-848c-e9fa5045ed92", "67b8d640-4b45-4936-bd10-10dd2c1143a2", new DateTime(2026, 3, 31, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 2, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "a19d2bc6-0dbc-4145-9a1b-bd8b7ebc688e", "81c6c3a5-37dc-49fb-a1d7-e1df66838a42", new DateTime(2026, 3, 7, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "d27a67ac-34f5-4323-bb9d-a0f0db07a749", "81c6c3a5-37dc-49fb-a1d7-e1df66838a42", new DateTime(2026, 3, 7, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "dec58c77-5d69-4cca-848c-e9fa5045ed92", "84f86d2c-ca40-497a-b91f-a92fa837da94", new DateTime(2026, 3, 27, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 1, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "f367e9af-7885-463a-8bfa-8798956a2368", "84f86d2c-ca40-497a-b91f-a92fa837da94", new DateTime(2026, 3, 27, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 1, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "a19d2bc6-0dbc-4145-9a1b-bd8b7ebc688e", "8643154a-424b-4ed6-b234-028a33567bf5", new DateTime(2026, 3, 22, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "604ac9a0-db70-49b9-8cf0-f10415a71180", "8f932ed6-0c90-41b6-80fd-0c46e6bf4e91", new DateTime(2026, 2, 24, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "50471d80-099c-44ee-ba03-5edbc6be7b6a", "94eeb493-cc41-4089-87b3-dc648bdd2052", new DateTime(2026, 5, 31, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "fabedb33-bfcb-4357-b2e3-2f35bc943f5b", "96261909-8498-4e50-a53d-ddedea463cce", new DateTime(2026, 2, 13, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 18, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "62c3cefd-0b0b-4389-9fa8-58ee791942b3", "a4575fba-34c4-4357-bd4f-6e7341d80106", new DateTime(2026, 6, 18, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 20, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "2e8e8bb7-dd43-432c-8d53-1d14c00d9be9", "c6c9f0f5-37aa-4634-a8b4-6254fb33fe3d", new DateTime(2026, 4, 6, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "a6bb8b4d-ab81-477f-ba9b-743f3203ed19", "c6c9f0f5-37aa-4634-a8b4-6254fb33fe3d", new DateTime(2026, 4, 6, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "395b3385-3de8-4511-85d4-cc7e710e79c5", "d42c9cc0-ce40-4cb2-a2ed-7d4fcab20ff4", new DateTime(2026, 9, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "785bf449-baeb-485b-ad09-02bd5821dd01", "d42c9cc0-ce40-4cb2-a2ed-7d4fcab20ff4", new DateTime(2026, 9, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "4ebe168a-85c1-429a-98bb-23d43bbfa43f", "d4ef399a-55c8-49ea-a6b6-2bb606099631", new DateTime(2026, 5, 9, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "22866373-a764-4535-a4d1-087c2ec29233", "d8b9cbf2-7f79-40da-b254-28ae5c0381cc", new DateTime(2026, 3, 27, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "a2702c2b-596e-4cb4-9840-554d0895cc75", "d8b9cbf2-7f79-40da-b254-28ae5c0381cc", new DateTime(2026, 3, 27, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "051a2f31-2f6e-40df-9be8-a34796c4de58", "edf71213-537f-4d46-ba85-463a07abcf95", new DateTime(2026, 6, 29, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 2, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "c6eadbc4-9dc4-4ee9-96de-a27abc5738d9", "edf71213-537f-4d46-ba85-463a07abcf95", new DateTime(2026, 6, 29, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 2, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "a081220c-61ba-4cc8-ba2f-6f4bf753c4ba", "f26f971e-e28e-483a-b46c-07ab7613c67f", new DateTime(2026, 1, 30, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 2, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "fabedb33-bfcb-4357-b2e3-2f35bc943f5b", "f26f971e-e28e-483a-b46c-07ab7613c67f", new DateTime(2026, 1, 30, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 2, 10, 0, 0, 0, DateTimeKind.Utc), true },
                    { "22866373-a764-4535-a4d1-087c2ec29233", "f63a5121-8529-4d11-8db8-6931b47ba551", new DateTime(2026, 3, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "e5b05489-9018-47a2-9373-ba46773c9aee", "f63a5121-8529-4d11-8db8-6931b47ba551", new DateTime(2026, 3, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, false },
                    { "77220d5b-c78e-4fb4-b64f-70d4f8e4701c", "fdd527ba-093f-4461-826e-40aac4a6ea1c", new DateTime(2026, 3, 3, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 4, 10, 0, 0, 0, DateTimeKind.Utc), true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "62554544-3427-4888-b586-2889602d1d77", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "62554544-3427-4888-b586-2889602d1d77", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "62554544-3427-4888-b586-2889602d1d77", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "62554544-3427-4888-b586-2889602d1d77", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "62554544-3427-4888-b586-2889602d1d77", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "6da3ee90-4755-43db-b385-1c17753a1cd0", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "6da3ee90-4755-43db-b385-1c17753a1cd0", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "6da3ee90-4755-43db-b385-1c17753a1cd0", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "6da3ee90-4755-43db-b385-1c17753a1cd0", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "6da3ee90-4755-43db-b385-1c17753a1cd0", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "7a48550e-dc0b-4b70-8327-a244546668ba", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "7a48550e-dc0b-4b70-8327-a244546668ba", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "7a48550e-dc0b-4b70-8327-a244546668ba", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "7a48550e-dc0b-4b70-8327-a244546668ba", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "7a48550e-dc0b-4b70-8327-a244546668ba", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "86f1c0df-49ec-4c24-a480-b2ae4868a6dd", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "86f1c0df-49ec-4c24-a480-b2ae4868a6dd", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "86f1c0df-49ec-4c24-a480-b2ae4868a6dd", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "86f1c0df-49ec-4c24-a480-b2ae4868a6dd", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "86f1c0df-49ec-4c24-a480-b2ae4868a6dd", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "8a65286d-3e7f-4675-a2e6-173ba41a6d6b", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "8a65286d-3e7f-4675-a2e6-173ba41a6d6b", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "8a65286d-3e7f-4675-a2e6-173ba41a6d6b", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "8a65286d-3e7f-4675-a2e6-173ba41a6d6b", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "8a65286d-3e7f-4675-a2e6-173ba41a6d6b", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "a3ef3d0b-34ec-4d55-87b4-ebcc89450185", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "a3ef3d0b-34ec-4d55-87b4-ebcc89450185", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "a3ef3d0b-34ec-4d55-87b4-ebcc89450185", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "a3ef3d0b-34ec-4d55-87b4-ebcc89450185", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "a3ef3d0b-34ec-4d55-87b4-ebcc89450185", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "be5c6a37-37d5-47e3-9f27-eaf664f44a0d", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "be5c6a37-37d5-47e3-9f27-eaf664f44a0d", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "be5c6a37-37d5-47e3-9f27-eaf664f44a0d", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "be5c6a37-37d5-47e3-9f27-eaf664f44a0d", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "be5c6a37-37d5-47e3-9f27-eaf664f44a0d", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "f7015789-0efa-4b3a-91f8-b9d7c3595830", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "f7015789-0efa-4b3a-91f8-b9d7c3595830", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "f7015789-0efa-4b3a-91f8-b9d7c3595830", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "f7015789-0efa-4b3a-91f8-b9d7c3595830", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "ArchetypeBaseStats",
                keyColumns: new[] { "ArchetypeId", "AttributeId" },
                keyValues: new object[] { "f7015789-0efa-4b3a-91f8-b9d7c3595830", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "146d170c-eafd-4fcf-863b-f09a1f538c77" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "2a868a0a-ca9d-4ad7-9018-e8c4036e629b" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "5395dda5-7719-480c-affe-d7aedb5b9619" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "56a2c3fe-ca09-4c01-9858-849bcb90ae69" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "7bb839c8-22a2-416d-a0fe-677b60692e9c" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "7bfc376b-1c76-4a27-aacc-ecb04b5ad244" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "988e8c69-7699-43b7-a4f4-8e81dbfecb24" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "9a9b52bd-fda3-4770-97d3-1127aa2f84d5" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "a258d09f-4955-47cb-828a-bd1ba0002639" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "aff71647-ab27-43e7-a4fc-622a519b04b9" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "c59803da-e984-4774-b882-9bda4b49d18b" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "c6cb176b-fb25-4365-80af-ec885bc95a5e" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "ccdc816f-2a5b-4777-88f8-83139ef0309f" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "cfe59db6-d4cb-4cc4-a9be-04bb0d7cb29d" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "88ca61cc-e2ba-432a-82f9-8227baaef015", "f2373206-0d78-4621-a317-c509fd28026e" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "f7f28138-d10f-4fe4-b92e-9b451a0a6112" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "aa1105ef-60ad-49b9-92bd-2659942c0ff7", "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c" });

            migrationBuilder.DeleteData(
                table: "CampaignApplications",
                keyColumn: "Id",
                keyValue: "082b02c3-631f-4818-8f41-d0e8e08d2c94");

            migrationBuilder.DeleteData(
                table: "CampaignApplications",
                keyColumn: "Id",
                keyValue: "13d6d8e6-e6bf-4c96-9d96-0d4c28dfb750");

            migrationBuilder.DeleteData(
                table: "CampaignApplications",
                keyColumn: "Id",
                keyValue: "1d9d6a94-5d9d-476c-b088-bc7dc5be0896");

            migrationBuilder.DeleteData(
                table: "CampaignApplications",
                keyColumn: "Id",
                keyValue: "21808ace-78ad-4e3b-be6e-e5469637bd7e");

            migrationBuilder.DeleteData(
                table: "CampaignApplications",
                keyColumn: "Id",
                keyValue: "24ea06c9-e33f-485a-99f7-18ea1538002c");

            migrationBuilder.DeleteData(
                table: "CampaignApplications",
                keyColumn: "Id",
                keyValue: "4f4a29bd-0a90-46a4-a9a8-f056cb8e483f");

            migrationBuilder.DeleteData(
                table: "CampaignApplications",
                keyColumn: "Id",
                keyValue: "58263d81-8918-4103-95d4-a6817b3e138d");

            migrationBuilder.DeleteData(
                table: "CampaignApplications",
                keyColumn: "Id",
                keyValue: "86694397-a1be-459e-8bf6-55f7bfc4a20e");

            migrationBuilder.DeleteData(
                table: "CampaignApplications",
                keyColumn: "Id",
                keyValue: "9040f67b-090b-490f-85e6-33cd99a95f68");

            migrationBuilder.DeleteData(
                table: "CampaignApplications",
                keyColumn: "Id",
                keyValue: "94cd4a52-6a1a-4709-910e-d4eae5e65001");

            migrationBuilder.DeleteData(
                table: "CampaignApplications",
                keyColumn: "Id",
                keyValue: "abdc2992-ced6-472b-9b4e-a051f725c093");

            migrationBuilder.DeleteData(
                table: "CampaignApplications",
                keyColumn: "Id",
                keyValue: "b619a6f0-d323-42cb-830d-a89a636ca4b8");

            migrationBuilder.DeleteData(
                table: "CampaignApplications",
                keyColumn: "Id",
                keyValue: "ba6cffd0-0c5b-45a2-97a6-df03cb44ebd6");

            migrationBuilder.DeleteData(
                table: "CampaignApplications",
                keyColumn: "Id",
                keyValue: "d097795e-285c-46f9-9890-aa3828ff35b2");

            migrationBuilder.DeleteData(
                table: "CampaignApplications",
                keyColumn: "Id",
                keyValue: "e4953508-a4a4-4bde-9df1-d4677320e777");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "022fe260-dab6-44bb-9d79-10121df5db1d");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "02ba951e-4c6b-4eb1-9565-f72009e7cada");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "0341668a-ba03-4b1a-97fb-b7ff7c806f5d");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "16d990a7-5b51-49fd-a13c-81a904ac5b72");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "1d5aede9-6362-42f3-a0a0-8cd2597d0527");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "28b0e5c3-e829-444a-bd1e-496602e80827");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "2d9a8cc4-1fcf-4bc4-87e7-8d128286695a");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "3eae6876-45ae-474c-a25f-d537a5295ea6");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "510e0835-aab3-4a00-8ab6-3a3cfb5cb086");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "559457ea-9203-44b9-a418-b72215a47242");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "55f5f368-5f94-4d5d-9c37-f80b556ad188");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "5612400b-e63c-41f8-b7bf-4d32343c96fe");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "5a05be97-e02e-4339-824c-05f826e24922");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "5c89ee6a-74cc-47a8-bac9-63b232185a9d");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "69290af9-e0ce-4402-af4b-e9663f3b12fc");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "6febade6-f319-45d4-ba4b-298ae4b84e62");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "756dc51b-cf0e-4f05-950f-89ce3f4ab35a");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "7ed62ce3-3429-420e-945f-c671cb42413b");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "83139f81-3e9c-4538-88b0-0ea7132404d0");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "8530997a-2443-424f-bd04-3a163ace59ec");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "884370ba-4561-41ce-86e7-e3dfc0b9584a");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "8dc69ce9-0dae-4c77-b879-3454ff07b030");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "937dfd3f-1afd-49f0-8375-4013a2bb3b54");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "937e94fd-7d6b-4e48-81e0-a2a60043385a");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "9756b576-b99a-4661-8779-23381b81580a");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "9c0844f4-c5c7-4df7-8854-24f7152665a6");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "9f444aaf-3415-46a9-bffe-67949103cc53");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "a4dbbf3e-3701-4cfe-9218-f836f9f34f03");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "a535c969-5d4b-481b-b679-72e6f84dd94f");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "af1231b8-0299-41b4-bd40-bada4718838a");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "c505b762-bc9d-4b8c-8074-d257676adbf7");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "cbe44c4e-3565-4486-9f33-443848c4b5cf");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "d2c54963-ef1b-4575-bb8f-3af89833a4f1");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "d48663cb-4e64-4a8b-9f31-eedacbebc7b8");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "f47a50ce-b959-46c1-967b-697d9f6bb57f");

            migrationBuilder.DeleteData(
                table: "CampaignChatMessages",
                keyColumn: "Id",
                keyValue: "f936da1d-48d8-4d29-892a-3b226fb60ef1");

            migrationBuilder.DeleteData(
                table: "CampaignInvitations",
                keyColumn: "Id",
                keyValue: "02e228da-9933-4593-81f4-02b5b8de5b77");

            migrationBuilder.DeleteData(
                table: "CampaignInvitations",
                keyColumn: "Id",
                keyValue: "1787b6a7-7fa9-4724-ac3f-e3a3c711f8e9");

            migrationBuilder.DeleteData(
                table: "CampaignInvitations",
                keyColumn: "Id",
                keyValue: "527f07c4-7584-4183-bcb5-bad9f4443b67");

            migrationBuilder.DeleteData(
                table: "CampaignInvitations",
                keyColumn: "Id",
                keyValue: "68cc3caa-424a-45cf-977a-fbaada05ef1b");

            migrationBuilder.DeleteData(
                table: "CampaignInvitations",
                keyColumn: "Id",
                keyValue: "787e34ee-ee5b-438a-98de-f3c250b27a19");

            migrationBuilder.DeleteData(
                table: "CampaignInvitations",
                keyColumn: "Id",
                keyValue: "842176c8-2cbf-4f97-b753-3afcf16e7aaf");

            migrationBuilder.DeleteData(
                table: "CampaignInvitations",
                keyColumn: "Id",
                keyValue: "86dde4e4-9e12-4663-aea1-d953478c63a7");

            migrationBuilder.DeleteData(
                table: "CampaignInvitations",
                keyColumn: "Id",
                keyValue: "8a413ba0-19dd-40c7-a028-3b56100756b2");

            migrationBuilder.DeleteData(
                table: "CampaignInvitations",
                keyColumn: "Id",
                keyValue: "8c581454-579f-4743-8d80-ab5236dccc1f");

            migrationBuilder.DeleteData(
                table: "CampaignInvitations",
                keyColumn: "Id",
                keyValue: "a2a4434b-771d-4bbd-b824-0ab493e660dd");

            migrationBuilder.DeleteData(
                table: "CampaignInvitations",
                keyColumn: "Id",
                keyValue: "a2d5bc50-ee48-46f9-82ab-edc6b6385716");

            migrationBuilder.DeleteData(
                table: "CampaignInvitations",
                keyColumn: "Id",
                keyValue: "b72354fb-7bd3-44a4-8fd4-220d04690112");

            migrationBuilder.DeleteData(
                table: "CampaignInvitations",
                keyColumn: "Id",
                keyValue: "cc07d0e9-707b-425f-ad88-73efc69a2381");

            migrationBuilder.DeleteData(
                table: "CampaignInvitations",
                keyColumn: "Id",
                keyValue: "f06f49a2-23c2-432f-be78-410e1a0b5d6b");

            migrationBuilder.DeleteData(
                table: "CampaignInvitations",
                keyColumn: "Id",
                keyValue: "fa7c6d99-4d58-4d73-b48c-67bf9d575bf0");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "00656682-c127-4b47-8d59-d04bfa5b0dcd");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "0345bff9-6d82-4f17-a7b3-c2404643681f");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "0c6ae536-3163-480d-a733-40b085b5a956");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "10c25d66-eb3a-4089-a7c5-828e2f088635");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "12fac003-7312-4347-b01a-8f869526b576");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "2d70438b-2d72-4839-b268-25a396ddacd7");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "4af4572f-72ec-4e76-9e34-a471bdfa34e9");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "55577485-dda0-4425-878e-2314910de3e9");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "5bec6f2e-f2ff-44c8-b05c-22f053901188");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "6c0f3eca-21c5-4f39-aba5-7af239d623a9");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "6c293956-4910-4e72-b86e-a7319f6ba56d");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "7122674b-e34c-4b6a-9322-27e0af2e3ca1");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "7b9cb335-a50f-4163-b1ec-cd1b0609ddb6");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "8fe0ec2e-f8fa-4144-8ac0-1c391c08883b");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "91ddafa6-afe1-47a6-945c-4353474bfef7");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "9b1c0cf4-490c-40dc-8753-03ce4216fe08");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "a0e5dd55-8c43-4dc0-8198-4ac0ed26cca8");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "a4a4b347-25aa-4a49-a1ad-518e4e9113f7");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "b0aa6a9b-e20c-4889-982a-f163922595d3");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "b33c85a0-140f-4016-ae72-004a65cdb38a");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "b5064966-e223-46c1-8968-72ef1690f6c1");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "b9ff56d4-fd50-404f-b587-9c9f6c0f5598");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "ca0b989f-a305-4a31-8567-9ae745873945");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "d69a00b3-24e7-4898-b2b3-7d059e0b6c48");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "d78c6d49-6080-4e10-94d9-60637b915de9");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "d905cc01-687c-4b27-9720-e1f6bc233704");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "e5992e24-078b-49c7-abde-53af48983d01");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "e7e40489-2c27-4f43-8bba-1566e392af49");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "fb569295-3ac6-4324-a4b2-94338d682a25");

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "243a7e78-bc02-47a3-b5b1-e724ed62a43d", "01fae2d0-4717-4a8b-a076-d83b694b259e" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "785bf449-baeb-485b-ad09-02bd5821dd01", "056ceacf-b97c-4598-bd65-9ee888f3b7bb" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "dec58c77-5d69-4cca-848c-e9fa5045ed92", "109d1764-2a33-4fee-990a-557224243b44" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "f367e9af-7885-463a-8bfa-8798956a2368", "109d1764-2a33-4fee-990a-557224243b44" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "2c8af232-9043-406d-9926-83c560cbe79f", "2ac7ac9a-48cc-4bd5-9fb9-7baa46a96c64" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "051a2f31-2f6e-40df-9be8-a34796c4de58", "38ad52b0-bac7-4485-83c7-ef3b778cbe81" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "62c3cefd-0b0b-4389-9fa8-58ee791942b3", "38ad52b0-bac7-4485-83c7-ef3b778cbe81" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "2c8af232-9043-406d-9926-83c560cbe79f", "3eae9e6a-aec4-4b0d-a6d5-89447461fbdd" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "6bccb580-6dea-42ed-8307-e7c8f7cdcc8e", "3eae9e6a-aec4-4b0d-a6d5-89447461fbdd" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "1f5aae59-30a1-4a46-b121-263c71002bc3", "49bb99fb-a4c6-4bd0-a9a1-f26ffc584be9" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "f0aa13aa-f90e-48a3-b863-0d34138887d9", "49bb99fb-a4c6-4bd0-a9a1-f26ffc584be9" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "a6bb8b4d-ab81-477f-ba9b-743f3203ed19", "5f281eb0-b393-41fe-b3dc-6b280dddf4a6" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "e4911cf9-046f-4a70-8b6f-450b9370cc01", "5f281eb0-b393-41fe-b3dc-6b280dddf4a6" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "dec58c77-5d69-4cca-848c-e9fa5045ed92", "67b8d640-4b45-4936-bd10-10dd2c1143a2" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "a19d2bc6-0dbc-4145-9a1b-bd8b7ebc688e", "81c6c3a5-37dc-49fb-a1d7-e1df66838a42" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "d27a67ac-34f5-4323-bb9d-a0f0db07a749", "81c6c3a5-37dc-49fb-a1d7-e1df66838a42" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "dec58c77-5d69-4cca-848c-e9fa5045ed92", "84f86d2c-ca40-497a-b91f-a92fa837da94" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "f367e9af-7885-463a-8bfa-8798956a2368", "84f86d2c-ca40-497a-b91f-a92fa837da94" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "a19d2bc6-0dbc-4145-9a1b-bd8b7ebc688e", "8643154a-424b-4ed6-b234-028a33567bf5" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "604ac9a0-db70-49b9-8cf0-f10415a71180", "8f932ed6-0c90-41b6-80fd-0c46e6bf4e91" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "50471d80-099c-44ee-ba03-5edbc6be7b6a", "94eeb493-cc41-4089-87b3-dc648bdd2052" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "fabedb33-bfcb-4357-b2e3-2f35bc943f5b", "96261909-8498-4e50-a53d-ddedea463cce" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "62c3cefd-0b0b-4389-9fa8-58ee791942b3", "a4575fba-34c4-4357-bd4f-6e7341d80106" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "2e8e8bb7-dd43-432c-8d53-1d14c00d9be9", "c6c9f0f5-37aa-4634-a8b4-6254fb33fe3d" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "a6bb8b4d-ab81-477f-ba9b-743f3203ed19", "c6c9f0f5-37aa-4634-a8b4-6254fb33fe3d" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "395b3385-3de8-4511-85d4-cc7e710e79c5", "d42c9cc0-ce40-4cb2-a2ed-7d4fcab20ff4" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "785bf449-baeb-485b-ad09-02bd5821dd01", "d42c9cc0-ce40-4cb2-a2ed-7d4fcab20ff4" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "4ebe168a-85c1-429a-98bb-23d43bbfa43f", "d4ef399a-55c8-49ea-a6b6-2bb606099631" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "22866373-a764-4535-a4d1-087c2ec29233", "d8b9cbf2-7f79-40da-b254-28ae5c0381cc" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "a2702c2b-596e-4cb4-9840-554d0895cc75", "d8b9cbf2-7f79-40da-b254-28ae5c0381cc" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "051a2f31-2f6e-40df-9be8-a34796c4de58", "edf71213-537f-4d46-ba85-463a07abcf95" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "c6eadbc4-9dc4-4ee9-96de-a27abc5738d9", "edf71213-537f-4d46-ba85-463a07abcf95" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "a081220c-61ba-4cc8-ba2f-6f4bf753c4ba", "f26f971e-e28e-483a-b46c-07ab7613c67f" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "fabedb33-bfcb-4357-b2e3-2f35bc943f5b", "f26f971e-e28e-483a-b46c-07ab7613c67f" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "22866373-a764-4535-a4d1-087c2ec29233", "f63a5121-8529-4d11-8db8-6931b47ba551" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "e5b05489-9018-47a2-9373-ba46773c9aee", "f63a5121-8529-4d11-8db8-6931b47ba551" });

            migrationBuilder.DeleteData(
                table: "CampaignTaskAssignments",
                keyColumns: new[] { "CampaignMemberId", "CampaignTaskId" },
                keyValues: new object[] { "77220d5b-c78e-4fb4-b64f-70d4f8e4701c", "fdd527ba-093f-4461-826e-40aac4a6ea1c" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "37ee8c76-cec6-4506-8984-54064d598eb7", "28c3b678-86ee-4d76-bd89-8668d48caad4" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "37ee8c76-cec6-4506-8984-54064d598eb7", "3d6f9d64-7239-48e4-a69a-3a8d08f42f05" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "37ee8c76-cec6-4506-8984-54064d598eb7", "e012b215-35bd-4dab-8963-11cd19e26722" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "39ffb601-e40e-481a-89d1-0af853d4009c", "0026d3ce-1d64-4af8-8b43-9f845db717f7" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "39ffb601-e40e-481a-89d1-0af853d4009c", "3e4b20c4-c22c-4f45-ba95-23a3b333105f" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "0f4e268d-ecac-4e28-a050-88dd0864185c" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "28c3b678-86ee-4d76-bd89-8668d48caad4" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "48725471-9d1c-43f4-939f-1c007393a169", "e012b215-35bd-4dab-8963-11cd19e26722" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "65163077-856e-441c-b693-fc10a5adf5df", "4ff5de11-d7c4-4bf7-a5f0-cb5a5e5905ff" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "be7f8a5c-0d15-4e1a-8281-20bab3295390" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "c4b3dfbe-1557-4b65-8c53-25796f29a603" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "77aa4528-eab4-4051-a274-4eae72e3ab08", "28c3b678-86ee-4d76-bd89-8668d48caad4" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "77aa4528-eab4-4051-a274-4eae72e3ab08", "3e4b20c4-c22c-4f45-ba95-23a3b333105f" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "28c3b678-86ee-4d76-bd89-8668d48caad4" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "59eee640-1cd0-4841-be33-39f5e21daacc" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "c4b3dfbe-1557-4b65-8c53-25796f29a603" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "fc9ac4aa-ff9f-4865-96fc-6c0b6b4714cc" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "7bed9681-2c6d-43b5-a7f6-20fe452348f6", "e012b215-35bd-4dab-8963-11cd19e26722" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "59eee640-1cd0-4841-be33-39f5e21daacc" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "d23433ed-7afe-4b87-bbd2-fbd465d2e479" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "81e0e563-67c9-49d6-a77d-da9a56b53444", "0026d3ce-1d64-4af8-8b43-9f845db717f7" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "aabd673c-482c-4a65-a8cd-69a11f1dc2c9" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "be7f8a5c-0d15-4e1a-8281-20bab3295390" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "c4b3dfbe-1557-4b65-8c53-25796f29a603" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "9abd8b63-b98b-46f7-a523-de44ce70e38f", "0f4e268d-ecac-4e28-a050-88dd0864185c" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "9abd8b63-b98b-46f7-a523-de44ce70e38f", "8d72e371-ad39-447f-a6a3-17c003848fc9" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "a400933c-19ca-49af-bfbe-3b0abb1297d4", "4ff5de11-d7c4-4bf7-a5f0-cb5a5e5905ff" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "a400933c-19ca-49af-bfbe-3b0abb1297d4", "510bcc38-91f6-42d1-816d-1b78ddc9fac6" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "3c279956-69b1-4e1e-b806-c6c44d311f70" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "aabd673c-482c-4a65-a8cd-69a11f1dc2c9" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "fc9ac4aa-ff9f-4865-96fc-6c0b6b4714cc" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "fc9ac4aa-ff9f-4865-96fc-6c0b6b4714cc" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "3c279956-69b1-4e1e-b806-c6c44d311f70" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "b22002f4-dc89-46d2-9438-dd8a77b2dc10" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "b831ff08-eaab-4756-bec3-b1c1224585b0", "59eee640-1cd0-4841-be33-39f5e21daacc" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "bba84457-0286-4488-8260-686176d9e267", "8d72e371-ad39-447f-a6a3-17c003848fc9" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "bba84457-0286-4488-8260-686176d9e267", "b22002f4-dc89-46d2-9438-dd8a77b2dc10" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "bba84457-0286-4488-8260-686176d9e267", "c4b3dfbe-1557-4b65-8c53-25796f29a603" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "0f4e268d-ecac-4e28-a050-88dd0864185c" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "b6c45f50-8142-4b9b-8d81-8a837ffc4dfe" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "d00f9989-9d58-4ff2-a711-0685798c3490", "aabd673c-482c-4a65-a8cd-69a11f1dc2c9" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "d00f9989-9d58-4ff2-a711-0685798c3490", "c4b3dfbe-1557-4b65-8c53-25796f29a603" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "59eee640-1cd0-4841-be33-39f5e21daacc" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "ebedb21f-e5c4-4955-bf9b-6d0200928206", "3d6f9d64-7239-48e4-a69a-3a8d08f42f05" });

            migrationBuilder.DeleteData(
                table: "CharacterItems",
                keyColumns: new[] { "CharacterId", "ItemId" },
                keyValues: new object[] { "fa25dfe6-74e1-4613-9224-d5d8873d6f31", "3d6f9d64-7239-48e4-a69a-3a8d08f42f05" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "37ee8c76-cec6-4506-8984-54064d598eb7", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "37ee8c76-cec6-4506-8984-54064d598eb7", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "37ee8c76-cec6-4506-8984-54064d598eb7", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "37ee8c76-cec6-4506-8984-54064d598eb7", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "37ee8c76-cec6-4506-8984-54064d598eb7", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "39ffb601-e40e-481a-89d1-0af853d4009c", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "39ffb601-e40e-481a-89d1-0af853d4009c", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "39ffb601-e40e-481a-89d1-0af853d4009c", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "39ffb601-e40e-481a-89d1-0af853d4009c", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "39ffb601-e40e-481a-89d1-0af853d4009c", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "48725471-9d1c-43f4-939f-1c007393a169", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "48725471-9d1c-43f4-939f-1c007393a169", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "48725471-9d1c-43f4-939f-1c007393a169", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "48725471-9d1c-43f4-939f-1c007393a169", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "48725471-9d1c-43f4-939f-1c007393a169", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "65163077-856e-441c-b693-fc10a5adf5df", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "65163077-856e-441c-b693-fc10a5adf5df", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "65163077-856e-441c-b693-fc10a5adf5df", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "65163077-856e-441c-b693-fc10a5adf5df", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "65163077-856e-441c-b693-fc10a5adf5df", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "70228b72-9a0c-409c-b1b9-bb02fbb67af3", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "77aa4528-eab4-4051-a274-4eae72e3ab08", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "77aa4528-eab4-4051-a274-4eae72e3ab08", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "77aa4528-eab4-4051-a274-4eae72e3ab08", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "77aa4528-eab4-4051-a274-4eae72e3ab08", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "77aa4528-eab4-4051-a274-4eae72e3ab08", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7968b23e-b4e1-4017-a3f6-73a65bab4b8a", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7bed9681-2c6d-43b5-a7f6-20fe452348f6", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7bed9681-2c6d-43b5-a7f6-20fe452348f6", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7bed9681-2c6d-43b5-a7f6-20fe452348f6", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7bed9681-2c6d-43b5-a7f6-20fe452348f6", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7bed9681-2c6d-43b5-a7f6-20fe452348f6", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "7d9d10fb-961b-4795-a2e4-50b1adecc8d4", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "81e0e563-67c9-49d6-a77d-da9a56b53444", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "81e0e563-67c9-49d6-a77d-da9a56b53444", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "81e0e563-67c9-49d6-a77d-da9a56b53444", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "81e0e563-67c9-49d6-a77d-da9a56b53444", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "81e0e563-67c9-49d6-a77d-da9a56b53444", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "97b86da6-da6a-4d26-9bc0-63b8924e65c6", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "9abd8b63-b98b-46f7-a523-de44ce70e38f", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "9abd8b63-b98b-46f7-a523-de44ce70e38f", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "9abd8b63-b98b-46f7-a523-de44ce70e38f", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "9abd8b63-b98b-46f7-a523-de44ce70e38f", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "9abd8b63-b98b-46f7-a523-de44ce70e38f", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "a400933c-19ca-49af-bfbe-3b0abb1297d4", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "a400933c-19ca-49af-bfbe-3b0abb1297d4", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "a400933c-19ca-49af-bfbe-3b0abb1297d4", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "a400933c-19ca-49af-bfbe-3b0abb1297d4", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "a400933c-19ca-49af-bfbe-3b0abb1297d4", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "a8674c39-57ce-43d1-a632-e9e84cdf1f50", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "ac10dda2-3bc0-4591-9caa-0879fa1bfb87", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "adfb3e9c-a54c-4d2f-9839-8c917dcbed41", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "b831ff08-eaab-4756-bec3-b1c1224585b0", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "b831ff08-eaab-4756-bec3-b1c1224585b0", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "b831ff08-eaab-4756-bec3-b1c1224585b0", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "b831ff08-eaab-4756-bec3-b1c1224585b0", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "b831ff08-eaab-4756-bec3-b1c1224585b0", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "bba84457-0286-4488-8260-686176d9e267", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "bba84457-0286-4488-8260-686176d9e267", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "bba84457-0286-4488-8260-686176d9e267", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "bba84457-0286-4488-8260-686176d9e267", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "bba84457-0286-4488-8260-686176d9e267", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "d00f9989-9d58-4ff2-a711-0685798c3490", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "d00f9989-9d58-4ff2-a711-0685798c3490", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "d00f9989-9d58-4ff2-a711-0685798c3490", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "d00f9989-9d58-4ff2-a711-0685798c3490", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "d00f9989-9d58-4ff2-a711-0685798c3490", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "d8ece330-4af8-4bc1-a6c4-22e31c2cc519", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "ebedb21f-e5c4-4955-bf9b-6d0200928206", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "ebedb21f-e5c4-4955-bf9b-6d0200928206", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "ebedb21f-e5c4-4955-bf9b-6d0200928206", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "ebedb21f-e5c4-4955-bf9b-6d0200928206", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "ebedb21f-e5c4-4955-bf9b-6d0200928206", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "fa25dfe6-74e1-4613-9224-d5d8873d6f31", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "fa25dfe6-74e1-4613-9224-d5d8873d6f31", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "fa25dfe6-74e1-4613-9224-d5d8873d6f31", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "fa25dfe6-74e1-4613-9224-d5d8873d6f31", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "CharacterStats",
                keyColumns: new[] { "CharacterId", "StatId" },
                keyValues: new object[] { "fa25dfe6-74e1-4613-9224-d5d8873d6f31", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "0026d3ce-1d64-4af8-8b43-9f845db717f7", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "0f4e268d-ecac-4e28-a050-88dd0864185c", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "0f4e268d-ecac-4e28-a050-88dd0864185c", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "22abfdd3-d965-427e-b1a6-634be2353d5e", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "28c3b678-86ee-4d76-bd89-8668d48caad4", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "3c279956-69b1-4e1e-b806-c6c44d311f70", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "3d6f9d64-7239-48e4-a69a-3a8d08f42f05", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "3d6f9d64-7239-48e4-a69a-3a8d08f42f05", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "3e4b20c4-c22c-4f45-ba95-23a3b333105f", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "4ff5de11-d7c4-4bf7-a5f0-cb5a5e5905ff", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "510bcc38-91f6-42d1-816d-1b78ddc9fac6", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "59eee640-1cd0-4841-be33-39f5e21daacc", "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "8d72e371-ad39-447f-a6a3-17c003848fc9", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "8d72e371-ad39-447f-a6a3-17c003848fc9", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "aabd673c-482c-4a65-a8cd-69a11f1dc2c9", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "b22002f4-dc89-46d2-9438-dd8a77b2dc10", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "b6c45f50-8142-4b9b-8d81-8a837ffc4dfe", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "be7f8a5c-0d15-4e1a-8281-20bab3295390", "13828cf8-76ec-4356-82a0-f8e83a050e8a" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "c4b3dfbe-1557-4b65-8c53-25796f29a603", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "cb5f099c-aca2-4b94-a992-e170135d0ef5", "ae8b38e7-f5a4-4615-8c61-a6a665b37921" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "cb5f099c-aca2-4b94-a992-e170135d0ef5", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "d23433ed-7afe-4b87-bbd2-fbd465d2e479", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "e012b215-35bd-4dab-8963-11cd19e26722", "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51" });

            migrationBuilder.DeleteData(
                table: "ItemAttributeBonus",
                keyColumns: new[] { "ItemId", "StatId" },
                keyValues: new object[] { "fc9ac4aa-ff9f-4865-96fc-6c0b6b4714cc", "e885fed5-7b71-4394-b9cb-a86dd5bad121" });

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "096214e9-d893-4130-99ac-6d6fc0c0f38b");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "1fed03f2-2e2d-4957-8d07-016fc96bcff8");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "237a4e96-e327-4f0c-a2e8-ee4403d363b5");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "3307dc38-66e3-4aba-b55d-be6cb7f8e5cb");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "3cf8971d-644d-4fb0-9b62-d1b620a3de75");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "41dfce26-e0c7-470c-bbbd-b6f84bc2aac6");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "4ac731f6-a28a-4bbf-9fca-b8acb881c9e8");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "625830ee-6fa4-4e71-9d7c-37e035ae2784");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "6cf29522-eff5-4c28-b50a-1ae15a7b8152");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "80b696af-020c-477e-a043-cc8937e38a69");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "88798644-0056-4924-8a26-20abc1321508");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "8b49e62a-36ca-44b1-b9a3-b80edfffb4b1");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "8d69eb24-6364-4274-873d-d8e6542b26f9");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "a34ec617-d4b0-4fd4-9425-26df96c42e13");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "be1a920e-90d9-4565-bd2f-311619f0ac13");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "c9fbd978-d364-4eb9-8dd1-8ac66ffc4e15");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "db51fb43-5610-4d4a-bf68-b7eafabb8dac");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "efc00a10-278b-4125-bd77-afa7bf44d351");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "f598fef7-bf19-4e6f-bf8f-72b5a22e055e");

            migrationBuilder.DeleteData(
                table: "JournalEntries",
                keyColumn: "Id",
                keyValue: "feaa9a95-cda7-4a1a-83c6-c4d84598360e");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "19075493-ac77-4a4c-93c2-2a8777e128fc");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "1b46fadd-6124-4ee3-9e80-5af8337a46d0");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "1f639be4-452c-45b3-a6f7-3f474f8c7f8e");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "20e31714-0b58-46c0-8128-22d5b285b4bb");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "3503166d-7184-4e20-97eb-5e542c3b2ae4");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "38758817-83b6-4430-b09e-5e791c91c31f");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "3cd83a0b-ddab-481a-9a87-00f538a1c8f8");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "42774de7-af83-4ccf-84a7-bccbe19238fc");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "4938da52-a846-4331-b32e-3271e938b0f6");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "4beeb245-5712-4fba-ac86-2d4d02e158e6");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "4c4ef73e-53d8-4b50-a1c1-513047c92ae7");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "4d3dddef-cf83-44db-9dae-9e15cce3e1c7");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "507a1e82-a12d-430c-bd2b-f9dc15615fbc");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "5a0c90ac-1dc2-4b6e-921b-702ad5e87c25");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "616d59dd-0ce9-423a-b4df-1e8facb1cfa1");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "6fdbfa67-55dc-4b0a-8d50-c6fb7fefbf29");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "70f79c72-0626-4a80-888d-2ced3b89fbff");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "76097a6b-98e7-492d-9748-b5b5269fe324");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "7cb7dc8a-b24b-46e7-8379-060f92cca964");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "8a6bc1f1-ffca-4247-930e-51e657971416");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "8e73b646-7ffd-4106-8426-2238810bb46e");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "938590d6-a3a6-4d1e-91a4-42385a62a9e8");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "96b0d46b-eabb-40bb-8a2a-a29ce6802696");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "98f063d6-8b14-4122-a3d2-d294ebde128b");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "99d7be5b-0c23-4fe4-ade7-932c7a232455");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "9c8ebc7e-161a-4a2a-96b6-d93805a18127");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "aaa3c101-0e72-4283-bc74-79006179b864");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "ab3b0357-ea2c-4acf-8695-347a2a6001fc");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "ac16715b-2dd4-4bed-b0a4-6022f8712c1b");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "b286b204-7791-4197-bb6f-ad15672ab59e");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "b2b22cff-90bd-4c56-983d-742b070c3ace");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "bc895d5c-da61-4768-82c0-bd1866d7d516");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "cb905fd0-83da-45d7-a759-1b292ad15f85");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "d4430214-de46-41ca-b983-1df76de43e86");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "e775635d-5733-4008-9e9d-76a515394a43");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "e9683aca-ecc1-467a-b46e-02ab132eba14");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "eb18616b-9e6a-45e6-a6df-8ea11d433602");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "f6deae13-ae1c-4c3b-b404-1d998f147902");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "fe736c52-cf4d-4ab9-ba20-bbab73eda55a");

            migrationBuilder.DeleteData(
                table: "Notification",
                keyColumn: "Id",
                keyValue: "ffcf5eca-1894-416a-82ce-1277855742ba");

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "45b7639d-1e87-4333-8d72-1aa432e65985", "1bcd34e5-36de-4e81-922c-83ab88884b45" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "45b7639d-1e87-4333-8d72-1aa432e65985", "22b72e8c-3a7e-4791-8f14-41b0520b0ecf" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "45b7639d-1e87-4333-8d72-1aa432e65985", "5a4c9d15-834e-40d4-8c25-7798f26dc9a9" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "4dbeb0ae-6a3b-40a9-861a-970806a587a5", "22b72e8c-3a7e-4791-8f14-41b0520b0ecf" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "4dbeb0ae-6a3b-40a9-861a-970806a587a5", "2bf68bf6-bf1d-4947-9074-09aa9f1a8858" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "4dbeb0ae-6a3b-40a9-861a-970806a587a5", "72c7de63-227b-43cf-bab1-78381458cfea" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "5ae95d20-6215-4afc-86d4-7b29ff168698", "0ec5c8b1-3d04-4383-856f-92bbf685fcd1" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "5ae95d20-6215-4afc-86d4-7b29ff168698", "3361fed9-4cde-49ba-937a-62e765b75f13" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "5ae95d20-6215-4afc-86d4-7b29ff168698", "e2c9f11b-ea88-4bd9-a446-d71c8d7db318" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "5c40eeb6-0083-4d03-9a90-55e47566d7ae", "ce9f4607-69b8-436f-87f3-de62b3223ad3" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "5c40eeb6-0083-4d03-9a90-55e47566d7ae", "e2c9f11b-ea88-4bd9-a446-d71c8d7db318" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "779450e6-0525-4b96-8f27-db90df70b9d7", "17e7e995-2d9b-421a-aaec-13aeda8d35d5" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "779450e6-0525-4b96-8f27-db90df70b9d7", "351e8469-cbef-4656-a244-13027be7ddc6" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "779450e6-0525-4b96-8f27-db90df70b9d7", "ce9f4607-69b8-436f-87f3-de62b3223ad3" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "1bcd34e5-36de-4e81-922c-83ab88884b45" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "5a4c9d15-834e-40d4-8c25-7798f26dc9a9" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "81cb9eb5-cfc8-4ddd-b997-21589165dca9", "ce9f4607-69b8-436f-87f3-de62b3223ad3" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "a662e053-254f-4a2d-a87b-6e1bbbbabbdd", "17e7e995-2d9b-421a-aaec-13aeda8d35d5" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "a662e053-254f-4a2d-a87b-6e1bbbbabbdd", "1bcd34e5-36de-4e81-922c-83ab88884b45" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "a662e053-254f-4a2d-a87b-6e1bbbbabbdd", "2bf68bf6-bf1d-4947-9074-09aa9f1a8858" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "b19551f9-2da2-4a07-9c5b-b30d13656888", "17e7e995-2d9b-421a-aaec-13aeda8d35d5" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "b19551f9-2da2-4a07-9c5b-b30d13656888", "1bcd34e5-36de-4e81-922c-83ab88884b45" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "b19551f9-2da2-4a07-9c5b-b30d13656888", "22b72e8c-3a7e-4791-8f14-41b0520b0ecf" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "b5ac8e96-3713-44e7-8fda-3da43141cda4", "1bcd34e5-36de-4e81-922c-83ab88884b45" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "b5ac8e96-3713-44e7-8fda-3da43141cda4", "2bf68bf6-bf1d-4947-9074-09aa9f1a8858" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "b5ac8e96-3713-44e7-8fda-3da43141cda4", "351e8469-cbef-4656-a244-13027be7ddc6" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "b5ac8e96-3713-44e7-8fda-3da43141cda4", "e2c9f11b-ea88-4bd9-a446-d71c8d7db318" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "c5280f4f-e897-42cc-884c-488e2c583e2f", "1bcd34e5-36de-4e81-922c-83ab88884b45" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "c5280f4f-e897-42cc-884c-488e2c583e2f", "22b72e8c-3a7e-4791-8f14-41b0520b0ecf" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "d5483d7e-0fab-41fe-8656-db2e04f18d30", "0ec5c8b1-3d04-4383-856f-92bbf685fcd1" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "d5483d7e-0fab-41fe-8656-db2e04f18d30", "1bcd34e5-36de-4e81-922c-83ab88884b45" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "d5483d7e-0fab-41fe-8656-db2e04f18d30", "72c7de63-227b-43cf-bab1-78381458cfea" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "e3e281dd-ca0b-4f10-a9d9-38258152fbd1", "351e8469-cbef-4656-a244-13027be7ddc6" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "e3e281dd-ca0b-4f10-a9d9-38258152fbd1", "dac69657-0da8-403f-84ae-b22f795418a1" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "e3e281dd-ca0b-4f10-a9d9-38258152fbd1", "e2c9f11b-ea88-4bd9-a446-d71c8d7db318" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "e890519a-154b-4fa8-aab9-eca020621055", "1bcd34e5-36de-4e81-922c-83ab88884b45" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "e890519a-154b-4fa8-aab9-eca020621055", "72c7de63-227b-43cf-bab1-78381458cfea" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "e890519a-154b-4fa8-aab9-eca020621055", "9c9dcf8f-ee42-4957-9c6f-f6b67aa7f329" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "f04a43aa-6170-4df0-905b-233f09680f86", "3fa3d12d-30a5-41ec-93bd-f709790e3657" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "f04a43aa-6170-4df0-905b-233f09680f86", "5a4c9d15-834e-40d4-8c25-7798f26dc9a9" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "f04a43aa-6170-4df0-905b-233f09680f86", "abbd918e-0ed2-438f-a5c4-0fc51e2e8c8e" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "f2bbafab-da23-469a-b095-b12831b612d6", "1bcd34e5-36de-4e81-922c-83ab88884b45" });

            migrationBuilder.DeleteData(
                table: "campaignTagAssignments",
                keyColumns: new[] { "CampaignId", "CampaignTagId" },
                keyValues: new object[] { "f2bbafab-da23-469a-b095-b12831b612d6", "72c7de63-227b-43cf-bab1-78381458cfea" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "88ca61cc-e2ba-432a-82f9-8227baaef015");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "aa1105ef-60ad-49b9-92bd-2659942c0ff7");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "f2373206-0d78-4621-a317-c509fd28026e");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "051a2f31-2f6e-40df-9be8-a34796c4de58");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "1f5aae59-30a1-4a46-b121-263c71002bc3");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "22866373-a764-4535-a4d1-087c2ec29233");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "243a7e78-bc02-47a3-b5b1-e724ed62a43d");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "2c8af232-9043-406d-9926-83c560cbe79f");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "2e8e8bb7-dd43-432c-8d53-1d14c00d9be9");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "395b3385-3de8-4511-85d4-cc7e710e79c5");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "4ebe168a-85c1-429a-98bb-23d43bbfa43f");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "50471d80-099c-44ee-ba03-5edbc6be7b6a");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "604ac9a0-db70-49b9-8cf0-f10415a71180");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "62c3cefd-0b0b-4389-9fa8-58ee791942b3");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "6bccb580-6dea-42ed-8307-e7c8f7cdcc8e");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "77220d5b-c78e-4fb4-b64f-70d4f8e4701c");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "785bf449-baeb-485b-ad09-02bd5821dd01");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "a081220c-61ba-4cc8-ba2f-6f4bf753c4ba");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "a19d2bc6-0dbc-4145-9a1b-bd8b7ebc688e");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "a2702c2b-596e-4cb4-9840-554d0895cc75");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "a6bb8b4d-ab81-477f-ba9b-743f3203ed19");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "c6eadbc4-9dc4-4ee9-96de-a27abc5738d9");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "d27a67ac-34f5-4323-bb9d-a0f0db07a749");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "dec58c77-5d69-4cca-848c-e9fa5045ed92");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "e4911cf9-046f-4a70-8b6f-450b9370cc01");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "e5b05489-9018-47a2-9373-ba46773c9aee");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "f0aa13aa-f90e-48a3-b863-0d34138887d9");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "f367e9af-7885-463a-8bfa-8798956a2368");

            migrationBuilder.DeleteData(
                table: "CampaignMembers",
                keyColumn: "Id",
                keyValue: "fabedb33-bfcb-4357-b2e3-2f35bc943f5b");

            migrationBuilder.DeleteData(
                table: "CampaignTags",
                keyColumn: "Id",
                keyValue: "0ec5c8b1-3d04-4383-856f-92bbf685fcd1");

            migrationBuilder.DeleteData(
                table: "CampaignTags",
                keyColumn: "Id",
                keyValue: "17e7e995-2d9b-421a-aaec-13aeda8d35d5");

            migrationBuilder.DeleteData(
                table: "CampaignTags",
                keyColumn: "Id",
                keyValue: "1bcd34e5-36de-4e81-922c-83ab88884b45");

            migrationBuilder.DeleteData(
                table: "CampaignTags",
                keyColumn: "Id",
                keyValue: "22b72e8c-3a7e-4791-8f14-41b0520b0ecf");

            migrationBuilder.DeleteData(
                table: "CampaignTags",
                keyColumn: "Id",
                keyValue: "2bf68bf6-bf1d-4947-9074-09aa9f1a8858");

            migrationBuilder.DeleteData(
                table: "CampaignTags",
                keyColumn: "Id",
                keyValue: "3361fed9-4cde-49ba-937a-62e765b75f13");

            migrationBuilder.DeleteData(
                table: "CampaignTags",
                keyColumn: "Id",
                keyValue: "351e8469-cbef-4656-a244-13027be7ddc6");

            migrationBuilder.DeleteData(
                table: "CampaignTags",
                keyColumn: "Id",
                keyValue: "3fa3d12d-30a5-41ec-93bd-f709790e3657");

            migrationBuilder.DeleteData(
                table: "CampaignTags",
                keyColumn: "Id",
                keyValue: "5a4c9d15-834e-40d4-8c25-7798f26dc9a9");

            migrationBuilder.DeleteData(
                table: "CampaignTags",
                keyColumn: "Id",
                keyValue: "72c7de63-227b-43cf-bab1-78381458cfea");

            migrationBuilder.DeleteData(
                table: "CampaignTags",
                keyColumn: "Id",
                keyValue: "9c9dcf8f-ee42-4957-9c6f-f6b67aa7f329");

            migrationBuilder.DeleteData(
                table: "CampaignTags",
                keyColumn: "Id",
                keyValue: "abbd918e-0ed2-438f-a5c4-0fc51e2e8c8e");

            migrationBuilder.DeleteData(
                table: "CampaignTags",
                keyColumn: "Id",
                keyValue: "ce9f4607-69b8-436f-87f3-de62b3223ad3");

            migrationBuilder.DeleteData(
                table: "CampaignTags",
                keyColumn: "Id",
                keyValue: "dac69657-0da8-403f-84ae-b22f795418a1");

            migrationBuilder.DeleteData(
                table: "CampaignTags",
                keyColumn: "Id",
                keyValue: "e2c9f11b-ea88-4bd9-a446-d71c8d7db318");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "01fae2d0-4717-4a8b-a076-d83b694b259e");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "056ceacf-b97c-4598-bd65-9ee888f3b7bb");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "109d1764-2a33-4fee-990a-557224243b44");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "2ac7ac9a-48cc-4bd5-9fb9-7baa46a96c64");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "38ad52b0-bac7-4485-83c7-ef3b778cbe81");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "3eae9e6a-aec4-4b0d-a6d5-89447461fbdd");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "49bb99fb-a4c6-4bd0-a9a1-f26ffc584be9");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "5f281eb0-b393-41fe-b3dc-6b280dddf4a6");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "67b8d640-4b45-4936-bd10-10dd2c1143a2");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "81c6c3a5-37dc-49fb-a1d7-e1df66838a42");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "84f86d2c-ca40-497a-b91f-a92fa837da94");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "8643154a-424b-4ed6-b234-028a33567bf5");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "8f932ed6-0c90-41b6-80fd-0c46e6bf4e91");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "94eeb493-cc41-4089-87b3-dc648bdd2052");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "96261909-8498-4e50-a53d-ddedea463cce");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "a4575fba-34c4-4357-bd4f-6e7341d80106");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "c6c9f0f5-37aa-4634-a8b4-6254fb33fe3d");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "d42c9cc0-ce40-4cb2-a2ed-7d4fcab20ff4");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "d4ef399a-55c8-49ea-a6b6-2bb606099631");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "d8b9cbf2-7f79-40da-b254-28ae5c0381cc");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "edf71213-537f-4d46-ba85-463a07abcf95");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "f26f971e-e28e-483a-b46c-07ab7613c67f");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "f63a5121-8529-4d11-8db8-6931b47ba551");

            migrationBuilder.DeleteData(
                table: "CampaignTasks",
                keyColumn: "Id",
                keyValue: "fdd527ba-093f-4461-826e-40aac4a6ea1c");

            migrationBuilder.DeleteData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "4dbeb0ae-6a3b-40a9-861a-970806a587a5");

            migrationBuilder.DeleteData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "5ae95d20-6215-4afc-86d4-7b29ff168698");

            migrationBuilder.DeleteData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "a662e053-254f-4a2d-a87b-6e1bbbbabbdd");

            migrationBuilder.DeleteData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "b5ac8e96-3713-44e7-8fda-3da43141cda4");

            migrationBuilder.DeleteData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "e3e281dd-ca0b-4f10-a9d9-38258152fbd1");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "48725471-9d1c-43f4-939f-1c007393a169");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "70228b72-9a0c-409c-b1b9-bb02fbb67af3");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "ac10dda2-3bc0-4591-9caa-0879fa1bfb87");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "adfb3e9c-a54c-4d2f-9839-8c917dcbed41");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "0026d3ce-1d64-4af8-8b43-9f845db717f7");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "0f4e268d-ecac-4e28-a050-88dd0864185c");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "22abfdd3-d965-427e-b1a6-634be2353d5e");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "28c3b678-86ee-4d76-bd89-8668d48caad4");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "3c279956-69b1-4e1e-b806-c6c44d311f70");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "3d6f9d64-7239-48e4-a69a-3a8d08f42f05");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "3e4b20c4-c22c-4f45-ba95-23a3b333105f");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "4ff5de11-d7c4-4bf7-a5f0-cb5a5e5905ff");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "510bcc38-91f6-42d1-816d-1b78ddc9fac6");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "59eee640-1cd0-4841-be33-39f5e21daacc");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "8d72e371-ad39-447f-a6a3-17c003848fc9");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "aabd673c-482c-4a65-a8cd-69a11f1dc2c9");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "b22002f4-dc89-46d2-9438-dd8a77b2dc10");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "b6c45f50-8142-4b9b-8d81-8a837ffc4dfe");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "be7f8a5c-0d15-4e1a-8281-20bab3295390");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "c4b3dfbe-1557-4b65-8c53-25796f29a603");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "cb5f099c-aca2-4b94-a992-e170135d0ef5");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "d23433ed-7afe-4b87-bbd2-fbd465d2e479");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "e012b215-35bd-4dab-8963-11cd19e26722");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: "fc9ac4aa-ff9f-4865-96fc-6c0b6b4714cc");

            migrationBuilder.DeleteData(
                table: "Stats",
                keyColumn: "Id",
                keyValue: "13828cf8-76ec-4356-82a0-f8e83a050e8a");

            migrationBuilder.DeleteData(
                table: "Stats",
                keyColumn: "Id",
                keyValue: "29123aa9-fc6e-4d2c-8fc4-0ff0e7b8ec51");

            migrationBuilder.DeleteData(
                table: "Stats",
                keyColumn: "Id",
                keyValue: "3d9ec95f-4591-4ca3-9cc9-2db9a1b12257");

            migrationBuilder.DeleteData(
                table: "Stats",
                keyColumn: "Id",
                keyValue: "ae8b38e7-f5a4-4615-8c61-a6a665b37921");

            migrationBuilder.DeleteData(
                table: "Stats",
                keyColumn: "Id",
                keyValue: "e885fed5-7b71-4394-b9cb-a86dd5bad121");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c59803da-e984-4774-b882-9bda4b49d18b");

            migrationBuilder.DeleteData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "45b7639d-1e87-4333-8d72-1aa432e65985");

            migrationBuilder.DeleteData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "5c40eeb6-0083-4d03-9a90-55e47566d7ae");

            migrationBuilder.DeleteData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "779450e6-0525-4b96-8f27-db90df70b9d7");

            migrationBuilder.DeleteData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "81cb9eb5-cfc8-4ddd-b997-21589165dca9");

            migrationBuilder.DeleteData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "b19551f9-2da2-4a07-9c5b-b30d13656888");

            migrationBuilder.DeleteData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "c5280f4f-e897-42cc-884c-488e2c583e2f");

            migrationBuilder.DeleteData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "d5483d7e-0fab-41fe-8656-db2e04f18d30");

            migrationBuilder.DeleteData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "e890519a-154b-4fa8-aab9-eca020621055");

            migrationBuilder.DeleteData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "f04a43aa-6170-4df0-905b-233f09680f86");

            migrationBuilder.DeleteData(
                table: "Campaigns",
                keyColumn: "Id",
                keyValue: "f2bbafab-da23-469a-b095-b12831b612d6");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "37ee8c76-cec6-4506-8984-54064d598eb7");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "39ffb601-e40e-481a-89d1-0af853d4009c");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "3dc2ab91-2192-4a2b-a8db-87a5d2e75a8a");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "65163077-856e-441c-b693-fc10a5adf5df");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "77aa4528-eab4-4051-a274-4eae72e3ab08");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "7968b23e-b4e1-4017-a3f6-73a65bab4b8a");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "7b93b1d3-33cc-47f5-8834-8e5ff5d74d9d");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "7bed9681-2c6d-43b5-a7f6-20fe452348f6");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "7d9d10fb-961b-4795-a2e4-50b1adecc8d4");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "81e0e563-67c9-49d6-a77d-da9a56b53444");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "97b86da6-da6a-4d26-9bc0-63b8924e65c6");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "9abd8b63-b98b-46f7-a523-de44ce70e38f");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "a400933c-19ca-49af-bfbe-3b0abb1297d4");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "a8674c39-57ce-43d1-a632-e9e84cdf1f50");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "b831ff08-eaab-4756-bec3-b1c1224585b0");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "bba84457-0286-4488-8260-686176d9e267");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "cb0ca8f2-63e6-43d6-b360-05ca59d3c01d");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "d00f9989-9d58-4ff2-a711-0685798c3490");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "d8ece330-4af8-4bc1-a6c4-22e31c2cc519");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "ebedb21f-e5c4-4955-bf9b-6d0200928206");

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: "fa25dfe6-74e1-4613-9224-d5d8873d6f31");

            migrationBuilder.DeleteData(
                table: "Archetypes",
                keyColumn: "Id",
                keyValue: "62554544-3427-4888-b586-2889602d1d77");

            migrationBuilder.DeleteData(
                table: "Archetypes",
                keyColumn: "Id",
                keyValue: "6da3ee90-4755-43db-b385-1c17753a1cd0");

            migrationBuilder.DeleteData(
                table: "Archetypes",
                keyColumn: "Id",
                keyValue: "7a48550e-dc0b-4b70-8327-a244546668ba");

            migrationBuilder.DeleteData(
                table: "Archetypes",
                keyColumn: "Id",
                keyValue: "86f1c0df-49ec-4c24-a480-b2ae4868a6dd");

            migrationBuilder.DeleteData(
                table: "Archetypes",
                keyColumn: "Id",
                keyValue: "8a65286d-3e7f-4675-a2e6-173ba41a6d6b");

            migrationBuilder.DeleteData(
                table: "Archetypes",
                keyColumn: "Id",
                keyValue: "a3ef3d0b-34ec-4d55-87b4-ebcc89450185");

            migrationBuilder.DeleteData(
                table: "Archetypes",
                keyColumn: "Id",
                keyValue: "be5c6a37-37d5-47e3-9f27-eaf664f44a0d");

            migrationBuilder.DeleteData(
                table: "Archetypes",
                keyColumn: "Id",
                keyValue: "f7015789-0efa-4b3a-91f8-b9d7c3595830");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "146d170c-eafd-4fcf-863b-f09a1f538c77");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2a868a0a-ca9d-4ad7-9018-e8c4036e629b");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3ac3e5b7-d885-4c35-98c4-fc58ad28a0b5");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5395dda5-7719-480c-affe-d7aedb5b9619");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "56a2c3fe-ca09-4c01-9858-849bcb90ae69");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7bb839c8-22a2-416d-a0fe-677b60692e9c");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7bfc376b-1c76-4a27-aacc-ecb04b5ad244");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "988e8c69-7699-43b7-a4f4-8e81dbfecb24");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9a9b52bd-fda3-4770-97d3-1127aa2f84d5");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9bfa95eb-3c9b-4e22-937d-1ad9e9113b7e");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a258d09f-4955-47cb-828a-bd1ba0002639");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "aff71647-ab27-43e7-a4fc-622a519b04b9");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c6cb176b-fb25-4365-80af-ec885bc95a5e");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "ccdc816f-2a5b-4777-88f8-83139ef0309f");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "ce0ab219-cc7a-4f09-bdcf-7e36b80736ef");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "cfe59db6-d4cb-4cc4-a9be-04bb0d7cb29d");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "f7f28138-d10f-4fe4-b92e-9b451a0a6112");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "fcfdc749-db02-4b58-82b4-5ac17bfa3d8c");
        }
    }
}
