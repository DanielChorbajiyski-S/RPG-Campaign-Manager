using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampaignManager.Infrastructure.Data.Configurations
{
    public class CampaignTagConfiguration : IEntityTypeConfiguration<CampaignTag>
    {
        public void Configure(EntityTypeBuilder<CampaignTag> builder)
        {
            builder.HasData(SeedDataLoader.Load<CampaignTag>("CampaignTags.json"));
        }
    }
}
