using System;
using HarmonyLib;
using Leclair.Stardew.BetterGameMenu;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.BellsAndWhistles;
using StardewValley.Menus;
using StardewValley.Minigames;

namespace BentleyPlayz.ArcadeAnywhere;

internal sealed class ModEntry : Mod
{
    private const string BetterGameMenuId = "leclair.bettergamemenu";
    private const string ArcadeTabId = "BentleyPlayz.ArcadeAnywhere";
    private const string VanillaArcadeTabName = "bentleyplayz_arcade";
    private IBetterGameMenuApi? betterGameMenuApi;
    private bool betterGameMenuTabRegistered;
    private static ModEntry? Instance { get; set; }

    public override void Entry(IModHelper helper)
    {
        Instance = this;
        var harmony = new Harmony(this.ModManifest.UniqueID);
        harmony.PatchAll();
        helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
        this.Monitor.Log("Arcade Anywhere loaded. The main game menu will contain one Arcade button opening both vanilla arcade games.", LogLevel.Info);
    }

    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        if (!this.Helper.ModRegistry.IsLoaded(BetterGameMenuId))
        {
            this.Monitor.Log("Better Game Menu isn't loaded; the vanilla game-menu button will be used.", LogLevel.Info);
            return;
        }

        try
        {
            this.betterGameMenuApi = this.Helper.ModRegistry.GetApi<IBetterGameMenuApi>(BetterGameMenuId);
            if (this.betterGameMenuApi is null)
            {
                this.Monitor.Log("Better Game Menu API isn't available; the vanilla game-menu button will be used.", LogLevel.Warn);
                return;
            }

            this.betterGameMenuApi.RegisterTab(
                id: ArcadeTabId,
                order: 180,
                getDisplayName: () => "Arcade Anywhere",
                getIcon: () => (
                    new IBetterGameMenuApi.DrawDelegate((batch, bounds) =>
                        SpriteText.drawString(batch, "A", bounds.X + 4, bounds.Y + 2)),
                    false
                ),
                priority: 100,
                getPageInstance: menu => this.CreateLauncherPage(menu.xPositionOnScreen, menu.yPositionOnScreen, menu.width, menu.height)
            );

            this.betterGameMenuTabRegistered = true;
            this.Monitor.Log("Registered Arcade Anywhere as a top-level game-menu tab.", LogLevel.Info);
        }
        catch (Exception ex)
        {
            this.betterGameMenuApi = null;
            this.betterGameMenuTabRegistered = false;
            this.Monitor.Log($"Couldn't register with Better Game Menu; the vanilla game-menu button will be used. {ex}", LogLevel.Warn);
        }
    }

    private ArcadeLauncherPage CreateLauncherPage(int x, int y, int width, int height)
    {
        return new ArcadeLauncherPage(x, y, width, height, this.LaunchJunimoKart, this.LaunchPrairieKing);
    }

    private void LaunchJunimoKart()
    {
        this.LaunchArcadeGame(() => new MineCart(5, 4), "Junimo Kart");
    }

    private void LaunchPrairieKing()
    {
        this.LaunchArcadeGame(() => new AbigailGame(false), "Journey of the Prairie King");
    }

    private void LaunchArcadeGame(Func<IMinigame> createGame, string gameName)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save before launching an arcade game.", LogLevel.Warn);
            return;
        }

        if (Game1.currentMinigame is not null || Game1.CurrentEvent is not null)
        {
            this.Monitor.Log("An arcade game can't be launched while another minigame or event is active.", LogLevel.Warn);
            return;
        }

        try
        {
            Game1.activeClickableMenu = null;
            Game1.currentMinigame = createGame();
            this.Monitor.Log($"Launching vanilla {gameName}.", LogLevel.Info);
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"Couldn't launch {gameName}: {ex}", LogLevel.Error);
        }
    }

    internal static void AddVanillaArcadeButton(GameMenu menu)
    {
        if (menu.tabs.Exists(tab => tab.name == VanillaArcadeTabName))
            return;

        var bounds = new Rectangle(
            menu.xPositionOnScreen + 576,
            menu.yPositionOnScreen + IClickableMenu.tabYPositionRelativeToMenuY + 64,
            64,
            64
        );

        var button = new ClickableComponent(bounds, VanillaArcadeTabName, "Arcade Anywhere")
        {
            myID = 12348,
            downNeighborID = 0,
            leftNeighborID = 12347,
            tryDefaultIfNoDownNeighborExists = true,
            fullyImmutable = true
        };

        menu.tabs.Add(button);
        menu.allClickableComponents.Add(button);
    }

    internal static void DrawVanillaArcadeButton(GameMenu menu, SpriteBatch batch)
    {
        if (menu.invisible)
            return;

        var button = menu.tabs.Find(tab => tab.name == VanillaArcadeTabName);
        if (button is not null)
            SpriteText.drawString(batch, "A", button.bounds.X + 20, button.bounds.Y + 12);
    }

    internal static bool HandleVanillaArcadeClick(GameMenu menu, int x, int y, bool playSound)
    {
        if (menu.invisible)
            return false;

        var button = menu.tabs.Find(tab => tab.name == VanillaArcadeTabName);
        if (button is null || !button.containsPoint(x, y))
            return false;

        if (playSound)
            Game1.playSound("smallSelect");

        Game1.activeClickableMenu = new ArcadeLauncherPage(
            menu.xPositionOnScreen,
            menu.yPositionOnScreen,
            menu.width,
            menu.height,
            () => Instance?.LaunchJunimoKart(),
            () => Instance?.LaunchPrairieKing()
        );
        return true;
    }

    [HarmonyPatch(typeof(GameMenu), MethodType.Constructor, new Type[] { typeof(bool) })]
    private static class GameMenuConstructorPatch
    {
        private static void Postfix(GameMenu __instance) => AddVanillaArcadeButton(__instance);
    }

    [HarmonyPatch(typeof(GameMenu), nameof(GameMenu.draw))]
    private static class GameMenuDrawPatch
    {
        private static void Postfix(GameMenu __instance, SpriteBatch b) => DrawVanillaArcadeButton(__instance, b);
    }

    [HarmonyPatch(typeof(GameMenu), nameof(GameMenu.receiveLeftClick))]
    private static class GameMenuClickPatch
    {
        private static bool Prefix(GameMenu __instance, int x, int y, bool playSound = true)
        {
            return !HandleVanillaArcadeClick(__instance, x, y, playSound);
        }
    }
}
