using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampaignManager.Infrastructure.Data.Configurations
{
    public class ItemAttributeBonusConfiguration : IEntityTypeConfiguration<ItemAttributeBonus>
    {
        public void Configure(EntityTypeBuilder<ItemAttributeBonus> builder)
        {
            builder.HasKey(x => new { x.ItemId, x.StatId });

            builder.HasOne(x => x.Item)
                .WithMany()
                .HasForeignKey(x => x.ItemId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Stat)
                .WithMany()
                .HasForeignKey(x => x.StatId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasData(SeedDataLoader.Load<ItemAttributeBonus>("ItemAttributeBonuses.json"));
        }
    }
}
