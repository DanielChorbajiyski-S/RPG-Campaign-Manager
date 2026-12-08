using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampaignManager.Infrastructure.Data.Configurations
{
    public class CampaignTagAssignmentConfiguration : IEntityTypeConfiguration<CampaignTagAssignment>
    {
        public void Configure(EntityTypeBuilder<CampaignTagAssignment> builder)
        {
            builder.HasKey(x => new { x.CampaignId, x.CampaignTagId });

            builder.HasData(SeedDataLoader.Load<CampaignTagAssignment>("CampaignTagAssignments.json"));
        }
    }
}
