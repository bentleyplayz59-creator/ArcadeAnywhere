using System;
using Leclair.Stardew.BetterGameMenu;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Minigames;
using StardewValley.BellsAndWhistles;

namespace BentleyPlayz.ArcadeAnywhere;

internal sealed class ModEntry : Mod
{
    private const string BetterGameMenuId = "leclair.bettergamemenu";
    private const string ArcadeTabId = "BentleyPlayz.ArcadeAnywhere";
    private IBetterGameMenuApi? betterGameMenuApi;
    private bool isArcadeButtonHovered;

    public override void Entry(IModHelper helper)
    {
        helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
        helper.Events.Display.RenderedActiveMenu += this.OnRenderedActiveMenu;
        helper.Events.Input.CursorMoved += this.OnCursorMoved;
        helper.Events.Input.ButtonPressed += this.OnButtonPressed;

        this.Monitor.Log(
            "Arcade Anywhere loaded. It will register with Better Game Menu when available and use an event-drawn button in the vanilla pause menu otherwise.",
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
                (batch, bounds) => SpriteText.drawString(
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

    private Rectangle GetArcadeButtonBounds(GameMenu menu)
    {
        return new Rectangle(
            menu.xPositionOnScreen + menu.width - 64,
            menu.yPositionOnScreen + IClickableMenu.tabYPositionRelativeToMenuY + 64,
            64,
            64
        );
    }

    private void OnRenderedActiveMenu(object? sender, RenderedActiveMenuEventArgs e)
    {
        if (this.betterGameMenuApi is not null || Game1.activeClickableMenu is not GameMenu menu)
            return;

        Rectangle bounds = this.GetArcadeButtonBounds(menu);
        IClickableMenu.drawTextureBox(
            e.SpriteBatch,
            bounds.X,
            bounds.Y,
            bounds.Width,
            bounds.Height,
            this.isArcadeButtonHovered ? Color.Wheat : Color.White
        );
        SpriteText.drawString(e.SpriteBatch, "A", bounds.X + 20, bounds.Y + 12);

        if (this.isArcadeButtonHovered)
        {
            Rectangle tooltip = new Rectangle(bounds.X - 58, bounds.Bottom + 4, 180, 48);
            IClickableMenu.drawTextureBox(
                e.SpriteBatch,
                tooltip.X,
                tooltip.Y,
                tooltip.Width,
                tooltip.Height,
                Color.White
            );
            SpriteText.drawString(e.SpriteBatch, "Arcade Anywhere", tooltip.X + 10, tooltip.Y + 10);
        }

        menu.drawMouse(e.SpriteBatch);
    }

    private void OnCursorMoved(object? sender, CursorMovedEventArgs e)
    {
        if (this.betterGameMenuApi is not null || Game1.activeClickableMenu is not GameMenu menu)
        {
            this.isArcadeButtonHovered = false;
            return;
        }

        Point cursor = e.NewPosition.GetScaledScreenPixels().ToPoint();
        this.isArcadeButtonHovered = this.GetArcadeButtonBounds(menu).Contains(cursor);
    }

    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (this.betterGameMenuApi is not null
            || (e.Button != SButton.MouseLeft && e.Button != SButton.ControllerA)
            || Game1.activeClickableMenu is not GameMenu menu)
        {
            return;
        }

        Point cursor = e.Cursor.GetScaledScreenPixels().ToPoint();
        if (!this.GetArcadeButtonBounds(menu).Contains(cursor))
            return;

        this.Helper.Input.Suppress(e.Button);
        Game1.playSound("smallSelect");
        Game1.activeClickableMenu = new ArcadeLauncherPage(
            menu.xPositionOnScreen,
            menu.yPositionOnScreen,
            menu.width,
            menu.height,
            this.LaunchJunimoKart,
            this.LaunchPrairieKing
        );
    }

    private void LaunchJunimoKart()
    {
        this.LaunchArcadeGame(
            () => new MineCart(0, MineCart.progressMode),
            "Junimo Kart"
        );
    }

    private void LaunchPrairieKing()
    {
        this.LaunchArcadeGame(
            () => new AbigailGame(),
            "Journey of the Prairie King"
        );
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
            IMinigame minigame = createGame();
            Game1.exitActiveMenu();
            Game1.currentMinigame = minigame;
            this.Monitor.Log($"Launching vanilla {gameName}.", LogLevel.Info);
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"Couldn't launch {gameName}: {ex}", LogLevel.Error);
        }
    }
}
