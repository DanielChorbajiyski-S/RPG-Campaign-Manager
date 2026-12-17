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

        public DbSet<Archetype> Archetypes { get; set; }
        public DbSet<Stat> Stats { get; set; }
        public DbSet<ArchetypeBaseStat> ArchetypeBaseStats { get; set; }
        public DbSet<Character> Characters { get; set; }
        public DbSet<CharacterStat> CharacterStats { get; set; }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<CampaignTag> CampaignTags { get; set; }
        public DbSet<CampaignTagAssignment> campaignTagAssignments { get; set; }
        public DbSet<CampaignApplication> CampaignApplications { get; set; }
        public DbSet<CampaignMember> CampaignMembers { get; set; }
        public DbSet<CampaignInvitation> CampaignInvitations { get; set; }
        public DbSet<CampaignTask> CampaignTasks { get; set;  }
        public DbSet<CampaignTaskAssignment> CampaignTaskAssignments { get; set; }
        public DbSet<InventoryItem> Items { get; set; }
        public DbSet<ItemAttributeBonus> ItemAttributeBonus { get; set; }
        public DbSet<CharacterItem> CharacterItems { get; set; }
        public DbSet<JournalEntry> JournalEntries { get; set; }
        public DbSet<CampaignChatMessage> CampaignChatMessages { get; set; }
        public DbSet<Notification> Notification { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }

    }
}
