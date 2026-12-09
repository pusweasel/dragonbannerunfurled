using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.ModuleManager;
using TaleWorlds.ObjectSystem;
using TaleWorlds.ScreenSystem;
using StoryMode.Quests.FirstPhase;

namespace DragonBannerUnfurled
{
    public sealed class DragonBannerBehavior : CampaignBehaviorBase
    {
        public const string IstianaHeroId = "storymode_imperial_mentor_istiana";
        public const string ArzagosHeroId = "storymode_imperial_mentor_arzagos";

        private List<string> _owned = new List<string>();
        private List<string> _equipped = new List<string>();
        private List<string> _claimedKingdoms = new List<string>();
        private bool _istianaGranted;
        private bool _arzagosGranted;
        private bool _warSailsChoiceMade;
        // Persist this as a string. The campaign serializer does not know the
        // mod's enum type and logged a missing definition during autosaves.
        private string _tasselHeldByNords = string.Empty;

        public static DragonBannerBehavior Instance { get; private set; }
        public bool HasDragonBanner => IsDragonBannerInMainParty();

        public DragonBannerBehavior()
        {
            Instance = this;
        }

        public override void RegisterEvents()
        {
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
            CampaignEvents.TickEvent.AddNonSerializedListener(this, OnTick);
            CampaignEvents.RulingClanChanged.AddNonSerializedListener(this, OnRulingClanChanged);
        }

        public override void SyncData(IDataStore dataStore)
        {
            dataStore.SyncData("DBU_OwnedTassels", ref _owned);
            dataStore.SyncData("DBU_EquippedTassels", ref _equipped);
            dataStore.SyncData("DBU_ClaimedKingdoms", ref _claimedKingdoms);
            dataStore.SyncData("DBU_IstianaGranted", ref _istianaGranted);
            dataStore.SyncData("DBU_ArzagosGranted", ref _arzagosGranted);
            dataStore.SyncData("DBU_WarSailsChoiceMade", ref _warSailsChoiceMade);
            dataStore.SyncData("DBU_NordHeldTasselId", ref _tasselHeldByNords);

            _owned ??= new List<string>();
            _equipped ??= new List<string>();
            _claimedKingdoms ??= new List<string>();
            _equipped = _equipped.Take(3).ToList();
        }

        private void OnSessionLaunched(CampaignGameStarter starter)
        {
            new DragonBannerDialogs(this).RegisterDialogs();
        }

        private void OnTick(float dt)
        {
            if (HasDragonBanner && !Owns(DragonBannerTassel.Standard))
                Unlock(DragonBannerTassel.Standard);

            ClaimPlayerRulerTassel();

        }

        public void HandleSelectionShortcut()
        {
            if (Campaign.Current == null || !HasDragonBanner || DragonBannerSelectionScreen.IsOpen ||
                !IsMainCampaignMapScreen())
                return;

            DragonBannerSettings settings = DragonBannerSettings.Instance;
            string keyName = settings?.ShortcutKey?.SelectedValue ?? "B";
            string modifier = settings?.ShortcutModifier?.SelectedValue ?? "Ctrl";
            if (!Enum.TryParse(keyName, true, out InputKey key) || !Input.IsKeyPressed(key))
                return;

            bool controlDown = Input.IsKeyDown(InputKey.LeftControl) || Input.IsKeyDown(InputKey.RightControl);
            bool altDown = Input.IsKeyDown(InputKey.LeftAlt) || Input.IsKeyDown(InputKey.RightAlt);
            bool shiftDown = Input.IsKeyDown(InputKey.LeftShift) || Input.IsKeyDown(InputKey.RightShift);
            bool wantsControl = modifier.Split('+').Contains("Ctrl");
            bool wantsAlt = modifier.Split('+').Contains("Alt");
            bool wantsShift = modifier.Split('+').Contains("Shift");

            if (controlDown == wantsControl && altDown == wantsAlt && shiftDown == wantsShift)
                DragonBannerSelectionScreen.Open(this);
        }

