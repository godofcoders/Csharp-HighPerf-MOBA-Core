using UnityEngine;

namespace MOBA.Core.Definitions
{
    /// <summary>Initial tuning for the single-lane Lane Siege slice.</summary>
    [CreateAssetMenu(fileName = "LaneSiegeRules", menuName = "MOBA/Game Modes/Lane Siege Rules")]
    public sealed class LaneSiegeRulesDefinition : ScriptableObject
    {
        [Min(1)] public int TeamSize = 3;
        [Min(1)] public int CreepsPerWave = 3;
        [Min(0.001f)] public float WaveIntervalSeconds = 20f;
        [Min(0.001f)] public float CreepHealth = 1000f;
        [Min(0.001f)] public float CreepDamage = 100f;
        [Min(0.001f)] public float CreepMoveSpeed = 3f;
        [Min(0.001f)] public float CreepAttackRange = 1.5f;
        [Min(0.001f)] public float CreepAttackIntervalSeconds = 1f;
        [Min(0.001f)] public float TowerHealth = 10000f;
        [Min(0.001f)] public float TowerDamage = 500f;
        [Min(0.001f)] public float TowerAttackRange = 8f;
        [Min(0.001f)] public float TowerAttackIntervalSeconds = 1f;
        [Min(0.001f)] public float CoreHealth = 15000f;
        [Min(0.001f)] public float RespawnDelaySeconds = 8f;
        [Min(1)] public int CreepLastHitGold = 25;
        [Min(1)] public int DamageUpgradeCost = 100;
        [Min(0.001f)] public float DamageUpgradeAmount = 50f;
        [Min(0.001f)] public float BasePurchaseRadius = 4f;


        public bool TryValidate(out string error)
        {
            if (TeamSize <= 0)
            {
                error = "TeamSize must be positive.";
                return false;
            }
            if (CreepsPerWave <= 0)
            {
                error = "CreepsPerWave must be positive.";
                return false;
            }
            if (float.IsNaN(WaveIntervalSeconds) || float.IsInfinity(WaveIntervalSeconds) || WaveIntervalSeconds <= 0f)
            {
                error = "WaveIntervalSeconds must be positive and finite.";
                return false;
            }
            if (float.IsNaN(CreepHealth) || float.IsInfinity(CreepHealth) || CreepHealth <= 0f)
            {
                error = "CreepHealth must be positive and finite.";
                return false;
            }
            if (float.IsNaN(CreepDamage) || float.IsInfinity(CreepDamage) || CreepDamage <= 0f)
            {
                error = "CreepDamage must be positive and finite.";
                return false;
            }
            if (float.IsNaN(CreepMoveSpeed) || float.IsInfinity(CreepMoveSpeed) || CreepMoveSpeed <= 0f)
            {
                error = "CreepMoveSpeed must be positive and finite.";
                return false;
            }
            if (float.IsNaN(CreepAttackRange) || float.IsInfinity(CreepAttackRange) || CreepAttackRange <= 0f)
            {
                error = "CreepAttackRange must be positive and finite.";
                return false;
            }
            if (float.IsNaN(CreepAttackIntervalSeconds) || float.IsInfinity(CreepAttackIntervalSeconds) || CreepAttackIntervalSeconds <= 0f)
            {
                error = "CreepAttackIntervalSeconds must be positive and finite.";
                return false;
            }
            if (float.IsNaN(TowerHealth) || float.IsInfinity(TowerHealth) || TowerHealth <= 0f)
            {
                error = "TowerHealth must be positive and finite.";
                return false;
            }
            if (float.IsNaN(TowerDamage) || float.IsInfinity(TowerDamage) || TowerDamage <= 0f)
            {
                error = "TowerDamage must be positive and finite.";
                return false;
            }
            if (float.IsNaN(TowerAttackRange) || float.IsInfinity(TowerAttackRange) || TowerAttackRange <= 0f)
            {
                error = "TowerAttackRange must be positive and finite.";
                return false;
            }
            if (float.IsNaN(TowerAttackIntervalSeconds) || float.IsInfinity(TowerAttackIntervalSeconds) || TowerAttackIntervalSeconds <= 0f)
            {
                error = "TowerAttackIntervalSeconds must be positive and finite.";
                return false;
            }
            if (float.IsNaN(CoreHealth) || float.IsInfinity(CoreHealth) || CoreHealth <= 0f)
            {
                error = "CoreHealth must be positive and finite.";
                return false;
            }
            if (float.IsNaN(RespawnDelaySeconds) || float.IsInfinity(RespawnDelaySeconds) || RespawnDelaySeconds <= 0f)
            {
                error = "RespawnDelaySeconds must be positive and finite.";
                return false;
            }
            if (CreepLastHitGold <= 0)
            {
                error = "CreepLastHitGold must be positive.";
                return false;
            }
            if (DamageUpgradeCost <= 0)
            {
                error = "DamageUpgradeCost must be positive.";
                return false;
            }
            if (float.IsNaN(DamageUpgradeAmount) || float.IsInfinity(DamageUpgradeAmount) || DamageUpgradeAmount <= 0f)
            {
                error = "DamageUpgradeAmount must be positive and finite.";
                return false;
            }
            if (float.IsNaN(BasePurchaseRadius) || float.IsInfinity(BasePurchaseRadius) || BasePurchaseRadius <= 0f)
            {
                error = "BasePurchaseRadius must be positive and finite.";
                return false;
            }
            error = null;
            return true;
        }
    }
}
