using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Minigames;

namespace BentleyPlayz.ArcadeAnywhere;

internal sealed class ModEntry : Mod
{
    private bool isPlayArcadeHovered;

    public override void Entry(IModHelper helper)
    {
        helper.Events.Display.RenderedActiveMenu += this.OnRenderedActiveMenu;
        helper.Events.Input.CursorMoved += this.OnCursorMoved;
        helper.Events.Input.ButtonPressed += this.OnButtonPressed;

        this.Monitor.Log(
            "Arcade Anywhere loaded. The Play Arcade button appears on the vanilla inventory menu.",
            LogLevel.Info
        );
    }

    private Rectangle GetPlayArcadeBounds(GameMenu menu)
    {
        int buttonWidth = System.Math.Min(260, System.Math.Max(190, menu.width / 5));
        int buttonHeight = 64;
        return new Rectangle(
            menu.xPositionOnScreen + menu.width - buttonWidth - 36,
            menu.yPositionOnScreen + menu.height - buttonHeight - 28,
            buttonWidth,
            buttonHeight
        );
    }

    private bool IsInventoryMenu(GameMenu menu)
    {
        // The first vanilla GameMenu tab is the inventory/player page.
        return menu.currentTab == 0;
    }

    private void OnRenderedActiveMenu(object? sender, RenderedActiveMenuEventArgs e)
    {
        if (Game1.activeClickableMenu is not GameMenu menu || !this.IsInventoryMenu(menu))
            return;

        Rectangle bounds = this.GetPlayArcadeBounds(menu);
        IClickableMenu.drawTextureBox(
            e.SpriteBatch,
            bounds.X,
            bounds.Y,
            bounds.Width,
            bounds.Height,
            this.isPlayArcadeHovered ? Color.Wheat : Color.White
        );
        SpriteText.drawString(
            e.SpriteBatch,
            "Play Arcade",
            bounds.X + 24,
            bounds.Y + 18
        );
        menu.drawMouse(e.SpriteBatch);
    }

    private void OnCursorMoved(object? sender, CursorMovedEventArgs e)
    {
        if (Game1.activeClickableMenu is not GameMenu menu || !this.IsInventoryMenu(menu))
        {
            this.isPlayArcadeHovered = false;
            return;
        }

        Point cursor = e.NewPosition.GetScaledScreenPixels().ToPoint();
        this.isPlayArcadeHovered = this.GetPlayArcadeBounds(menu).Contains(cursor);
    }

    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if ((e.Button != SButton.MouseLeft && e.Button != SButton.ControllerA)
            || Game1.activeClickableMenu is not GameMenu menu
            || !this.IsInventoryMenu(menu))
        {
            return;
        }

        Point cursor = e.Cursor.GetScaledScreenPixels().ToPoint();
        if (!this.GetPlayArcadeBounds(menu).Contains(cursor))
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

    private void LaunchArcadeGame(System.Func<IMinigame> createGame, string gameName)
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
        catch (System.Exception ex)
        {
            this.Monitor.Log($"Couldn't launch {gameName}: {ex}", LogLevel.Error);
        }
    }
}
