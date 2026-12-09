using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace DragonBannerUnfurled
{
    public enum DragonBannerTassel
    {
        Standard,
        Istiana,
        Arzagos,
        Vlandia,
        Battania,
        Sturgia,
        NorthernEmpire,
        WesternEmpire,
        SouthernEmpire,
        Aserai,
        Khuzait
    }

    public static class DragonBannerTasselDefinitions
    {
        public static readonly DragonBannerTassel[] All =
        {
            DragonBannerTassel.Standard,
            DragonBannerTassel.Istiana,
            DragonBannerTassel.Arzagos,
            DragonBannerTassel.Vlandia,
            DragonBannerTassel.Battania,
            DragonBannerTassel.Sturgia,
            DragonBannerTassel.NorthernEmpire,
            DragonBannerTassel.WesternEmpire,
            DragonBannerTassel.SouthernEmpire,
            DragonBannerTassel.Aserai,
            DragonBannerTassel.Khuzait
        };

        public static BannerEffect GetBannerEffect(DragonBannerTassel tassel)
        {
            switch (tassel)
            {
                case DragonBannerTassel.Standard:
                    return DefaultBannerEffects.IncreasedMeleeDamageAgainstMountedTroops;
                case DragonBannerTassel.Istiana:
                    return DefaultBannerEffects.IncreasedTroopMovementSpeed;
                case DragonBannerTassel.Arzagos:
                    return DefaultBannerEffects.DecreasedShieldDamage;
                case DragonBannerTassel.Vlandia:
                    return DefaultBannerEffects.IncreasedChargeDamage;
                case DragonBannerTassel.Battania:
                    return DefaultBannerEffects.IncreasedRangedDamage;
                case DragonBannerTassel.Sturgia:
                    return DefaultBannerEffects.DecreasedRangedAttackDamage;
                case DragonBannerTassel.NorthernEmpire:
                    return DefaultBannerEffects.DecreasedMeleeAttackDamage;
                case DragonBannerTassel.WesternEmpire:
                    return DefaultBannerEffects.DecreasedMoraleShock;
                case DragonBannerTassel.SouthernEmpire:
                    return DefaultBannerEffects.IncreasedMeleeDamage;
                case DragonBannerTassel.Aserai:
                    return DefaultBannerEffects.DecreasedRangedAccuracyPenalty;
                case DragonBannerTassel.Khuzait:
                    return DefaultBannerEffects.IncreasedMountMovementSpeed;
                default:
                    return null;
            }
        }

        public static string GetDisplayName(DragonBannerTassel tassel)
        {
            switch (tassel)
            {
                case DragonBannerTassel.Standard: return "Standard Tassel";
                case DragonBannerTassel.Istiana: return "Istiana's Tassel";
                case DragonBannerTassel.Arzagos: return "Arzagos's Tassel";
                case DragonBannerTassel.Vlandia: return "Vlandian Tassel";
                case DragonBannerTassel.Battania: return "Battanian Tassel";
                case DragonBannerTassel.Sturgia: return "Sturgian Tassel";
                case DragonBannerTassel.NorthernEmpire: return "Northern Imperial Tassel";
                case DragonBannerTassel.WesternEmpire: return "Western Imperial Tassel";
                case DragonBannerTassel.SouthernEmpire: return "Southern Imperial Tassel";
                case DragonBannerTassel.Aserai: return "Aserai Tassel";
                case DragonBannerTassel.Khuzait: return "Khuzait Tassel";
                default: return tassel.ToString();
            }
        }

        public static string GetEffectDescription(DragonBannerTassel tassel)
        {
            switch (tassel)
            {
                case DragonBannerTassel.Standard: return "Increased damage against mounted troops";
                case DragonBannerTassel.Istiana: return "Increased troop movement speed";
                case DragonBannerTassel.Arzagos: return "Decreased shield damage taken";
                case DragonBannerTassel.Vlandia: return "Increased charge damage";
                case DragonBannerTassel.Battania: return "Increased ranged damage";
                case DragonBannerTassel.Sturgia: return "Decreased ranged damage taken";
                case DragonBannerTassel.NorthernEmpire: return "Decreased melee damage taken";
                case DragonBannerTassel.WesternEmpire: return "Decreased morale shock";
                case DragonBannerTassel.SouthernEmpire: return "Increased melee damage";
                case DragonBannerTassel.Aserai: return "Decreased ranged accuracy penalty";
                case DragonBannerTassel.Khuzait: return "Increased mount movement speed";
                default: return string.Empty;
            }
        }

        public static bool TryGetForKingdom(Kingdom kingdom, out DragonBannerTassel tassel)
        {
            string id = (kingdom?.StringId ?? string.Empty).ToLowerInvariant();

            switch (id)
            {
                case "vlandia":
                    tassel = DragonBannerTassel.Vlandia;
                    return true;
                case "battania":
                    tassel = DragonBannerTassel.Battania;
                    return true;
                case "sturgia":
                    tassel = DragonBannerTassel.Sturgia;
                    return true;
                case "empire_w":
                case "empire_west":
                case "western_empire":
                    tassel = DragonBannerTassel.WesternEmpire;
                    return true;
                case "empire_s":
                case "empire_south":
                case "southern_empire":
                    tassel = DragonBannerTassel.SouthernEmpire;
                    return true;
                case "empire":
                case "northern_empire":
                    tassel = DragonBannerTassel.NorthernEmpire;
                    return true;
                case "aserai":
                    tassel = DragonBannerTassel.Aserai;
                    return true;
                case "khuzait":
                    tassel = DragonBannerTassel.Khuzait;
                    return true;
                default:
                    tassel = default(DragonBannerTassel);
                    return false;
            }
        }
        public static bool IsNordicKingdom(Kingdom kingdom)
        {
            string key = ((kingdom?.StringId ?? string.Empty) + " " +
                          (kingdom?.Culture?.StringId ?? string.Empty)).ToLowerInvariant();
            return key.Contains("nord");
        }
    }
}



