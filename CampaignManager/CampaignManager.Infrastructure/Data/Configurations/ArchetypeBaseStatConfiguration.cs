using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampaignManager.Infrastructure.Data.Configurations
{
    public class ArchetypeBaseStatConfiguration : IEntityTypeConfiguration<ArchetypeBaseStat>
    {
        public void Configure(EntityTypeBuilder<ArchetypeBaseStat> builder)
        {
            builder.HasKey(x => new { x.ArchetypeId, x.AttributeId });

            builder.HasOne(x => x.Attribute)
                .WithMany()
                .HasForeignKey(x => x.AttributeId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasData(SeedDataLoader.Load<ArchetypeBaseStat>("ArchetypeBaseStats.json"));
        }
    }
}
