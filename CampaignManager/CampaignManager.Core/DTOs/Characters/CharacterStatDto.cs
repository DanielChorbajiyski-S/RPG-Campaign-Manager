namespace CampaignManager.Core.DTOs.Characters
{
    public class CharacterStatDto
    {
        public string StatId { get; set; } = string.Empty;

        public string StatName { get; set; } = string.Empty;

        // CharacterStat.Value
        public int Value { get; set; }

        // Sum of ItemAttributeBonus.BonusValue from equipped items.
        public int EquipmentBonus { get; set; }

        public int TotalValue => Value + EquipmentBonus;
    }
}
