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
    private ClickableTextureComponent? playArcadeButton;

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

        int x = organizeButton?.bounds.X
            ?? (inventoryPage.xPositionOnScreen + inventoryPage.width - 80);
        int y = organizeButton is not null
            ? organizeButton.bounds.Y + organizeButton.bounds.Height + 16
            : inventoryPage.yPositionOnScreen + 100;

        this.playArcadeButton = new ClickableTextureComponent(
            name: "PlayArcade",
            bounds: new Rectangle(x, y, 64, 64),
            label: null,
            hoverText: "Play Arcade",
            texture: Game1.mouseCursors,
            sourceRect: new Rectangle(162, 440, 16, 16),
            scale: 4f
        )
        {
            myID = PlayArcadeButtonId,
            upNeighborID = organizeButton?.myID ?? ClickableComponent.SNAP_AUTOMATIC,
            downNeighborID = trashCan?.myID ?? ClickableComponent.SNAP_AUTOMATIC,
            leftNeighborID = ClickableComponent.SNAP_AUTOMATIC,
            rightNeighborID = ClickableComponent.SNAP_AUTOMATIC
        };

        inventoryPage.allClickableComponents?.Add(this.playArcadeButton);
    }

    private void OnRenderedActiveMenu(object? sender, RenderedActiveMenuEventArgs e)
    {
        if (this.playArcadeButton is null
            || Game1.activeClickableMenu is not GameMenu gameMenu
            || gameMenu.GetCurrentPage() is not InventoryPage)
        {
            return;
        }

        this.playArcadeButton.draw(e.SpriteBatch);

        if (this.playArcadeButton.containsPoint(Game1.getMouseX(true), Game1.getMouseY(true)))
        {
            IClickableMenu.drawHoverText(e.SpriteBatch, this.playArcadeButton.hoverText, Game1.smallFont);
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
