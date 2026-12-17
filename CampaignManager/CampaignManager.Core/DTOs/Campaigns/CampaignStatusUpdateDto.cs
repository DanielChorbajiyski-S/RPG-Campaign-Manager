using System.ComponentModel.DataAnnotations;
using CampaignManager.Infrastructure.Data.Enums;

namespace CampaignManager.Core.DTOs.Campaigns
{
    public class CampaignStatusUpdateDto
    {
        [Required]
        [EnumDataType(typeof(CampaignStatus))]
        public CampaignStatus? Status { get; set; }
    }
}
