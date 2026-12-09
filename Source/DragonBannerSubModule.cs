using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DragonBannerUnfurled
{
    public sealed class DragonBannerSubModule : MBSubModuleBase
    {
        private Harmony _harmony;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
            try
            {
                _harmony = new Harmony("com.dragonbannerunfurled.banner.auras");
                _harmony.PatchAll(typeof(DragonBannerSubModule).Assembly);
            }
            catch (Exception exception)
            {
                Debug.Print("[Dragon Banner Unfurled] Initialization failed: " + exception);
            }
        }

        protected override void OnApplicationTick(float dt)
        {
            base.OnApplicationTick(dt);
            DragonBannerBehavior.Instance?.HandleSelectionShortcut();
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs args)
        {
            string detail = args.ExceptionObject is Exception exception
                ? exception.ToString()
                : Convert.ToString(args.ExceptionObject);
            Debug.Print("[Dragon Banner Unfurled] Unhandled exception (terminating=" +
                        args.IsTerminating + "): " + detail);
        }

        protected override void OnSubModuleUnloaded()
        {
            _harmony?.UnpatchAll("com.dragonbannerunfurled.banner.auras");
            base.OnSubModuleUnloaded();
        }

        protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
        {
            base.OnGameStart(game, gameStarterObject);
            if (game.GameType is Campaign && gameStarterObject is CampaignGameStarter starter)
                starter.AddBehavior(new DragonBannerBehavior());
        }
    }
}