        private static bool IsMainCampaignMapScreen()
        {
            string screenType = ScreenManager.TopScreen?.GetType().FullName;
            return screenType == "SandBox.View.Map.MapScreen" ||
                   screenType == "NavalDLC.View.Map.NavalMapScreen";
        }

        private void OnRulingClanChanged(Kingdom kingdom, Clan newRulingClan)
        {
            if (kingdom != null && newRulingClan == Clan.PlayerClan)
                ClaimKingdomTassel(kingdom);
        }

        private void ClaimPlayerRulerTassel()
        {
            Kingdom kingdom = Clan.PlayerClan?.Kingdom;
            if (kingdom != null && kingdom.Leader?.Clan == Clan.PlayerClan)
                ClaimKingdomTassel(kingdom);
        }

        private bool ClaimKingdomTassel(Kingdom kingdom)
        {
            DragonBannerTassel tassel;
            if (kingdom == null ||
                !DragonBannerTasselDefinitions.TryGetForKingdom(kingdom, out tassel) ||
                _claimedKingdoms.Contains(kingdom.StringId))
                return false;

            _claimedKingdoms.Add(kingdom.StringId);
            Unlock(tassel);
            return true;
        }

        public bool Owns(DragonBannerTassel tassel)
        {
            return _owned.Contains(tassel.ToString());
        }

        public string GetTasselAcquisitionHint(DragonBannerTassel tassel)
        {
            if (tassel == DragonBannerTassel.Standard)
                return "Assemble the Dragon Banner and keep it in your main party; the Standard Tassel is granted automatically.";

            if (tassel == DragonBannerTassel.Istiana || tassel == DragonBannerTassel.Arzagos)
            {
                string mentor = tassel == DragonBannerTassel.Istiana ? "Istiana" : "Arzagos";
                if (!IsWarSailsEnabled())
                    return "After assembling the Dragon Banner, start the Create Kingdom quest through " + mentor +
                           ". You do not need to actually found the kingdom.";

                return "Speak with the ruler of its kingdom to buy it, capture the ruler and exchange their freedom for it, " +
                       "or become that kingdom's ruler. If the kingdom has already fallen, ask me to recover " +
                       "its tassel.";
            }

            return "Speak with the ruler of its kingdom to buy it, capture the ruler and exchange their freedom for it, " +
                   "or become that kingdom's ruler. If the kingdom has already fallen, ask me to recover " +
                   "its tassel.";
        }

        public bool IsNordHeldTassel(DragonBannerTassel tassel)
        {
            return IsWarSailsEnabled() &&
                   TryGetNordHeldTassel(out DragonBannerTassel nordHeldTassel) &&
                   nordHeldTassel == tassel;
        }

        public bool IsTasselKingdomEliminated(DragonBannerTassel tassel)
        {
            return Kingdom.All.Any(kingdom =>
                kingdom != null && kingdom.IsEliminated &&
                DragonBannerTasselDefinitions.TryGetForKingdom(kingdom, out DragonBannerTassel kingdomTassel) &&
                kingdomTassel == tassel);
        }

        public string GetTasselKingdomRulerName(DragonBannerTassel tassel)
        {
            Kingdom kingdom = Kingdom.All.FirstOrDefault(candidate =>
                candidate != null && !candidate.IsEliminated &&
                DragonBannerTasselDefinitions.TryGetForKingdom(candidate, out DragonBannerTassel kingdomTassel) &&
                kingdomTassel == tassel);
            return GetRulerTitleAndKingdom(kingdom);
        }

        public string GetNordRulerTitleAndKingdom()
        {
            Kingdom kingdom = Kingdom.All.FirstOrDefault(candidate =>
                candidate != null && !candidate.IsEliminated &&
                DragonBannerTasselDefinitions.IsNordicKingdom(candidate));
            return GetRulerTitleAndKingdom(kingdom);
        }

