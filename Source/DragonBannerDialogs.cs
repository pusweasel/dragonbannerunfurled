using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace DragonBannerUnfurled
{
    public sealed class DragonBannerDialogs
    {
        private readonly DragonBannerBehavior _behavior;

        public DragonBannerDialogs(DragonBannerBehavior behavior)
        {
            _behavior = behavior;
        }

        public void RegisterDialogs()
        {
            Campaign.Current.ConversationManager.AddDialogFlow(CreateRulerWartimeRefusalFlow(), this);
            Campaign.Current.ConversationManager.AddDialogFlow(CreateRulerFlow(), this);
            Campaign.Current.ConversationManager.AddDialogFlow(CreatePrisonerFlow(), this);
            Campaign.Current.ConversationManager.AddDialogFlow(CreateNordFlow(), this);
            Campaign.Current.ConversationManager.AddDialogFlow(CreateIstianaFlow(), this);
            Campaign.Current.ConversationManager.AddDialogFlow(CreateArzagosFlow(), this);
            Campaign.Current.ConversationManager.AddDialogFlow(CreateNordRaidHintFlow(DragonBannerBehavior.IstianaHeroId, 237), this);
            Campaign.Current.ConversationManager.AddDialogFlow(CreateNordRaidHintFlow(DragonBannerBehavior.ArzagosHeroId, 238), this);
            Campaign.Current.ConversationManager.AddDialogFlow(CreateNordEliminationFallbackFlow(DragonBannerBehavior.IstianaHeroId, 239), this);
            Campaign.Current.ConversationManager.AddDialogFlow(CreateNordEliminationFallbackFlow(DragonBannerBehavior.ArzagosHeroId, 240), this);
            Campaign.Current.ConversationManager.AddDialogFlow(
                CreateTasselInformationFlow(DragonBannerBehavior.IstianaHeroId, 270), this);
            Campaign.Current.ConversationManager.AddDialogFlow(
                CreateTasselInformationFlow(DragonBannerBehavior.ArzagosHeroId, 271), this);
            Campaign.Current.ConversationManager.AddDialogFlow(
                CreateTasselAcquisitionFlow(DragonBannerBehavior.IstianaHeroId, 272), this);
            Campaign.Current.ConversationManager.AddDialogFlow(
                CreateTasselAcquisitionFlow(DragonBannerBehavior.ArzagosHeroId, 273), this);
            Campaign.Current.ConversationManager.AddDialogFlow(CreateDefeatedKingdomFlow(DragonBannerBehavior.IstianaHeroId, 235), this);
            Campaign.Current.ConversationManager.AddDialogFlow(CreateDefeatedKingdomFlow(DragonBannerBehavior.ArzagosHeroId, 236), this);
        }

        private static Hero CurrentHero => Hero.OneToOneConversationHero;
        private static Kingdom CurrentKingdom => CurrentHero?.Clan?.Kingdom;

        private bool CanBuyFromRuler()
        {
            Hero hero = CurrentHero;
            Kingdom kingdom = CurrentKingdom;
            DragonBannerTassel tassel;
            return hero != null && hero.IsAlive && !hero.IsPrisoner &&
                   hero != Hero.MainHero && kingdom != null && !kingdom.IsEliminated &&
                   kingdom.Leader == hero &&
                   !_behavior.IsAtWarWithKingdom(kingdom) &&
                   DragonBannerTasselDefinitions.TryGetForKingdom(kingdom, out tassel) &&
                   !_behavior.IsKingdomTasselClaimed(kingdom.StringId);
        }

        private bool CanRefuseRulerPurchaseDuringWar()
        {
            Hero hero = CurrentHero;
            Kingdom kingdom = CurrentKingdom;
            DragonBannerTassel tassel;
            return hero != null && hero.IsAlive && !hero.IsPrisoner &&
                   hero != Hero.MainHero && kingdom != null && !kingdom.IsEliminated &&
                   kingdom.Leader == hero &&
                   _behavior.IsAtWarWithKingdom(kingdom) &&
                   DragonBannerTasselDefinitions.TryGetForKingdom(kingdom, out tassel) &&
                   !_behavior.IsKingdomTasselClaimed(kingdom.StringId);
        }

        private bool CanExchangeLeaderFreedom()
        {
            Hero hero = CurrentHero;
            Kingdom kingdom = CurrentKingdom;
            DragonBannerTassel tassel;
            return hero != null && hero.IsAlive && hero.IsPrisoner &&
                   hero != Hero.MainHero && kingdom != null && kingdom.Leader == hero &&
                   DragonBannerTasselDefinitions.TryGetForKingdom(kingdom, out tassel) &&
                   !_behavior.IsKingdomTasselClaimed(kingdom.StringId);
        }

        private DialogFlow CreateRulerFlow()
        {
            return DialogFlow.CreateDialogFlow("hero_main_options", 230)
                .PlayerLine(new TextObject("I wish to discuss my claim to your kingdom's Dragon Banner tassel."))
                .Condition(CanBuyFromRuler)
                .NpcLine(new TextObject("The tassel is valuable. Make me a proper offer."))
                .BeginPlayerOptions()
                    .PlayerOption(new TextObject("I will pay your price."))
                    .NpcLine(new TextObject("Then let us settle the matter."))
                    .Consequence(OfferPurchase)
                    .CloseDialog()
                    .PlayerOption(new TextObject("I will leave the matter for another time."))
                    .NpcLine(new TextObject("As you wish."))
                    .CloseDialog()
                .EndPlayerOptions()
                .CloseDialog();
        }

        private DialogFlow CreateRulerWartimeRefusalFlow()
        {
            return DialogFlow.CreateDialogFlow("hero_main_options", 229)
                .PlayerLine(new TextObject("I wish to discuss my claim to your kingdom's Dragon Banner tassel."))
                .Condition(CanRefuseRulerPurchaseDuringWar)
                .NpcLine(new TextObject(
                    "It would not be proper to sell such a relic to an enemy. Perhaps if our kingdoms were at peace."))
                .CloseDialog();
        }

        private void OfferPurchase()
        {
            Hero seller = CurrentHero;
            Kingdom kingdom = CurrentKingdom;
            if (seller == null || kingdom == null)
                return;

            int price = _behavior.GetTasselPrice(seller);
            bool canPay = Hero.MainHero.Gold >= price;
            InquiryData inquiry = new InquiryData(
                "Purchase Kingdom Tassel",
                canPay
                    ? "Pay " + price.ToString("N0") + " denars for " +
                      DragonBannerTasselDefinitions.GetDisplayName(GetKingdomTassel(kingdom)) + "?"
                    : "You need " + price.ToString("N0") + " denars to buy this tassel.",
                canPay,
                true,
                "Pay",
                "Cancel",
                () =>
                {
                    if (_behavior.TryPurchaseTassel(kingdom, seller))
                        InformationManager.DisplayMessage(new InformationMessage("The kingdom's tassel is now yours."));
                },
                null,
                string.Empty,
                0f,
                null,
                () => (canPay, string.Empty),
                () => (true, string.Empty));

            InformationManager.ShowInquiry(inquiry, true, true);
        }

        private static DragonBannerTassel GetKingdomTassel(Kingdom kingdom)
        {
            DragonBannerTassel tassel;
            return DragonBannerTasselDefinitions.TryGetForKingdom(kingdom, out tassel)
                ? tassel
                : DragonBannerTassel.Standard;
        }

        private DialogFlow CreatePrisonerFlow()
        {
            return DialogFlow.CreateDialogFlow("hero_main_options", 231)
                .PlayerLine(new TextObject("I will exchange your freedom for your kingdom's Dragon Banner tassel."))
                .Condition(CanExchangeLeaderFreedom)
                .NpcLine(new TextObject("Release me, and my kingdom's tassel is yours."))
                .Consequence(() =>
                {
                    if (_behavior.TryExchangeCapturedLeader(CurrentHero))
                        InformationManager.DisplayMessage(new InformationMessage(
                            "The captive ruler was released in exchange for the kingdom's tassel."));
                })
                .CloseDialog();
        }

        private bool CanNordKingOffer()
        {
            return _behavior.CanNordKingGiveTassel(CurrentHero);
        }

        private DialogFlow CreateNordFlow()
        {
            return DialogFlow.CreateDialogFlow("hero_main_options", 232)
                .PlayerLine(new TextObject("I heard the tassel I seek was taken in a Nordic raid."))
                .Condition(CanNordKingOffer)
                .NpcLine(new TextObject("It is true. The tassel is in my possession."))
                .BeginPlayerOptions()
                    .PlayerOption(new TextObject("I will pay for the tassel."))
                    .NpcLine(new TextObject("Pay, and it is yours."))
                    .Consequence(OfferNordPurchase)
                    .CloseDialog()
                    .PlayerOption(new TextObject("Release me and the tassel is yours."))
                    .Condition(() => CurrentHero != null && CurrentHero.IsPrisoner)
                    .NpcLine(new TextObject("Very well. Release me, and take it."))
                    .Consequence(() =>
                    {
                        if (_behavior.TryExchangeCapturedNordLeader(CurrentHero))
                            InformationManager.DisplayMessage(new InformationMessage(
                                "The Nord ruler was released in exchange for the stolen tassel."));
                    })
                    .CloseDialog()
                .EndPlayerOptions()
                .CloseDialog();
        }

        private void OfferNordPurchase()
        {
            Hero seller = CurrentHero;
            if (seller == null)
                return;

            int price = _behavior.GetTasselPrice(seller);
            bool canPay = Hero.MainHero.Gold >= price;
            InquiryData inquiry = new InquiryData(
                "Purchase the Stolen Tassel",
                canPay
                    ? "Pay " + price.ToString("N0") + " denars for the tassel taken in the Nordic raid?"
                    : "You need " + price.ToString("N0") + " denars to buy this tassel.",
                canPay,
                true,
                "Pay",
                "Cancel",
                () =>
                {
                    if (_behavior.TryPurchaseNordTassel(seller))
                        InformationManager.DisplayMessage(new InformationMessage("The stolen tassel is now yours."));
                },
                null,
                string.Empty,
                0f,
                null,
                () => (canPay, string.Empty),
                () => (true, string.Empty));

            InformationManager.ShowInquiry(inquiry, true, true);
        }

        private DialogFlow CreateIstianaFlow()
        {
            return CreateMentorFlow(DragonBannerBehavior.IstianaHeroId, 233, DragonBannerTassel.Istiana,
                "Istiana has a tassel that can help your troops move swiftly.");
        }

        private DialogFlow CreateArzagosFlow()
        {
            return CreateMentorFlow(DragonBannerBehavior.ArzagosHeroId, 234, DragonBannerTassel.Arzagos,
                "Arzagos has a tassel said to protect shields from damage.");
        }

        private DialogFlow CreateMentorFlow(
            string heroId,
            int priority,
            DragonBannerTassel mentorTassel,
            string response)
        {
            return DialogFlow.CreateDialogFlow("hero_main_options", priority)
                .PlayerLine(new TextObject("I have assembled the Dragon Banner. Tell me what comes next."))
                .Condition(() =>
                    CurrentHero != null &&
                    CurrentHero.StringId == heroId &&
                    _behavior.CanMentorGrant(mentorTassel))
                .NpcLine(new TextObject(response))
                .Consequence(() => _behavior.GrantMentorTassel(mentorTassel))
                .CloseDialog();
        }

        private DialogFlow CreateNordRaidHintFlow(string heroId, int priority)
        {
            TextObject response = new TextObject(
                "I'm afraid my tassel was taken in a Nordic raid. {NORD_RULER} likely has it now.");
            return DialogFlow.CreateDialogFlow("hero_main_options", priority)
                .PlayerLine(new TextObject("I am looking for the tassel I did not choose."), _ =>
                {
                    response.SetTextVariable("NORD_RULER", _behavior.GetNordRulerTitleAndKingdom());
                    return true;
                })
                .Condition(() =>
                    CurrentHero != null &&
                    CurrentHero.StringId == heroId &&
                    _behavior.CanMentorReportNordRaid() &&
                    !_behavior.AreAllNordKingdomsEliminated())
                .NpcLine(response)
                .CloseDialog();
        }

        private DialogFlow CreateNordEliminationFallbackFlow(string heroId, int priority)
        {
            return DialogFlow.CreateDialogFlow("hero_main_options", priority)
                .PlayerLine(new TextObject("The Nord kingdom has fallen. Can you help recover the tassel they took?"))
                .Condition(() =>
                    CurrentHero != null &&
                    CurrentHero.StringId == heroId &&
                    _behavior.CanClaimNordTasselAfterElimination() &&
                    _behavior.AreAllNordKingdomsEliminated())
                .NpcLine(new TextObject("With the Nord kingdom gone, our agents recovered the missing tassels. They are yours."))
                .Consequence(() =>
                {
                    if (_behavior.ClaimNordTasselAfterElimination().Count > 0)
                        InformationManager.DisplayMessage(new InformationMessage(
                            "The missing mentor tassel or tassels were recovered."));
                })
                .CloseDialog();
        }

        private DialogFlow CreateTasselInformationFlow(string heroId, int priority)
        {
            DialogFlow flow = DialogFlow.CreateDialogFlow("hero_main_options", priority)
                .PlayerLine(new TextObject("Tell me about the tassels."))
                .Condition(() => CurrentHero != null && CurrentHero.StringId == heroId)
                .NpcLine(new TextObject("Which tassel would you like to know about?"))
                .BeginPlayerOptions();

            foreach (DragonBannerTassel tassel in DragonBannerTasselDefinitions.All)
            {
                DragonBannerTassel selectedTassel = tassel;
                AddTasselInformationOptions(flow, selectedTassel);
            }

            return flow.EndPlayerOptions().GotoDialogState("hero_main_options");
        }

        private void AddTasselInformationOptions(DialogFlow flow, DragonBannerTassel tassel)
        {
            string name = DragonBannerTasselDefinitions.GetDisplayName(tassel);
            string effect = DragonBannerTasselDefinitions.GetEffectDescription(tassel);
            string infoOption = "The " + name + ".";

            flow.PlayerOption(new TextObject(infoOption))
                .Condition(() => _behavior.Owns(tassel))
                .NpcLine(new TextObject(name + ": " + effect + ". This tassel is in your possession already."))
                .GotoDialogState("hero_main_options");

            if (tassel == DragonBannerTassel.Standard)
            {
                flow.PlayerOption(new TextObject(infoOption))
                    .Condition(() => !_behavior.Owns(tassel))
                    .NpcLine(new TextObject(name + ": " + effect +
                        ". It is granted to you automatically once the Dragon Banner is assembled and in your main party."))
                    .GotoDialogState("hero_main_options");
                return;
            }

            if (tassel == DragonBannerTassel.Istiana || tassel == DragonBannerTassel.Arzagos)
            {
                string associatedMentor = tassel == DragonBannerTassel.Istiana ? "Istiana" : "Arzagos";
                TextObject nordRulerResponse = new TextObject(name + ": " + effect +
                    ". {NORD_RULER_NAME} currently possesses it.");
                flow.PlayerOption(new TextObject(infoOption), _ =>
                {
                    nordRulerResponse.SetTextVariable("NORD_RULER_NAME", _behavior.GetNordRulerName());
                    return true;
                })
                    .Condition(() => !_behavior.Owns(tassel) &&
                                    _behavior.IsNordHeldTassel(tassel) &&
                                    !_behavior.AreAllNordKingdomsEliminated())
                    .NpcLine(nordRulerResponse)
                    .GotoDialogState("hero_main_options");

                flow.PlayerOption(new TextObject(infoOption))
                    .Condition(() => !_behavior.Owns(tassel) &&
                                    _behavior.IsNordHeldTassel(tassel) &&
                                    _behavior.AreAllNordKingdomsEliminated())
                    .NpcLine(new TextObject(name + ": " + effect +
                        ". I recovered it after the Nord kingdom fell."))
                    .GotoDialogState("hero_main_options");

                flow.PlayerOption(new TextObject(infoOption))
                    .Condition(() => !_behavior.Owns(tassel) && !_behavior.IsNordHeldTassel(tassel))
                    .NpcLine(new TextObject(name + ": " + effect + ". " + associatedMentor +
                        " is the mentor who grants it."))
                    .GotoDialogState("hero_main_options");
                return;
            }

            flow.PlayerOption(new TextObject(infoOption))
                .Condition(() => !_behavior.Owns(tassel) && _behavior.IsTasselKingdomEliminated(tassel))
                .NpcLine(new TextObject(name + ": " + effect +
                    ". Istiana and Arzagos recovered it after its kingdom fell."))
                .GotoDialogState("hero_main_options");

            TextObject rulerResponse = new TextObject(name + ": " + effect +
                ". {RULER_TITLE_AND_KINGDOM} currently possesses it.");
            flow.PlayerOption(new TextObject(infoOption), _ =>
            {
                rulerResponse.SetTextVariable("RULER_TITLE_AND_KINGDOM",
                    _behavior.GetTasselKingdomRulerName(tassel));
                return true;
            })
                .Condition(() => !_behavior.Owns(tassel) && !_behavior.IsTasselKingdomEliminated(tassel))
                .NpcLine(rulerResponse)
                .GotoDialogState("hero_main_options");
        }

        private DialogFlow CreateTasselAcquisitionFlow(string heroId, int priority)
        {
            return DialogFlow.CreateDialogFlow("hero_main_options", priority)
                .PlayerLine(new TextObject("What are the ways I can obtain a tassel?"))
                .Condition(() => CurrentHero != null && CurrentHero.StringId == heroId)
                .NpcLine(new TextObject(
                    "The Standard Tassel is granted automatically once you assemble the Dragon Banner and keep it in your main party. " +
                    "For Istiana's or Arzagos's tassel, assemble the banner and start the Create Kingdom quest through that mentor; " +
                    "you do not have to found the kingdom. With War Sails, choose either mentor tassel and the Nord ruler holds the " +
                    "unchosen one. If all Nord kingdoms fall, ask either mentor to recover the missing tassel or tassels. " +
                    "For a kingdom tassel, buy it from that kingdom's ruler, capture the ruler and exchange their freedom for it, or " +
                    "become that kingdom's ruler. If the kingdom is eliminated, ask me to recover the tassel."))
                .GotoDialogState("hero_main_options");
        }

        private DialogFlow CreateDefeatedKingdomFlow(string heroId, int priority)
        {
            return DialogFlow.CreateDialogFlow("hero_main_options", priority)
                .PlayerLine(new TextObject("A kingdom is no more but I did not recover it's tassel. Can you help me find the lost tassel?"))
                .Condition(() =>
                    CurrentHero != null &&
                    CurrentHero.StringId == heroId &&
                    _behavior.HasDragonBanner &&
                    _behavior.GetAvailableDefeatedTassels().Count > 0)
                .NpcLine(new TextObject("Lucky for you I had my spies looking out for exactly that. They managed to recover said tassel. Choose a defeated kingdom, and I will give you its tassel."))
                .Consequence(() =>
                {
                    DragonBannerSelectionInquiries.ChooseDefeatedKingdomTassel(
                        _behavior.GetAvailableDefeatedTassels(),
                        tassel =>
                        {
                            if (_behavior.ClaimDefeatedTassel(tassel))
                                InformationManager.DisplayMessage(new InformationMessage(
                                    DragonBannerTasselDefinitions.GetDisplayName(tassel) + " received."));
                        });
                })
                .CloseDialog();
        }
    }
}

