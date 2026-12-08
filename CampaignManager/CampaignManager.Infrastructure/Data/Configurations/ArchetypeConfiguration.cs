using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampaignManager.Infrastructure.Data.Configurations
{
    public class ArchetypeConfiguration : IEntityTypeConfiguration<Archetype>
    {
        public void Configure(EntityTypeBuilder<Archetype> builder)
        {
            builder.HasData(SeedDataLoader.Load<Archetype>("Archetypes.json"));
        }
    }
}
