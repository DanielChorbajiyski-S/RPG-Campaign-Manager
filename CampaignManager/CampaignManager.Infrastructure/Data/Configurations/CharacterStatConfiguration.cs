using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampaignManager.Infrastructure.Data.Configurations
{
    public class CharacterStatConfiguration : IEntityTypeConfiguration<CharacterStat>
    {
        public void Configure(EntityTypeBuilder<CharacterStat> builder)
        {
            builder.HasKey(x => new { x.CharacterId, x.StatId });

            builder.HasOne(x => x.Stat)
                .WithMany()
                .HasForeignKey(x => x.StatId)
                .OnDelete(DeleteBehavior.NoAction); //Restricted maybe

            builder.HasData(SeedDataLoader.Load<CharacterStat>("CharacterStats.json"));
        }
    }
}
