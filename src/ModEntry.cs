using System;
using System.Collections.Generic;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Minigames;

namespace BentleyPlayz.ArcadeAnywhere;

internal sealed class ModEntry : Mod
{
    private readonly HashSet<OptionsPage> injectedPages = new();

    public override void Entry(IModHelper helper)
    {
        helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
        this.Monitor.Log("Arcade Anywhere loaded. Open the in-game Options page to launch Junimo Kart.", LogLevel.Info);
    }

    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        if (!Context.IsWorldReady)
            return;

        // The vanilla Options page is created dynamically, so inject once per page instance.
        if (Game1.activeClickableMenu is not GameMenu gameMenu
            || gameMenu.GetCurrentPage() is not OptionsPage page)
        {
            return;
        }

        if (!this.injectedPages.Add(page))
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
            // Construct first so a constructor error leaves the Options page intact.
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