        private static string GetRulerTitleAndKingdom(Kingdom kingdom)
        {
            if (kingdom?.Leader == null)
                return "No living ruler";

            string rulerName = kingdom.Leader.Name?.ToString();
            string rulerTitle = kingdom.EncyclopediaRulerTitle?.ToString();
            string kingdomName = kingdom.Name?.ToString();
            if (string.IsNullOrWhiteSpace(rulerTitle))
                rulerTitle = "Ruler";
            if (string.IsNullOrWhiteSpace(rulerName))
                rulerName = "Unknown";
            if (string.IsNullOrWhiteSpace(kingdomName))
                kingdomName = "their kingdom";

            return rulerTitle + " " + rulerName + " of " + kingdomName;
        }

        public bool Unlock(DragonBannerTassel tassel)
        {
            string id = tassel.ToString();
            if (_owned.Contains(id))
                return false;

            _owned.Add(id);
            return true;
        }

        public bool IsKingdomTasselClaimed(string kingdomId)
        {
            return string.IsNullOrEmpty(kingdomId) || _claimedKingdoms.Contains(kingdomId);
        }

        public bool IsDefeatedTasselAvailable(DragonBannerTassel tassel)
        {
            return !Owns(tassel) && Campaign.Current != null &&
                   Kingdom.All.Any(kingdom =>
                       kingdom != null && kingdom.IsEliminated &&
                       DragonBannerTasselDefinitions.TryGetForKingdom(kingdom, out DragonBannerTassel eliminatedTassel) &&
                       eliminatedTassel == tassel);
        }

        public IReadOnlyList<DragonBannerTassel> GetAvailableDefeatedTassels()
        {
            if (Campaign.Current == null)
                return Array.Empty<DragonBannerTassel>();

            List<DragonBannerTassel> available = new List<DragonBannerTassel>();
            foreach (Kingdom kingdom in Kingdom.All)
            {
                if (kingdom == null || !kingdom.IsEliminated ||
                    !DragonBannerTasselDefinitions.TryGetForKingdom(kingdom, out DragonBannerTassel tassel) ||
                    Owns(tassel) || available.Contains(tassel))
                    continue;

                available.Add(tassel);
            }

            return available;
        }

        public bool ClaimDefeatedTassel(DragonBannerTassel tassel)
        {
            if (!IsDefeatedTasselAvailable(tassel))
                return false;

            Unlock(tassel);
            return true;
        }

        public bool CanMentorGrant(
            DragonBannerTassel mentorTassel,
            string mentorId = null)
        {
            if (mentorId == null)
                mentorId = Hero.OneToOneConversationHero?.StringId;

            if (!HasDragonBanner ||
                (mentorTassel == DragonBannerTassel.Istiana && mentorId != IstianaHeroId) ||
                (mentorTassel == DragonBannerTassel.Arzagos && mentorId != ArzagosHeroId) ||
                !IsCreateKingdomQuestActiveFor(mentorId))
                return false;

            if (IsWarSailsEnabled())
                return !_warSailsChoiceMade;

            return mentorTassel == DragonBannerTassel.Istiana
                ? !_istianaGranted
                : !_arzagosGranted;
        }

        public void OnCreateKingdomQuestStarted(CreateKingdomQuest quest)
        {
            if (quest == null || !quest.IsOngoing || quest.QuestGiver == null ||
                !HasDragonBanner)
                return;

            string mentorId = quest.QuestGiver.StringId;
            if (mentorId == IstianaHeroId)
                GrantMentorTassel(DragonBannerTassel.Istiana, mentorId);
            else if (mentorId == ArzagosHeroId)
                GrantMentorTassel(DragonBannerTassel.Arzagos, mentorId);
        }
        private static bool IsCreateKingdomQuestActiveFor(string mentorId)
        {
            return !string.IsNullOrEmpty(mentorId) &&
                   Campaign.Current?.QuestManager?.Quests
                       .OfType<CreateKingdomQuest>()
                       .Any(quest => quest.IsOngoing &&
                                     quest.QuestGiver != null &&
                                     quest.QuestGiver.StringId == mentorId) == true;
        }

