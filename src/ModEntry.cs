using System;
using Leclair.Stardew.BetterGameMenu;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Minigames;

namespace BentleyPlayz.ArcadeAnywhere;

internal sealed class ModEntry : Mod
{
    private const string BetterGameMenuId = "leclair.bettergamemenu";
    private const string ArcadeTabId = "BentleyPlayz.ArcadeAnywhere";
    private IBetterGameMenuApi? betterGameMenuApi;

    public override void Entry(IModHelper helper)
    {
        helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
        helper.Events.GameLoop.UpdateTicked += (_, _) => this.InjectVanillaMenu();

        this.Monitor.Log(
            "Arcade Anywhere loaded. It will register with Better Game Menu when available and use the vanilla pause menu otherwise.",
            LogLevel.Info
        );
    }

    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        this.betterGameMenuApi = this.Helper.ModRegistry.GetApi<IBetterGameMenuApi>(BetterGameMenuId);
        if (this.betterGameMenuApi is null)
        {
            this.Monitor.Log("Better Game Menu was not detected. Arcade Anywhere will use the vanilla pause-menu integration.", LogLevel.Info);
            return;
        }

        this.betterGameMenuApi.RegisterTab(
            ArcadeTabId,
            170,
            () => "Arcade Anywhere",
            () => (
                (batch, bounds) => StardewValley.BellsAndWhistles.SpriteText.drawString(
                    batch,
                    "A",
                    bounds.X + 16,
                    bounds.Y + 12
                ),
                true
            ),
            100,
            container => new ArcadeLauncherPage(
                container.xPositionOnScreen,
                container.yPositionOnScreen,
                container.width,
                container.height,
                this.LaunchJunimoKart,
                this.LaunchPrairieKing
            )
        );

        this.Monitor.Log("Registered the Arcade Anywhere tab with Better Game Menu.", LogLevel.Info);
    }

    private void InjectVanillaMenu()
    {
        if (this.betterGameMenuApi is not null)
            return;

        if (Game1.activeClickableMenu is not GameMenu menu || menu.GetType() != typeof(GameMenu))
            return;

        Game1.activeClickableMenu = new VanillaArcadeGameMenu(
            menu.currentTab,
            this.LaunchJunimoKart,
            this.LaunchPrairieKing
        );
        this.Monitor.Log("Added Arcade Anywhere to the vanilla pause menu.", LogLevel.Trace);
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
}
