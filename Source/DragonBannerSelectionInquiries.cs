using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace DragonBannerUnfurled
{
    internal static class DragonBannerSelectionInquiries
    {
        public static void ChooseMentorTassel(Action<DragonBannerTassel> onSelected)
        {
            List<InquiryElement> options = new List<InquiryElement>
            {
                new InquiryElement(DragonBannerTassel.Istiana, "Istiana: Troop Movement Speed",
                    null, true, "Increased troop movement speed."),
                new InquiryElement(DragonBannerTassel.Arzagos, "Arzagos: Shield Damage Reduction",
                    null, true, "Decreased shield damage taken.")
            };

            MultiSelectionInquiryData data = new MultiSelectionInquiryData(
                "Choose Your First Tassel",
                "Choose one tassel. The Nord King will hold the other one.",
                options,
                true,
                1,
                1,
                "Choose",
                "Cancel",
                selected =>
                {
                    if (selected != null && selected.Count == 1)
                        onSelected?.Invoke((DragonBannerTassel)selected[0].Identifier);
                },
                null,
                string.Empty,
                false);

            MBInformationManager.ShowMultiSelectionInquiry(data, true, true);
        }

        public static void ChooseDefeatedKingdomTassel(
            IReadOnlyList<DragonBannerTassel> tassels,
            Action<DragonBannerTassel> onSelected)
        {
            List<InquiryElement> options = tassels.Select(tassel =>
                new InquiryElement(tassel,
                    DragonBannerTasselDefinitions.GetDisplayName(tassel),
                    null,
                    true,
                    DragonBannerTasselDefinitions.GetEffectDescription(tassel))).ToList();

            MultiSelectionInquiryData data = new MultiSelectionInquiryData(
                "Claim a Defeated Kingdom's Tassel",
                "Select the tassel of a kingdom you helped defeat.",
                options,
                true,
                1,
                1,
                "Claim Tassel",
                "Cancel",
                selected =>
                {
                    if (selected != null && selected.Count == 1)
                        onSelected?.Invoke((DragonBannerTassel)selected[0].Identifier);
                },
                null,
                string.Empty,
                false);

            MBInformationManager.ShowMultiSelectionInquiry(data, true, true);
        }
    }
}
