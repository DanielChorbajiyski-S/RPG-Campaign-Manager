using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampaignManager.Infrastructure.Data.Configurations
{
    public class CampaignTaskConfiguration : IEntityTypeConfiguration<CampaignTask>
    {
        public void Configure(EntityTypeBuilder<CampaignTask> builder)
        {
            builder.HasOne(x => x.Campaign)
                .WithMany()
                .HasForeignKey(x => x.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(SeedDataLoader.Load<CampaignTask>("CampaignTasks.json"));
        }
    }
}
