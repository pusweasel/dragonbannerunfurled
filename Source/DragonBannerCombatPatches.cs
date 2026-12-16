using System;
using System.Linq;
using HarmonyLib;
using SandBox.GameComponents;
using StoryMode.Quests.FirstPhase;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DragonBannerUnfurled
{
    internal static class DragonBannerCombatEffects
    {
        internal static bool AppliesTo(Agent agent)
        {
            if (agent == null || agent.Team == null || !agent.Team.IsPlayerTeam ||
                agent.Formation == null)
                return false;

            try
            {
                BannerComponent activeBanner = MissionGameModels.Current?.BattleBannerBearersModel?
                    .GetActiveBanner(agent.Formation);
                return activeBanner?.Item != null &&
                       activeBanner.Item.StringId == "dragon_banner";
            }
            catch
            {
                return false;
            }
        }

        private static Mission _auraReportMission;

        internal static void ReportActiveAurasOnce(Agent agent)
        {
            Mission mission = Mission.Current;
            DragonBannerBehavior behavior = DragonBannerBehavior.Instance;
            if (mission == null || mission.Mode != MissionMode.Battle || behavior == null ||
                mission == _auraReportMission || !AppliesTo(agent))
                return;

            int tier = behavior.GetBannerTier();
            string[] activeAuras = behavior.GetEquipped()
                .Select(tassel => new
                {
                    Tassel = tassel,
                    Effect = DragonBannerTasselDefinitions.GetBannerEffect(tassel)
                })
                .Where(entry => entry.Effect != null)
                .Select(entry => DragonBannerTasselDefinitions.GetDisplayName(entry.Tassel) +
                    ": " + DragonBannerTasselDefinitions.GetEffectDescription(entry.Tassel) +
                    " (" + entry.Effect.GetBonusStringAtLevel(tier) + ")")
                .ToArray();

            if (activeAuras.Length == 0)
                return;

            _auraReportMission = mission;
            string report = "Dragon Banner auras applied to its bearer formation (Tier " + tier + "): " +
                            string.Join("; ", activeAuras);
            InformationManager.DisplayMessage(new InformationMessage(report));
            Debug.Print("[Dragon Banner Unfurled] " + report);
        }

        private static float GetBonus(BannerEffect effect)
        {
            DragonBannerBehavior behavior = DragonBannerBehavior.Instance;
            if (behavior == null || effect == null)
                return 0f;

            int tier = behavior.GetBannerTier();
            return behavior.GetEquipped()
                .Select(DragonBannerTasselDefinitions.GetBannerEffect)
                .Where(selected => selected != null && selected == effect)
                .Sum(selected => selected.GetBonusAtLevel(tier));
        }

        internal static void Apply(ref float value, BannerEffect effect)
        {
            float bonus = GetBonus(effect);
            if (bonus != 0f)
                value *= Math.Max(0f, 1f + bonus);
        }

        public static void ApplyAttackerEffects(
            Agent attacker,
            AttackCollisionData collision,
            bool victimIsMounted,
            ref float damage)
        {
            if (!AppliesTo(attacker))
                return;

            if (collision.IsMissile)
                Apply(ref damage, DefaultBannerEffects.IncreasedRangedDamage);
            else if (!collision.IsHorseCharge)
                Apply(ref damage, DefaultBannerEffects.IncreasedMeleeDamage);

            if (collision.IsHorseCharge)
                Apply(ref damage, DefaultBannerEffects.IncreasedChargeDamage);

            if (!collision.IsMissile && victimIsMounted)
                Apply(ref damage, DefaultBannerEffects.IncreasedMeleeDamageAgainstMountedTroops);
        }

        public static void ApplyDefenderEffects(
            Agent defender,
            AttackCollisionData collision,
            ref float damage)
        {
            if (!AppliesTo(defender))
                return;

            if (collision.IsMissile)
                Apply(ref damage, DefaultBannerEffects.DecreasedRangedAttackDamage);
            else if (!collision.IsHorseCharge)
                Apply(ref damage, DefaultBannerEffects.DecreasedMeleeAttackDamage);

            if (collision.IsHorseCharge)
                Apply(ref damage, DefaultBannerEffects.DecreasedChargeDamage);
        }
    }

    [HarmonyPatch(typeof(SandboxAgentApplyDamageModel), "ApplyDamageAmplifications")]
    internal static class DragonBannerDamageAmplificationPatch
    {
        private static void Postfix(
            ref AttackInformation __0,
            ref AttackCollisionData __1,
            ref float __result)
        {
            DragonBannerCombatEffects.ApplyAttackerEffects(
                __0.AttackerAgent,
                __1,
                __0.DoesVictimHaveMountAgent || __0.DoesVictimHaveRiderAgent,
                ref __result);
        }
    }

    [HarmonyPatch(typeof(SandboxAgentApplyDamageModel), "ApplyDamageReductions")]
    internal static class DragonBannerDamageReductionPatch
    {
        private static void Postfix(
            ref AttackInformation __0,
            ref AttackCollisionData __1,
            ref float __result)
        {
            DragonBannerCombatEffects.ApplyDefenderEffects(
                __0.VictimAgent, __1, ref __result);
        }
    }

    [HarmonyPatch(typeof(SandboxAgentApplyDamageModel), "CalculateShieldDamage")]
    internal static class DragonBannerShieldDamagePatch
    {
        private static void Postfix(ref AttackInformation __0, ref float __result)
        {
            if (!__0.CanGiveDamageToAgentShield ||
                !DragonBannerCombatEffects.AppliesTo(__0.VictimAgent))
                return;

            DragonBannerCombatEffects.Apply(
                ref __result,
                DefaultBannerEffects.DecreasedShieldDamage);
        }
    }

    [HarmonyPatch(typeof(SandboxAgentStatCalculateModel), "SetPerkAndBannerEffectsOnAgent")]
    internal static class DragonBannerAgentStatsPatch
    {
        private static void Postfix(Agent agent, AgentDrivenProperties agentDrivenProperties)
        {
            if (agentDrivenProperties == null || !DragonBannerCombatEffects.AppliesTo(agent))
                return;

            float movementBonus = DragonBannerCombatEffectsValue(
                DefaultBannerEffects.IncreasedTroopMovementSpeed);
            if (movementBonus != 0f)
            {
                agentDrivenProperties.MaxSpeedMultiplier *= Math.Max(0f, 1f + movementBonus);
                agentDrivenProperties.CombatMaxSpeedMultiplier *= Math.Max(0f, 1f + movementBonus);
            }

            float accuracyBonus = DragonBannerCombatEffectsValue(
                DefaultBannerEffects.DecreasedRangedAccuracyPenalty);
            if (accuracyBonus != 0f)
            {
                agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= Math.Max(0f, 1f + accuracyBonus);
                agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= Math.Max(0f, 1f + accuracyBonus);
                agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians *= Math.Max(0f, 1f + accuracyBonus);
            }

            DragonBannerCombatEffects.ReportActiveAurasOnce(agent);
        }

        private static float DragonBannerCombatEffectsValue(BannerEffect effect)
        {
            DragonBannerBehavior behavior = DragonBannerBehavior.Instance;
            if (behavior == null || effect == null)
                return 0f;

            int tier = behavior.GetBannerTier();
            return behavior.GetEquipped()
                .Select(DragonBannerTasselDefinitions.GetBannerEffect)
                .Where(selected => selected != null && selected == effect)
                .Sum(selected => selected.GetBonusAtLevel(tier));
        }
    }

    [HarmonyPatch(typeof(SandboxAgentStatCalculateModel), "UpdateHorseStats")]
    internal static class DragonBannerMountStatsPatch
    {
        private static void Postfix(Agent agent, AgentDrivenProperties agentDrivenProperties)
        {
            if (agentDrivenProperties == null || !DragonBannerCombatEffects.AppliesTo(agent))
                return;

            DragonBannerBehavior behavior = DragonBannerBehavior.Instance;
            BannerEffect effect = DefaultBannerEffects.IncreasedMountMovementSpeed;
            if (behavior == null || effect == null)
                return;

            float bonus = behavior.GetEquipped()
                .Where(tassel => DragonBannerTasselDefinitions.GetBannerEffect(tassel) == effect)
                .Sum(tassel => effect.GetBonusAtLevel(behavior.GetBannerTier()));

            if (bonus != 0f)
                agentDrivenProperties.MountSpeed *= Math.Max(0f, 1f + bonus);
        }
    }


    [HarmonyPatch(typeof(QuestBase), nameof(QuestBase.StartQuest))]
    internal static class DragonBannerCreateKingdomQuestPatch
    {
        private static void Postfix(QuestBase __instance)
        {
            if (__instance is CreateKingdomQuest quest)
                DragonBannerBehavior.Instance?.OnCreateKingdomQuestStarted(quest);
        }
    }
    [HarmonyPatch(typeof(SandboxBattleMoraleModel), "CalculateMaxMoraleChangeDueToAgentPanicked")]
    internal static class DragonBannerMoraleShockPatch
    {
        private static void Postfix(Agent __0, ref ValueTuple<float, float> __result)
        {
            if (!DragonBannerCombatEffects.AppliesTo(__0))
                return;

            DragonBannerBehavior behavior = DragonBannerBehavior.Instance;
            BannerEffect effect = DefaultBannerEffects.DecreasedMoraleShock;
            if (behavior == null || effect == null)
                return;

            float bonus = behavior.GetEquipped()
                .Where(tassel => DragonBannerTasselDefinitions.GetBannerEffect(tassel) == effect)
                .Sum(tassel => effect.GetBonusAtLevel(behavior.GetBannerTier()));

            if (bonus == 0f)
                return;

            // The first tuple value is morale loss and the second is morale gained.
            // DecreasedMoraleShock must reduce the loss for the banner's formation
            // on either battle side; scaling morale gained would penalize defenders.
            float multiplier = Math.Max(0f, 1f + bonus);
            __result = new ValueTuple<float, float>(__result.Item1 * multiplier, __result.Item2);
        }
    }
}



