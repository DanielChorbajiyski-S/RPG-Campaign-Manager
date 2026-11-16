using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.AccessControl;
using System.Text;

namespace CampaignManager.Infrastructure.Data.Models
{
    public class ArchetypeBaseStat
    {
        //The base stats for each archtype

        [Required]
        [ForeignKey(nameof(Archetype))]
        public string ArchetypeId { get; set; } = string.Empty;
        public Archetype Archetype { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(Attribute))]
        public string AttributeId { get; set; } = string.Empty;
        public Stat Attribute { get; set; } = null!;

        public int BaseValue { get; set; }

    }
}