        public void GrantMentorTassel(DragonBannerTassel mentorTassel, string mentorId = null)
        {
            if (!CanMentorGrant(mentorTassel, mentorId))
                return;

            if (!IsWarSailsEnabled())
            {
                if (mentorTassel == DragonBannerTassel.Istiana)
                {
                    _istianaGranted = true;
                    Unlock(DragonBannerTassel.Istiana);
                }
                else
                {
                    _arzagosGranted = true;
                    Unlock(DragonBannerTassel.Arzagos);
                }
                return;
            }

            DragonBannerSelectionInquiries.ChooseMentorTassel(tassel =>
            {
                _warSailsChoiceMade = true;
                DragonBannerTassel other = tassel == DragonBannerTassel.Istiana
                    ? DragonBannerTassel.Arzagos
                    : DragonBannerTassel.Istiana;
                _tasselHeldByNords = other.ToString();
                Unlock(tassel);
            });
        }

        public bool CanNordKingGiveTassel(Hero hero)
        {
            Kingdom kingdom = hero?.Clan?.Kingdom;
            return IsWarSailsEnabled() &&
                   _warSailsChoiceMade &&
                   DragonBannerTasselDefinitions.IsNordicKingdom(kingdom) &&
                   !IsAtWarWithKingdom(kingdom) &&
                   kingdom.Leader == hero &&
                   TryGetNordHeldTassel(out DragonBannerTassel tassel) &&
                   !Owns(tassel);
        }
        public bool CanMentorReportNordRaid()
        {
            return IsWarSailsEnabled() &&
                   _warSailsChoiceMade &&
                   HasDragonBanner &&
                   TryGetNordHeldTassel(out DragonBannerTassel tassel) &&
                   !Owns(tassel);
        }

        public bool AreAllNordKingdomsEliminated()
        {
            return Campaign.Current != null &&
                   Kingdom.All.Any(kingdom => kingdom != null &&
                       DragonBannerTasselDefinitions.IsNordicKingdom(kingdom)) &&
                   !Kingdom.All.Any(kingdom =>
                       kingdom != null && !kingdom.IsEliminated &&
                       DragonBannerTasselDefinitions.IsNordicKingdom(kingdom));
        }

        public string GetNordRulerName()
        {
            Kingdom kingdom = Kingdom.All.FirstOrDefault(candidate =>
                !candidate.IsEliminated &&
                DragonBannerTasselDefinitions.IsNordicKingdom(candidate));
            return kingdom?.Leader?.Name?.ToString() ?? "the Nord King";
        }

        public bool TryPurchaseNordTassel(Hero seller)
        {
            if (seller == null || !CanNordKingGiveTassel(seller))
                return false;

            int price = GetTasselPrice(seller);
            if (Hero.MainHero.Gold < price)
                return false;

            GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, seller, price, false);
            if (!TryGetNordHeldTassel(out DragonBannerTassel tassel))
                return false;

            Unlock(tassel);
            return true;
        }

