using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using MCM.Abstractions.Base.Global;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapNotificationTypes;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.SaveSystem;
using TaleWorlds.ScreenSystem;
using static TaleWorlds.CampaignSystem.CampaignTime;


namespace WorldEventsAnnouncer
{
    public class SubModule : MBSubModuleBase
    {
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            var harmony = new Harmony("WorldEventsAnnouncerPatch");
            harmony.PatchAll();
        }

        protected override void InitializeGameStarter(Game game, IGameStarter starterObject)
        {
            if (starterObject is CampaignGameStarter starter)
            {
                starter.AddBehavior(new WorldEventsBehavior());
            }
        }

        protected override void OnSubModuleUnloaded()
        {
            base.OnSubModuleUnloaded();

        }

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            base.OnBeforeInitialModuleScreenSetAsRoot();

        }
    }

    public class WorldEventsBehavior : CampaignBehaviorBase
    {
        [CommandLineFunctionality.CommandLineArgumentFunction("announcement_window", "wea")]
        public static string ConsoleShowWorldEventsAnnoncementWindow(List<string> strings)
        {
            WorldEventsBehavior.CreateAnnouncementWindowVMLayer();
            return "Announcement window spawned.";
        }
        [CommandLineFunctionality.CommandLineArgumentFunction("popup_current_season", "wea")]
        public static string ConsoleShowCurrentSeasonPopup(List<string> strings)
        {
            ShowSeasonAnnouncementPopup(CampaignTime.Now.GetSeasonOfYear);
            return "Popup spawned.";
        }

        public Seasons season = CampaignTime.Now.GetSeasonOfYear;
        public static Seasons pastSeason = CampaignTime.Now.GetSeasonOfYear;

        public static int ChildrenBornCount = 0;
        public static int HeroComesOfAgeCount = 0;
        public static int HeroesDiedCount = 0;
        public static int HeroesDiedOfOldAgeCount = 0;
        public static int HeroesDiedInLaborCount = 0;
        public static int HeroesDiedInBattleCount = 0;
        public static int HeroesExecutedCount = 0;
        public static int HeroesLostCount = 0;
        public static int HeroesMarriedCount = 0;
        public static int WarsDeclaredCount = 0;
        public static List<string> WarDeclarations = new List<string>();

        public static int TEMPChildrenBornCount = 0;
        public static int TEMPHeroComesOfAgeCount = 0;
        public static int TEMPHeroesDiedCount = 0;
        public static int TEMPHeroesDiedOfOldAgeCount = 0;
        public static int TEMPHeroesDiedInLaborCount = 0;
        public static int TEMPHeroesDiedInBattleCount = 0;
        public static int TEMPHeroesExecutedCount = 0;
        public static int TEMPHeroesLostCount = 0;
        public static int TEMPHeroesMarriedCount = 0;
        public static int TEMPWarsDeclaredCount = 0;
        public static List<string> TEMPWarDeclarations = new List<string>();

        public override void RegisterEvents()
        {
            CampaignEvents.HeroCreated.AddNonSerializedListener(this, OnHeroCreatedEvent);
            CampaignEvents.HeroComesOfAgeEvent.AddNonSerializedListener(this, OnHeroComesOfAgeEvent);
            CampaignEvents.HeroKilledEvent.AddNonSerializedListener(this, OnHeroKilledEvent);
            CampaignEvents.HeroesMarried.AddNonSerializedListener(this, OnHeroesMarriedEvent);
            CampaignEvents.WarDeclared.AddNonSerializedListener(this, OnWarDeclaredEvent);
            CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTickEvent);
            CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreatedEvent));
        }

        private void OnDailyTickEvent()
        {
            if (CampaignTime.Now.GetSeasonOfYear != season)
            {
                pastSeason = season;
                
                ShowSeasonAnnouncementPopup(pastSeason);

                season = CampaignTime.Now.GetSeasonOfYear;

                TEMPChildrenBornCount = ChildrenBornCount;
                TEMPHeroComesOfAgeCount = HeroComesOfAgeCount;
                TEMPHeroesDiedCount = HeroesDiedCount;
                TEMPHeroesDiedOfOldAgeCount = HeroesDiedOfOldAgeCount;
                TEMPHeroesDiedInLaborCount = HeroesDiedInLaborCount;
                TEMPHeroesDiedInBattleCount = HeroesDiedInBattleCount;
                TEMPHeroesExecutedCount = HeroesExecutedCount;
                TEMPHeroesLostCount = HeroesLostCount;
                TEMPHeroesMarriedCount = HeroesMarriedCount;
                TEMPWarsDeclaredCount = WarsDeclaredCount;
                TEMPWarDeclarations = new List<string>(WarDeclarations);

                ResetAllVariables();
            }
        }

        private static void ShowSeasonAnnouncementPopup(Seasons pastSeason)
        {
            MBTextManager.SetTextVariable("Season", pastSeason.ToString());

            if (pastSeason == Seasons.Autumn)
                Campaign.Current.CampaignInformationManager.NewMapNoticeAdded(new CustomWorldEventsAnnouncerAutumnMapNotification(new TextObject("{Season} Announcement")));
            else if (pastSeason == Seasons.Spring)
                Campaign.Current.CampaignInformationManager.NewMapNoticeAdded(new CustomWorldEventsAnnouncerSpringMapNotification(new TextObject("{Season} Announcement")));
            else if (pastSeason == Seasons.Summer)
                Campaign.Current.CampaignInformationManager.NewMapNoticeAdded(new CustomWorldEventsAnnouncerSummerMapNotification(new TextObject("{Season} Announcement")));
            else if (pastSeason == Seasons.Winter)
                Campaign.Current.CampaignInformationManager.NewMapNoticeAdded(new CustomWorldEventsAnnouncerWinterMapNotification(new TextObject("{Season} Announcement")));
        }

        public void ResetAllVariables()
        {
            ChildrenBornCount = 0;
            HeroComesOfAgeCount = 0;
            HeroesDiedCount = 0;
            HeroesDiedOfOldAgeCount = 0;
            HeroesDiedInLaborCount = 0;
            HeroesDiedInBattleCount = 0;
            HeroesExecutedCount = 0;
            HeroesLostCount = 0;
            HeroesMarriedCount = 0;
            WarsDeclaredCount = 0;
            WarDeclarations.Clear();
        }

        private void OnHeroCreatedEvent(Hero hero, bool isBornNaturally)
        {
            if (isBornNaturally)
                ChildrenBornCount++;
        }

        private void OnHeroComesOfAgeEvent(Hero hero)
        {
            HeroComesOfAgeCount++;
        }

        private void OnHeroKilledEvent(Hero victim, Hero killer, KillCharacterAction.KillCharacterActionDetail detail, bool showNotification)
        {
            HeroesDiedCount++;

            if (detail == KillCharacterAction.KillCharacterActionDetail.DiedOfOldAge)
            {
                HeroesDiedOfOldAgeCount++;
            }
            else if (detail == KillCharacterAction.KillCharacterActionDetail.DiedInLabor)
            {
                HeroesDiedInLaborCount++;
            }
            else if (detail == KillCharacterAction.KillCharacterActionDetail.DiedInBattle)
            {
                HeroesDiedInBattleCount++;
            }
            else if (detail == KillCharacterAction.KillCharacterActionDetail.Executed)
            {
                HeroesExecutedCount++;
            }
            else if (detail == KillCharacterAction.KillCharacterActionDetail.Lost)
            {
                HeroesLostCount++;
            }
        }

        private void OnHeroesMarriedEvent(Hero husband, Hero wife, bool showNotification)
        {
            HeroesMarriedCount++;
        }

        private void OnWarDeclaredEvent(IFaction faction1, IFaction faction2, DeclareWarAction.DeclareWarDetail declareWarDetail)
        {
            WarsDeclaredCount++;
            string declaration = $"{faction1.Name.ToString()} declared war on {faction2.Name.ToString()}";
            WarDeclarations.Add(declaration);
        }

        public override void SyncData(IDataStore dataStore)
        {
            dataStore.SyncData("WEA_ChildrenBornCount", ref ChildrenBornCount);
            dataStore.SyncData("WEA_HeroComesOfAgeCount", ref HeroComesOfAgeCount);
            dataStore.SyncData("WEA_HeroesDiedCount", ref HeroesDiedCount);
            dataStore.SyncData("WEA_HeroesDiedOfOldAgeCount", ref HeroesDiedOfOldAgeCount);
            dataStore.SyncData("WEA_HeroesDiedInLaborCount", ref HeroesDiedInLaborCount);
            dataStore.SyncData("WEA_HeroesDiedInBattleCount", ref HeroesDiedInBattleCount);
            dataStore.SyncData("WEA_HeroesExecutedCount", ref HeroesExecutedCount);
            dataStore.SyncData("WEA_HeroesLostCount", ref HeroesLostCount);
            dataStore.SyncData("WEA_HeroesMarriedCount", ref HeroesMarriedCount);
            dataStore.SyncData("WEA_WarsDeclaredCount", ref WarsDeclaredCount);
            dataStore.SyncData("WEA_WarDeclarations", ref WarDeclarations);
        }

        private void OnNewGameCreatedEvent(CampaignGameStarter starter)
        {
            ResetAllVariables();
        }

        private static GauntletLayer? _gauntletLayer;
        private static GauntletMovie? _gauntletMovie;
        private static WEAPopupVM? _popupVM;

        public static void CreateAnnouncementWindowVMLayer()
        {
            MBTextManager.SetTextVariable("Season", pastSeason.ToString());
            MBTextManager.SetTextVariable("ChildrenBornCount", TEMPChildrenBornCount);
            MBTextManager.SetTextVariable("HeroComesOfAgeCount", TEMPHeroComesOfAgeCount);
            MBTextManager.SetTextVariable("HeroesDiedCount", TEMPHeroesDiedCount);
            MBTextManager.SetTextVariable("HeroesDiedOfOldAgeCount", TEMPHeroesDiedOfOldAgeCount);
            MBTextManager.SetTextVariable("HeroesDiedInLaborCount", TEMPHeroesDiedInLaborCount);
            MBTextManager.SetTextVariable("HeroesDiedInBattleCount", TEMPHeroesDiedInBattleCount);
            MBTextManager.SetTextVariable("HeroesExecutedCount", TEMPHeroesExecutedCount);
            MBTextManager.SetTextVariable("HeroesLostCount", TEMPHeroesLostCount);
            MBTextManager.SetTextVariable("HeroesMarriedCount", TEMPHeroesMarriedCount);
            MBTextManager.SetTextVariable("WarsDeclaredCount", TEMPWarsDeclaredCount);
            MBTextManager.SetTextVariable("WarDeclarations", string.Join("\n", TEMPWarDeclarations));

            string PopupTitleText = new TextObject("{Season} Announcement").ToString();

            string mainText = new TextObject("What Happened In {Season} Season (last 21 days):\n\n" +
                    "Heroes and Lords died:  {HeroesDiedCount}\n\n" +
                    " - executed:  {HeroesExecutedCount}\n" +
                    " - in battle:  {HeroesDiedInBattleCount}\n" +
                    " - of old age:  {HeroesDiedOfOldAgeCount}\n" +
                    " - while giving birth:  {HeroesDiedInLaborCount}\n" +
                    " - lost:  {HeroesLostCount}\n\n" +
                    "Children born:  {ChildrenBornCount}\n\n" +
                    "Heroes came of age:  {HeroComesOfAgeCount}\n\n" +
                    "Marriages:  {HeroesMarriedCount}\n\n" +
                    "Wars declared:  {WarsDeclaredCount}\n\n" +
                    "{WarDeclarations}").ToString();

            string multiText = new TextObject("What Happened In {Season} Season (last 21 days):\n\n" +
                    "Heroes and Lords died:  {HeroesDiedCount}\n\n" +
                    " - executed:  {HeroesExecutedCount}\n" +
                    " - in battle:  {HeroesDiedInBattleCount}\n" +
                    " - of old age:  {HeroesDiedOfOldAgeCount}\n" +
                    " - while giving birth:  {HeroesDiedInLaborCount}\n" +
                    " - lost:  {HeroesLostCount}\n\n" +
                    "Children born:  {ChildrenBornCount}\n\n" +
                    "Heroes came of age:  {HeroComesOfAgeCount}\n\n" +
                    "Marriages:  {HeroesMarriedCount}\n\n" +
                    "Wars declared:  {WarsDeclaredCount}\n\n" +
                    "{WarDeclarations}").ToString();

            try
            {
                bool flag = _gauntletLayer != null;
                if (!flag)
                {
                    _gauntletLayer = new GauntletLayer(1000, "GauntletLayer", false);
                    
                    if (_popupVM == null)
                        _popupVM = new WEAPopupVM(PopupTitleText, mainText);

                    _gauntletMovie = (GauntletMovie)_gauntletLayer.LoadMovie("WorldEventsAnnouncerPopup", _popupVM);
                    _gauntletLayer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.All);
                    ScreenManager.TopScreen.AddLayer(_gauntletLayer);
                    _gauntletLayer.IsFocusLayer = true;
                    ScreenManager.TrySetFocus(_gauntletLayer);
                    _popupVM.Refresh();
                }
            }
            catch (Exception)
            {
                
            }
        }


        public static void DeletePopupVMLayer()
        {
            ScreenBase topScreen = ScreenManager.TopScreen;
            bool flag = _gauntletLayer != null;
            if (flag)
            {
                _gauntletLayer.InputRestrictions.ResetInputRestrictions();
                _gauntletLayer.IsFocusLayer = false;
                bool flag2 = _gauntletMovie != null;
                if (flag2)
                {
                    _gauntletLayer.ReleaseMovie(_gauntletMovie);
                }
                topScreen.RemoveLayer(_gauntletLayer);
            }
            _gauntletLayer = null;
            _gauntletMovie = null;
            _popupVM = null;
        }
    }

    public class CustomWorldEventsAnnouncerAutumnMapNotification : InformationData
    {
        private readonly MCMSettings settings = AttributeGlobalSettings<MCMSettings>.Instance ?? new MCMSettings();
        
        public CustomWorldEventsAnnouncerAutumnMapNotification(TextObject description) : base(description) { }

        public override TextObject TitleText
        {
            get { return new TextObject("Autumn Announcements"); }
        }

        public override string SoundEventPath => settings.NotificationSound?.SelectedValue ?? "event:/ui/notification/quest_start";
    }

    public class CustomWorldEventsAnnouncerSpringMapNotification : InformationData
    {
        private readonly MCMSettings settings = AttributeGlobalSettings<MCMSettings>.Instance ?? new MCMSettings();

        public CustomWorldEventsAnnouncerSpringMapNotification(TextObject description) : base(description) { }

        public override TextObject TitleText
        {
            get { return new TextObject("Spring Announcements!"); }
        }

        public override string SoundEventPath => settings.NotificationSound?.SelectedValue ?? "event:/ui/notification/quest_start";
    }

    public class CustomWorldEventsAnnouncerSummerMapNotification : InformationData
    {
        private readonly MCMSettings settings = AttributeGlobalSettings<MCMSettings>.Instance ?? new MCMSettings();

        public CustomWorldEventsAnnouncerSummerMapNotification(TextObject description) : base(description) { }

        public override TextObject TitleText
        {
            get { return new TextObject("Summer Announcements!"); }
        }

        public override string SoundEventPath => settings.NotificationSound?.SelectedValue ?? "event:/ui/notification/quest_start";
    }

    public class CustomWorldEventsAnnouncerWinterMapNotification : InformationData
    {
        private readonly MCMSettings settings = AttributeGlobalSettings<MCMSettings>.Instance ?? new MCMSettings();

        public CustomWorldEventsAnnouncerWinterMapNotification(TextObject description) : base(description) { }

        public override TextObject TitleText
        {
            get { return new TextObject("Winter Announcements!"); }
        }

        public override string SoundEventPath => settings.NotificationSound?.SelectedValue ?? "event:/ui/notification/quest_start";
    }

    public class CustomWorldEventsAnnouncerAutumnMapNotificationVM : MapNotificationItemBaseVM
    {
        public CustomWorldEventsAnnouncerAutumnMapNotificationVM(CustomWorldEventsAnnouncerAutumnMapNotification data) : base(data)
        {
            base.NotificationIdentifier = "custom_world_events_announcer_autumn_map_notification";

            this._onInspect = delegate ()
            {
                SoundEvent.PlaySound2D("event:/ui/notification/quest_start");
                WorldEventsBehavior.CreateAnnouncementWindowVMLayer();
            };
        }
    }

    public class CustomWorldEventsAnnouncerSpringMapNotificationVM : MapNotificationItemBaseVM
    {
        public CustomWorldEventsAnnouncerSpringMapNotificationVM(CustomWorldEventsAnnouncerSpringMapNotification data) : base(data)
        {
            base.NotificationIdentifier = "custom_world_events_announcer_spring_map_notification";

            this._onInspect = delegate ()
            {
                SoundEvent.PlaySound2D("event:/ui/notification/quest_start");
                WorldEventsBehavior.CreateAnnouncementWindowVMLayer();
            };
        }
    }

    public class CustomWorldEventsAnnouncerSummerMapNotificationVM : MapNotificationItemBaseVM
    {
        public CustomWorldEventsAnnouncerSummerMapNotificationVM(CustomWorldEventsAnnouncerSummerMapNotification data) : base(data)
        {
            base.NotificationIdentifier = "custom_world_events_announcer_summer_map_notification";

            this._onInspect = delegate ()
            {
                SoundEvent.PlaySound2D("event:/ui/notification/quest_start");
                WorldEventsBehavior.CreateAnnouncementWindowVMLayer();
            };
        }
    }

    public class CustomWorldEventsAnnouncerWinterMapNotificationVM : MapNotificationItemBaseVM
    {
        public CustomWorldEventsAnnouncerWinterMapNotificationVM(CustomWorldEventsAnnouncerWinterMapNotification data) : base(data)
        {
            base.NotificationIdentifier = "custom_world_events_announcer_winter_map_notification";

            this._onInspect = delegate ()
            {
                SoundEvent.PlaySound2D("event:/ui/notification/quest_start");
                WorldEventsBehavior.CreateAnnouncementWindowVMLayer();
            };
        }
    }

    [HarmonyPatch(typeof(MapNotificationVM), "PopulateTypeDictionary")]
    internal class PopulateNotificationsPatch
    {
        private static void Postfix(MapNotificationVM __instance)
        {
            var fieldInfo = __instance.GetType().GetField("_itemConstructors", BindingFlags.Instance | BindingFlags.NonPublic);
            if (fieldInfo?.GetValue(__instance) is Dictionary<Type, Type> dic)
            {
                dic.Add(typeof(CustomWorldEventsAnnouncerAutumnMapNotification), typeof(CustomWorldEventsAnnouncerAutumnMapNotificationVM));
                dic.Add(typeof(CustomWorldEventsAnnouncerSpringMapNotification), typeof(CustomWorldEventsAnnouncerSpringMapNotificationVM));
                dic.Add(typeof(CustomWorldEventsAnnouncerSummerMapNotification), typeof(CustomWorldEventsAnnouncerSummerMapNotificationVM));
                dic.Add(typeof(CustomWorldEventsAnnouncerWinterMapNotification), typeof(CustomWorldEventsAnnouncerWinterMapNotificationVM));
            }
        }
    }

    public class CustomSaveDefiner : SaveableTypeDefiner
    {
        public CustomSaveDefiner() : base(130572222) { }

        protected override void DefineClassTypes()
        {
            base.AddClassDefinition(typeof(CustomWorldEventsAnnouncerAutumnMapNotification), 1);
            base.AddClassDefinition(typeof(CustomWorldEventsAnnouncerSpringMapNotification), 2);
            base.AddClassDefinition(typeof(CustomWorldEventsAnnouncerSummerMapNotification), 3);
            base.AddClassDefinition(typeof(CustomWorldEventsAnnouncerWinterMapNotification), 4);
        }
    }

    public class WEAPopupVM : ViewModel
    {
        private string _title;
        private string _mainText;

        public WEAPopupVM(string title, string mainText)
        {

            this.Title = title;
            this.MainText = mainText;
        }

        public void Close()
        {
            WorldEventsBehavior.DeletePopupVMLayer();
        }

        public void Refresh()
        {
            this.Title = _title;
            this.MainText = _mainText;
        }

        public string Title
        {
            get
            {
                return this._title;
            }
            set
            {
                this._title = value;
                base.OnPropertyChangedWithValue(value, "PopupTitle");
            }
        }

        public string MainText
        {
            get
            {
                return this._mainText;
            }
            set
            {
                this._mainText = value;
                base.OnPropertyChangedWithValue(value, "PopupMainText");
            }
        }
    }
}