using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampaignManager.Infrastructure.Data.Configurations
{
    public class CampaignTaskAssignmentConfiguration : IEntityTypeConfiguration<CampaignTaskAssignment>
    {
        public void Configure(EntityTypeBuilder<CampaignTaskAssignment> builder)
        {
            builder.HasKey(x => new { x.CampaignTaskId, x.CampaignMemberId });

            builder.HasOne(x => x.CampaignTask)
                .WithMany()
                .HasForeignKey(x => x.CampaignTaskId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.CampaignMember)
                .WithMany()
                .HasForeignKey(x => x.CampaignMemberId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasData(SeedDataLoader.Load<CampaignTaskAssignment>("CampaignTaskAssignments.json"));
        }
    }
}