        public bool TryExchangeCapturedNordLeader(Hero leader)
        {
            Kingdom kingdom = leader?.Clan?.Kingdom;
            if (leader == null || !leader.IsPrisoner || kingdom == null ||
                kingdom.Leader != leader ||
                !DragonBannerTasselDefinitions.IsNordicKingdom(kingdom) ||
                !_warSailsChoiceMade ||
                !TryGetNordHeldTassel(out DragonBannerTassel tassel) || Owns(tassel))
                return false;

            Unlock(tassel);
            EndCaptivityAction.ApplyByReleasedByChoice(leader, Hero.MainHero);
            return true;
        }
        public IReadOnlyList<DragonBannerTassel> GetNordTasselsAvailableAfterElimination()
        {
            if (!IsWarSailsEnabled() || !HasDragonBanner || !AreAllNordKingdomsEliminated())
                return Array.Empty<DragonBannerTassel>();

            List<DragonBannerTassel> missingMentorTassels = new List<DragonBannerTassel>();
            if (!Owns(DragonBannerTassel.Istiana))
                missingMentorTassels.Add(DragonBannerTassel.Istiana);
            if (!Owns(DragonBannerTassel.Arzagos))
                missingMentorTassels.Add(DragonBannerTassel.Arzagos);

            if (_warSailsChoiceMade &&
                TryGetNordHeldTassel(out DragonBannerTassel nordHeldTassel) &&
                missingMentorTassels.Contains(nordHeldTassel))
                return new[] { nordHeldTassel };

            // Legacy saves may have completed the banner quest before this mod
            // recorded the War Sails choice. In that case, recover every missing
            // mentor tassel instead of requiring a choice flag that cannot exist.
            return missingMentorTassels;
        }

        public bool CanClaimNordTasselAfterElimination()
        {
            return GetNordTasselsAvailableAfterElimination().Count > 0;
        }

        public IReadOnlyList<DragonBannerTassel> ClaimNordTasselAfterElimination()
        {
            IReadOnlyList<DragonBannerTassel> available = GetNordTasselsAvailableAfterElimination();
            if (available.Count == 0)
                return Array.Empty<DragonBannerTassel>();

            foreach (DragonBannerTassel tassel in available)
                Unlock(tassel);

            if (!_warSailsChoiceMade)
                _warSailsChoiceMade = true;

            return available;
        }

        private bool TryGetNordHeldTassel(out DragonBannerTassel tassel)
        {
            return Enum.TryParse(_tasselHeldByNords, out tassel) &&
                   DragonBannerTasselDefinitions.All.Contains(tassel);
        }

        public bool IsWarSailsEnabled()
        {
            return ModuleHelper.IsModuleActive("NavalDLC");
        }

        public bool IsDragonBannerInMainParty()
        {
            ItemObject banner = MBObjectManager.Instance?.GetObject<ItemObject>("dragon_banner");
            if (banner == null)
                return false;

            MobileParty party = MobileParty.MainParty;
            if (party != null && party.ItemRoster != null &&
                party.ItemRoster.GetItemNumber(banner) > 0)
                return true;

            Hero mainHero = Hero.MainHero;
            if (mainHero == null)
                return false;

            Equipment[] equipmentSets = { mainHero.BattleEquipment, mainHero.CivilianEquipment };
            foreach (Equipment equipment in equipmentSets)
            {
                if (equipment == null)
                    continue;

                for (int slot = 0; slot < (int)EquipmentIndex.NumEquipmentSetSlots; slot++)
                {
                    if (equipment.GetEquipmentFromSlot((EquipmentIndex)slot).Item == banner)
                        return true;
                }
            }

            return false;
        }

        public int GetBannerTier()
        {
            DragonBannerSettings settings = DragonBannerSettings.Instance;
            if (settings == null)
                return 1;

            if (!settings.UseAutomaticTier)
                return Math.Max(1, Math.Min(3, settings.OverrideTier));

            Kingdom kingdom = Clan.PlayerClan?.Kingdom;
            if (kingdom == null)
                return 1;

            int minimumClanTier = Math.Max(0, Math.Min(6, settings.MinimumClanTier));
            int vassalCount = kingdom.Clans.Count(clan =>
                clan != Clan.PlayerClan && clan.Tier >= minimumClanTier);

            int tier3Threshold = Math.Max(1, settings.Tier3Threshold);
            int tier2Threshold = Math.Min(tier3Threshold, Math.Max(1, settings.Tier2Threshold));
            if (vassalCount >= tier3Threshold)
                return 3;
            if (vassalCount >= tier2Threshold)
                return 2;
            return 1;
        }

