using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampaignManager.Infrastructure.Data.Configurations
{
    public class CharacterItemConfiguration : IEntityTypeConfiguration<CharacterItem>
    {
        public void Configure(EntityTypeBuilder<CharacterItem> builder)
        {
            builder.HasKey(x => new { x.CharacterId, x.ItemId });

            builder.HasOne(x => x.Character)
                .WithMany()
                .HasForeignKey(x => x.CharacterId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Item)
                .WithMany()
                .HasForeignKey(x => x.ItemId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasData(SeedDataLoader.Load<CharacterItem>("CharacterItems.json"));
        }
    }
}
