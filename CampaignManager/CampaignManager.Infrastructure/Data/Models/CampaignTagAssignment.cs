using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CampaignManager.Infrastructure.Data.Models
{
    public class CampaignTagAssignment
    {
        [Required]
        [ForeignKey(nameof(Campaign))]
        public string CampaignId { get; set; } = string.Empty;
        public Campaign Campaign { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(CampaignTag))]
        public string CampaignTagId { get; set; } = string.Empty;
        public CampaignTag CampaignTag { get; set; } = null!;
    }
}
