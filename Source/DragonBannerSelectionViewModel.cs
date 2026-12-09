using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace DragonBannerUnfurled
{
    public sealed class DragonBannerSelectionViewModel : ViewModel
    {
        private readonly DragonBannerBehavior _behavior;
        private readonly Action _closeScreen;
        private readonly MBBindingList<DragonBannerTasselItemViewModel> _tassels =
            new MBBindingList<DragonBannerTasselItemViewModel>();
        private string _selectionCountText;
        private string _tierText;
        private bool _canApply;

        public DragonBannerSelectionViewModel(DragonBannerBehavior behavior, Action closeScreen)
        {
            _behavior = behavior;
            _closeScreen = closeScreen;

            HashSet<DragonBannerTassel> equipped = new HashSet<DragonBannerTassel>(behavior.GetEquipped());
            int tier = behavior.GetBannerTier();
            foreach (DragonBannerTassel tassel in DragonBannerTasselDefinitions.All.Where(behavior.Owns))
            {
                BannerEffect effect = DragonBannerTasselDefinitions.GetBannerEffect(tassel);
                string value = effect == null ? string.Empty : effect.GetBonusStringAtLevel(tier);
                _tassels.Add(new DragonBannerTasselItemViewModel(
                    tassel,
                    DragonBannerTasselDefinitions.GetDisplayName(tassel),
                    DragonBannerTasselDefinitions.GetEffectDescription(tassel),
                    "Tier " + tier + " effect: " + value,
                    equipped.Contains(tassel),
                    ToggleTassel));
            }

            _tierText = "Current banner strength: Tier " + tier;
            RefreshSelectionSummary();
        }

        [DataSourceProperty]
        public MBBindingList<DragonBannerTasselItemViewModel> Tassels => _tassels;

        [DataSourceProperty]
        public string SelectionCountText
        {
            get => _selectionCountText;
            private set => SetField(ref _selectionCountText, value, nameof(SelectionCountText));
        }

        [DataSourceProperty]
        public string TierText
        {
            get => _tierText;
            private set => SetField(ref _tierText, value, nameof(TierText));
        }

        [DataSourceProperty]
        public bool CanApply
        {
            get => _canApply;
            private set => SetField(ref _canApply, value, nameof(CanApply));
        }

        public void ExecuteApply()
        {
            List<DragonBannerTassel> selected = _tassels
                .Where(item => item.IsSelected)
                .Select(item => item.Tassel)
                .ToList();

            if (!_behavior.SetEquipped(selected))
            {
                InformationManager.DisplayMessage(new InformationMessage(
                    "Select between one and three tassels that you own."));
                return;
            }

            InformationManager.DisplayMessage(new InformationMessage(
                "Attached " + selected.Count + " tassel" + (selected.Count == 1 ? "." : "s.")));
            _closeScreen?.Invoke();
        }

        public void ExecuteCancel()
        {
            _closeScreen?.Invoke();
        }

        public override void OnFinalize()
        {
            foreach (DragonBannerTasselItemViewModel tassel in _tassels)
                tassel.OnFinalize();
            _tassels.Clear();
            base.OnFinalize();
        }

        private void ToggleTassel(DragonBannerTasselItemViewModel item)
        {
            if (item == null)
                return;

            if (!item.IsSelected && _tassels.Count(tassel => tassel.IsSelected) >= 3)
            {
                InformationManager.DisplayMessage(new InformationMessage(
                    "You can attach no more than three tassels."));
                return;
            }

            item.IsSelected = !item.IsSelected;
            RefreshSelectionSummary();
        }

        private void RefreshSelectionSummary()
        {
            int count = _tassels.Count(item => item.IsSelected);
            SelectionCountText = "Tassels selected: " + count + " / 3";
            CanApply = count >= 1 && count <= 3;
        }

    }

    public sealed class DragonBannerTasselItemViewModel : ViewModel
    {
        private readonly Action<DragonBannerTasselItemViewModel> _toggle;
        private bool _isSelected;

        public DragonBannerTasselItemViewModel(
            DragonBannerTassel tassel,
            string displayName,
            string description,
            string effectText,
            bool isSelected,
            Action<DragonBannerTasselItemViewModel> toggle)
        {
            Tassel = tassel;
            DisplayName = displayName;
            Description = description;
            EffectText = effectText;
            _isSelected = isSelected;
            _toggle = toggle;
        }

        public DragonBannerTassel Tassel { get; }

        [DataSourceProperty]
        public string DisplayName { get; }

        [DataSourceProperty]
        public string Description { get; }

        [DataSourceProperty]
        public string EffectText { get; }

        [DataSourceProperty]
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value)
                    return;

                _isSelected = value;
                OnPropertyChangedWithValue(value, nameof(IsSelected));
            }
        }

        [DataSourceProperty]
        public string SelectionLabel => IsSelected ? "Attached" : "Attach";

        public void ExecuteToggle()
        {
            _toggle?.Invoke(this);
            OnPropertyChanged(nameof(SelectionLabel));
        }
    }
}