        public IReadOnlyList<DragonBannerTassel> GetEquipped()
        {
            return _equipped
                .Select(id => (DragonBannerTassel)Enum.Parse(typeof(DragonBannerTassel), id))
                .ToArray();
        }

        public bool SetEquipped(IReadOnlyList<DragonBannerTassel> tassels)
        {
            if (tassels == null || tassels.Count < 1 || tassels.Count > 3 ||
                tassels.Distinct().Count() != tassels.Count ||
                tassels.Any(tassel => !Owns(tassel)))
                return false;

            _equipped = tassels.Select(tassel => tassel.ToString()).ToList();
            return true;
        }

        public bool Equip(DragonBannerTassel tassel, int slot)
        {
            if (slot < 0 || slot >= 3 || !Owns(tassel))
                return false;

            List<DragonBannerTassel> current = GetEquipped().ToList();
            if (slot > current.Count || current.Where((value, index) => index != slot).Contains(tassel))
                return false;

            if (slot == current.Count)
                current.Add(tassel);
            else
                current[slot] = tassel;

            return SetEquipped(current);
        }

        public void GrantAllTassels()
        {
            foreach (DragonBannerTassel tassel in DragonBannerTasselDefinitions.All)
                Unlock(tassel);

            InformationManager.DisplayMessage(
                new InformationMessage("Dragon Banner Unfurled: all tassels granted."));
        }

        public int GetTasselPrice(Hero seller)
        {
            DragonBannerSettings settings = DragonBannerSettings.Instance;
            if (settings == null)
                return 10000;

            double factor = 1.0;
            if (settings.UseTradeDiscount)
                factor *= Math.Max(0.0, 1.0 - Hero.MainHero.GetSkillValue(DefaultSkills.Trade) * 0.002);
            if (settings.UseCharmDiscount)
                factor *= Math.Max(0.0, 1.0 - Hero.MainHero.GetSkillValue(DefaultSkills.Charm) * 0.002);
            if (settings.UseRelationDiscount && seller != null)
                factor *= Math.Max(0.0, 1.0 - Hero.MainHero.GetRelation(seller) * 0.005);

            return (int)Math.Ceiling(settings.GetBasePrice() * factor);
        }

        public bool IsAtWarWithKingdom(Kingdom kingdom)
        {
            Clan playerClan = Clan.PlayerClan;
            if (kingdom == null || playerClan == null)
                return false;

            IFaction playerFaction = playerClan.Kingdom;
            if (playerFaction == null)
                playerFaction = playerClan;

            return kingdom.IsAtWarWith(playerFaction);
        }

        public bool TryPurchaseTassel(Kingdom kingdom, Hero seller)
        {
            DragonBannerTassel tassel;
            if (kingdom == null ||
                IsAtWarWithKingdom(kingdom) ||
                !DragonBannerTasselDefinitions.TryGetForKingdom(kingdom, out tassel) ||
                IsKingdomTasselClaimed(kingdom.StringId))
                return false;

            int price = GetTasselPrice(seller);
            if (Hero.MainHero.Gold < price)
                return false;

            GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, seller, price, false);
            _claimedKingdoms.Add(kingdom.StringId);
            Unlock(tassel);
            return true;
        }

        public bool TryExchangeCapturedLeader(Hero leader)
        {
            Kingdom kingdom = leader?.Clan?.Kingdom;
            DragonBannerTassel tassel;
            if (leader == null || !leader.IsPrisoner ||
                kingdom == null || kingdom.Leader != leader ||
                !DragonBannerTasselDefinitions.TryGetForKingdom(kingdom, out tassel) ||
                IsKingdomTasselClaimed(kingdom.StringId))
                return false;

            _claimedKingdoms.Add(kingdom.StringId);
            Unlock(tassel);
            EndCaptivityAction.ApplyByReleasedByChoice(leader, Hero.MainHero);
            return true;
        }

        public static bool IsDragonBannerEquippedInMainParty()
        {
            return Instance != null && Instance.HasDragonBanner;
        }
    }
}








