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

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }

    }
}
