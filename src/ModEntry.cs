using System;
using System.Collections.Generic;
using Leclair.Stardew.BetterGameMenu;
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

    private readonly HashSet<OptionsPage> injectedVanillaPages = new();
    private IBetterGameMenuApi? betterGameMenuApi;
    private bool betterGameMenuTabRegistered;

    public override void Entry(IModHelper helper)
    {
        helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
        helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
        this.Monitor.Log("Arcade Anywhere loaded. Its launcher will be added to the active game-menu system.", LogLevel.Info);
    }

    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        if (!this.Helper.ModRegistry.IsLoaded(BetterGameMenuId))
        {
            this.Monitor.Log("Better Game Menu isn't loaded; using the vanilla Options page.", LogLevel.Info);
            return;
        }

        try
        {
            this.betterGameMenuApi = this.Helper.ModRegistry.GetApi<IBetterGameMenuApi>(BetterGameMenuId);
            if (this.betterGameMenuApi is null)
            {
                this.Monitor.Log("Better Game Menu is loaded, but its API isn't available. Falling back to the vanilla Options page.", LogLevel.Warn);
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
                getPageInstance: menu => new ArcadeLauncherPage(
                    menu.xPositionOnScreen,
                    menu.yPositionOnScreen,
                    menu.width,
                    menu.height,
                    this.LaunchJunimoKart
                )
            );

            this.betterGameMenuTabRegistered = true;
            this.Monitor.Log("Registered the Arcade Anywhere tab with Better Game Menu. The vanilla launcher will remain disabled to prevent duplicates.", LogLevel.Info);
        }
        catch (Exception ex)
        {
            this.betterGameMenuApi = null;
            this.betterGameMenuTabRegistered = false;
            this.Monitor.Log($"Couldn't register with Better Game Menu; using the vanilla Options page instead. {ex}", LogLevel.Warn);
        }
    }

    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        if (!Context.IsWorldReady || this.betterGameMenuTabRegistered)
            return;

        if (Game1.activeClickableMenu is not GameMenu gameMenu
            || gameMenu.GetCurrentPage() is not OptionsPage page)
            return;

        if (!this.injectedVanillaPages.Add(page))
            return;

        page.options.Add(new OptionsButton("Play Junimo Kart", this.LaunchJunimoKart));
        this.Monitor.Log("Added the Junimo Kart launcher to the vanilla Options page.", LogLevel.Trace);
    }

    private void LaunchJunimoKart()
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save before launching Junimo Kart.", LogLevel.Warn);
            return;
        }

        if (Game1.currentMinigame is not null || Game1.CurrentEvent is not null)
        {
            this.Monitor.Log("Junimo Kart can't be launched while another minigame or event is active.", LogLevel.Warn);
            return;
        }

        try
        {
            MineCart game = new(5, 4);
            Game1.activeClickableMenu = null;
            Game1.currentMinigame = game;
            this.Monitor.Log("Launching vanilla Junimo Kart in Progress mode.", LogLevel.Info);
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"Couldn't launch Junimo Kart: {ex}", LogLevel.Error);
        }
    }
}
