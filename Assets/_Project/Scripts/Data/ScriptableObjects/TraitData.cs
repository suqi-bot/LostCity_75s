using UnityEngine;

namespace Last90.Data
{
    [CreateAssetMenu(fileName = "NewTrait", menuName = "Last90/Trait Data")]
    public class TraitData : ScriptableObject
    {
        public string traitId;
        public string traitName;
        [TextArea(2, 4)] public string description;
        public Sprite icon;
        public bool isPositive = true;
        public TraitEffect[] effects;
    }

    [System.Serializable]
    public class TraitEffect
    {
        public TraitEffectType type;
        public float value;
        public string targetId;
    }

    public enum TraitEffectType
    {
        MoveSpeedBonus,
        CollectionEfficiencyBonus,
        FoodConsumptionReduction,
        WaterConsumptionReduction,
        MedicalKitBonus,
        ExplorationRiskReduction,
        ItemDurabilityBonus,
        SanityRecoveryBonus,
        RareItemChanceBonus,
        EventHintChance,
        DailySanityLoss,
        DailyHealthLoss,
        ActionRefuseChance,
        ItemDestroyChance
    }
}