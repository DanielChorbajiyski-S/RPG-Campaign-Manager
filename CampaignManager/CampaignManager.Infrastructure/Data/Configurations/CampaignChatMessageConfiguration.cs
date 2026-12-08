using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampaignManager.Infrastructure.Data.Configurations
{
    public class CampaignChatMessageConfiguration : IEntityTypeConfiguration<CampaignChatMessage>
    {
        public void Configure(EntityTypeBuilder<CampaignChatMessage> builder)
        {
            builder.HasOne(x => x.Campaign)
                .WithMany()
                .HasForeignKey(x => x.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Sender)
                .WithMany()
                .HasForeignKey(x => x.SenderId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasData(SeedDataLoader.Load<CampaignChatMessage>("CampaignChatMessages.json"));
        }
    }
}
