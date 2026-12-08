using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampaignManager.Infrastructure.Data.Configurations
{
    public class CharacterConfiguration : IEntityTypeConfiguration<Character>
    {
        public void Configure(EntityTypeBuilder<Character> builder)
        {
            builder.HasOne(x => x.Archetype)
                .WithMany()
                .HasForeignKey(x => x.ArchetypeId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasData(SeedDataLoader.Load<Character>("Characters.json"));
        }
    }
}
