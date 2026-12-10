using System.Linq;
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
    private const int PlayArcadeButtonId = 987654;
    private ClickableComponent? playArcadeButton;

    public override void Entry(IModHelper helper)
    {
        helper.Events.Display.MenuChanged += this.OnMenuChanged;
        helper.Events.Display.RenderedActiveMenu += this.OnRenderedActiveMenu;
        helper.Events.Input.ButtonPressed += this.OnButtonPressed;

        this.Monitor.Log(
            "Arcade Anywhere loaded. Play Arcade is injected into the vanilla inventory page without Harmony.",
            LogLevel.Info
        );
    }

    private void OnMenuChanged(object? sender, MenuChangedEventArgs e)
    {
        this.playArcadeButton = null;

        if (e.NewMenu is not GameMenu gameMenu)
            return;

        InventoryPage? inventoryPage = gameMenu.pages.OfType<InventoryPage>().FirstOrDefault();
        if (inventoryPage is null)
            return;

        ClickableComponent? organizeButton = inventoryPage.organizeButton;
        ClickableComponent? trashCan = inventoryPage.trashCan;

        // Keep the arcade control away from the organize icon. Anchor it beside the
        // lower inventory controls instead of reusing the organize button's position.
        int buttonWidth = 132;
        int buttonHeight = 64;
        int x = trashCan is not null
            ? trashCan.bounds.X - buttonWidth - 18
            : inventoryPage.xPositionOnScreen + inventoryPage.width - buttonWidth - 24;
        int y = trashCan?.bounds.Y
            ?? inventoryPage.yPositionOnScreen + inventoryPage.height - buttonHeight - 24;

        this.playArcadeButton = new ClickableComponent(
            new Rectangle(x, y, buttonWidth, buttonHeight),
            "PlayArcade"
        )
        {
            myID = PlayArcadeButtonId,
            upNeighborID = organizeButton?.myID ?? ClickableComponent.SNAP_AUTOMATIC,
            downNeighborID = trashCan?.myID ?? ClickableComponent.SNAP_AUTOMATIC,
            leftNeighborID = ClickableComponent.SNAP_AUTOMATIC,
            rightNeighborID = trashCan?.myID ?? ClickableComponent.SNAP_AUTOMATIC
        };

        inventoryPage.allClickableComponents?.Add(this.playArcadeButton);
        this.Monitor.Log(
            $"Injected Play Arcade button at {x},{y} ({buttonWidth}x{buttonHeight}).",
            LogLevel.Trace
        );
    }

    private void OnRenderedActiveMenu(object? sender, RenderedActiveMenuEventArgs e)
    {
        if (this.playArcadeButton is null
            || Game1.activeClickableMenu is not GameMenu gameMenu
            || gameMenu.GetCurrentPage() is not InventoryPage)
        {
            return;
        }

        Rectangle bounds = this.playArcadeButton.bounds;
        IClickableMenu.drawTextureBox(
            e.SpriteBatch,
            bounds.X,
            bounds.Y,
            bounds.Width,
            bounds.Height,
            Color.White
        );

        // A custom arcade label replaces the reused organize-items sprite entirely.
        e.SpriteBatch.Draw(
            Game1.staminaRect,
            new Rectangle(bounds.X + 8, bounds.Y + 8, bounds.Width - 16, bounds.Height - 16),
            new Color(73, 42, 112)
        );

        string label = "ARCADE";
        Vector2 labelSize = Game1.smallFont.MeasureString(label);
        float labelScale = System.Math.Min(1.0f, (bounds.Width - 20) / labelSize.X);
        Vector2 labelPosition = new Vector2(
            bounds.Center.X - (labelSize.X * labelScale / 2f),
            bounds.Center.Y - (labelSize.Y * labelScale / 2f)
        );
        e.SpriteBatch.DrawString(
            Game1.smallFont,
            label,
            labelPosition,
            Color.White,
            0f,
            Vector2.Zero,
            labelScale,
            SpriteEffects.None,
            1f
        );

        if (bounds.Contains(Game1.getMouseX(true), Game1.getMouseY(true)))
        {
            IClickableMenu.drawHoverText(e.SpriteBatch, "Play Arcade", Game1.smallFont);
        }

        gameMenu.drawMouse(e.SpriteBatch);
    }

    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (this.playArcadeButton is null
            || (e.Button != SButton.MouseLeft && e.Button != SButton.ControllerA)
            || Game1.activeClickableMenu is not GameMenu gameMenu
            || gameMenu.GetCurrentPage() is not InventoryPage)
        {
            return;
        }

        Vector2 cursor = e.Cursor.GetScaledScreenPixels();
        if (!this.playArcadeButton.containsPoint((int)cursor.X, (int)cursor.Y))
            return;

        this.Helper.Input.Suppress(e.Button);
        Game1.playSound("bigSelect");

        this.playArcadeButton = null;
        Game1.activeClickableMenu = new ArcadeLauncherPage(
            gameMenu.xPositionOnScreen,
            gameMenu.yPositionOnScreen,
            gameMenu.width,
            gameMenu.height,
            this.LaunchJunimoKart,
            this.LaunchPrairieKing
        );
    }

    private void LaunchJunimoKart()
    {
        this.LaunchArcadeGame(() => new MineCart(0, MineCart.progressMode), "Junimo Kart");
    }

    private void LaunchPrairieKing()
    {
        this.LaunchArcadeGame(() => new AbigailGame(), "Journey of the Prairie King");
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
