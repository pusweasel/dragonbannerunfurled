using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;

namespace DragonBannerUnfurled
{
    public sealed class DragonBannerSelectionScreen : ScreenBase
    {
        private readonly DragonBannerBehavior _behavior;
        private GauntletLayer _gauntletLayer;
        private GauntletMovieIdentifier _movie;
        private DragonBannerSelectionViewModel _viewModel;
        private CampaignTimeControlMode _previousTimeControlMode;

        public static bool IsOpen { get; private set; }

        private DragonBannerSelectionScreen(DragonBannerBehavior behavior)
        {
            _behavior = behavior;
        }

        public static void Open(DragonBannerBehavior behavior)
        {
            if (IsOpen || behavior == null || !behavior.HasDragonBanner)
                return;

            if (!DragonBannerTasselDefinitions.All.Any(behavior.Owns))
            {
                InformationManager.DisplayMessage(new InformationMessage(
                    "The Dragon Banner must grant at least one tassel before it can be attached."));
                return;
            }

            DragonBannerSelectionScreen screen = new DragonBannerSelectionScreen(behavior);
            Campaign campaign = Campaign.Current;
            screen._previousTimeControlMode = campaign?.TimeControlMode ?? CampaignTimeControlMode.Stop;
            IsOpen = true;
            try
            {
                if (campaign != null)
                    campaign.TimeControlMode = CampaignTimeControlMode.Stop;
                ScreenManager.PushScreen(screen);
            }
            catch
            {
                IsOpen = false;
                if (Campaign.Current != null)
                    Campaign.Current.TimeControlMode = screen._previousTimeControlMode;
                throw;
            }
        }

        protected override void OnInitialize()
        {
            base.OnInitialize();

            _viewModel = new DragonBannerSelectionViewModel(_behavior, CloseScreen);
            _gauntletLayer = new GauntletLayer("DragonBannerUnfurledSelection", 100, true)
            {
                IsFocusLayer = true
            };
            _gauntletLayer.InputRestrictions.SetInputRestrictions();
            _movie = _gauntletLayer.LoadMovie("DragonBannerUnfurledSelection", _viewModel);
            AddLayer(_gauntletLayer);
        }

        protected override void OnActivate()
        {
            base.OnActivate();
            if (_gauntletLayer != null)
            {
                _gauntletLayer.IsFocusLayer = true;
                ScreenManager.TrySetFocus(_gauntletLayer);
            }
        }

        protected override void OnDeactivate()
        {
            if (_gauntletLayer != null)
            {
                _gauntletLayer.IsFocusLayer = false;
                ScreenManager.TryLoseFocus(_gauntletLayer);
            }

            base.OnDeactivate();
        }

        protected override void OnFinalize()
        {
            if (_viewModel != null)
            {
                _viewModel.OnFinalize();
                _viewModel = null;
            }

            if (_gauntletLayer != null)
            {
                if (_movie != null)
                    _gauntletLayer.ReleaseMovie(_movie);
                RemoveLayer(_gauntletLayer);
                _gauntletLayer = null;
                _movie = null;
            }

            if (Campaign.Current != null)
                Campaign.Current.TimeControlMode = _previousTimeControlMode;
            IsOpen = false;

            base.OnFinalize();
        }

        private static void CloseScreen()
        {
            ScreenManager.PopScreen();
        }
    }
}
