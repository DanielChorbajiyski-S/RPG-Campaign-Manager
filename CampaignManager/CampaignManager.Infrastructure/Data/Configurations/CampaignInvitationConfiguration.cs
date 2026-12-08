using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampaignManager.Infrastructure.Data.Configurations
{
    public class CampaignInvitationConfiguration : IEntityTypeConfiguration<CampaignInvitation>
    {
        public void Configure(EntityTypeBuilder<CampaignInvitation> builder)
        {
            builder.HasOne(x => x.Campaign)
                .WithMany()
                .HasForeignKey(x => x.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.InvitedUser)
                .WithMany()
                .HasForeignKey(x => x.InvitedUserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.InvitedByUser)
                .WithMany()
                .HasForeignKey(x => x.InvitedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasData(SeedDataLoader.Load<CampaignInvitation>("CampaignInvitations.json"));
        }
    }
}
