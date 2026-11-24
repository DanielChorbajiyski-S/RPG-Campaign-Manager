using CampaignManager.Infrastructure.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampaignManager.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            :base(options)
        {
            
        }

        DbSet<Archetype> Archetypes { get; set; }
        DbSet<Stat> Stats { get; set; }
        DbSet<ArchetypeBaseStat> ArchetypeBaseStats { get; set; }
        DbSet<Character> Characters { get; set; }
        DbSet<CharacterStat> CharacterStats { get; set; }
        DbSet<Campaign> Campaigns { get; set; } 
        DbSet<CampaignTag> CampaignTags { get; set; }
        DbSet<CampaignTagAssignment> campaignTagAssignments { get; set; }
        DbSet<CampaignApplication> CampaignApplications { get; set; }
        DbSet<CampaignMember> CampaignMembers { get; set; }
        DbSet<CampaignInvitation> CampaignInvitations { get; set; }
        DbSet<CampaignTask> CampaignTasks { get; set;  }
        DbSet<CampaignTaskAssignment> CampaignTaskAssignments { get; set; }
        DbSet<InventoryItem> Items { get; set; }
        DbSet<ItemAttributeBonus> ItemAttributeBonus { get; set; }
        DbSet<CharacterItem> CharacterItems { get; set; }
        DbSet<JournalEntry> JournalEntries { get; set; }
        DbSet<CampaignChatMessage> CampaignChatMessages { get; set; }
        DbSet<Notification> Notification { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Campaign>()
                .HasOne(x => x.Creator)
                .WithMany()
                .HasForeignKey(x => x.CreatorId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Character>()
                .HasOne(x => x.Archetype)
                .WithMany()
                .HasForeignKey(x => x.ArchetypeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ArchetypeBaseStat>()
                .HasKey(x => new { x.ArchetypeId, x.AttributeId });
            modelBuilder.Entity<ArchetypeBaseStat>()
                .HasOne(x => x.Attribute)
                .WithMany()
                .HasForeignKey(x => x.AttributeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CharacterStat>()
                .HasKey(x => new { x.CharacterId, x.StatId });
            modelBuilder.Entity<CharacterStat>()
                .HasOne(x => x.Stat)
                .WithMany()
                .HasForeignKey(x => x.StatId)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<CampaignTagAssignment>()
                .HasKey(x => new { x.CampaignId, x.CampaignTagId });


            modelBuilder.Entity<CampaignApplication>()
                .HasOne(x => x.Campaign)
                .WithMany()
                .HasForeignKey(x => x.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CampaignApplication>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CampaignApplication>()
                .HasOne(x => x.Character)
                .WithMany()
                .HasForeignKey(x => x.CharacterId)
                .OnDelete(DeleteBehavior.NoAction);



            modelBuilder.Entity<CampaignInvitation>(entity =>
            {
                entity.HasOne(x => x.Campaign)
                    .WithMany()
                    .HasForeignKey(x => x.CampaignId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.InvitedUser)
                    .WithMany()
                    .HasForeignKey(x => x.InvitedUserId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(x => x.InvitedByUser)
                    .WithMany()
                    .HasForeignKey(x => x.InvitedByUserId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<CampaignTask>()
            .HasOne(x => x.Campaign)
            .WithMany()
            .HasForeignKey(x => x.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<CampaignTaskAssignment>()
                .HasKey(x => new { x.CampaignTaskId, x.CampaignMemberId });
            modelBuilder.Entity<CampaignTaskAssignment>(entity =>
            {
                entity.HasOne(x => x.CampaignTask)
                    .WithMany()
                    .HasForeignKey(x => x.CampaignTaskId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.CampaignMember)
                    .WithMany()
                    .HasForeignKey(x => x.CampaignMemberId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<ItemAttributeBonus>()
                .HasKey(x => new { x.ItemId, x.StatId });
            modelBuilder.Entity<ItemAttributeBonus>(entity =>
            {
                entity.HasOne(x => x.Item)
                    .WithMany()
                    .HasForeignKey(x => x.ItemId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Stat)
                    .WithMany()
                    .HasForeignKey(x => x.StatId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<CharacterItem>()
                .HasKey(x => new { x.CharacterId, x.ItemId });
            modelBuilder.Entity<CharacterItem>(entity =>
            {
                entity.HasOne(x => x.Character)
                    .WithMany()
                    .HasForeignKey(x => x.CharacterId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Item)
                    .WithMany()
                    .HasForeignKey(x => x.ItemId)
                    .OnDelete(DeleteBehavior.NoAction);
            });


            modelBuilder.Entity<JournalEntry>(entity =>
            {
                entity.HasOne(x => x.Campaign)
                    .WithMany()
                    .HasForeignKey(x => x.CampaignId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Author)
                    .WithMany()
                    .HasForeignKey(x => x.AuthorId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<CampaignChatMessage>(entity =>
            {
                entity.HasOne(x => x.Campaign)
                    .WithMany()
                    .HasForeignKey(x => x.CampaignId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Sender)
                    .WithMany()
                    .HasForeignKey(x => x.SenderId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Notification>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CampaignMember>(entity =>
            {
                entity.HasOne(x => x.Campaign)
                    .WithMany()
                    .HasForeignKey(x => x.CampaignId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(x => x.Character)
                    .WithMany()
                    .HasForeignKey(x => x.CharacterId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
        }

    }
}
