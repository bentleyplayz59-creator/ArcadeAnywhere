using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.BellsAndWhistles;
using StardewValley.Menus;

namespace BentleyPlayz.ArcadeAnywhere;

internal sealed class VanillaArcadeGameMenu : GameMenu
{
    private readonly System.Action launchJunimoKart;
    private readonly System.Action launchPrairieKing;
    private Rectangle arcadeButtonBounds;

    public VanillaArcadeGameMenu(
        int startingTab,
        System.Action launchJunimoKart,
        System.Action launchPrairieKing
    )
        : base(startingTab, -1, false)
    {
        this.launchJunimoKart = launchJunimoKart;
        this.launchPrairieKing = launchPrairieKing;
        this.UpdateArcadeButtonBounds();
    }

    private void UpdateArcadeButtonBounds()
    {
        this.arcadeButtonBounds = new Rectangle(
            this.xPositionOnScreen + 576,
            this.yPositionOnScreen + IClickableMenu.tabYPositionRelativeToMenuY + 64,
            64,
            64
        );
    }

    public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds)
    {
        base.gameWindowSizeChanged(oldBounds, newBounds);
        this.UpdateArcadeButtonBounds();
    }

    public override void performHoverAction(int x, int y)
    {
        base.performHoverAction(x, y);
        if (!this.invisible && this.arcadeButtonBounds.Contains(x, y))
            this.hoverText = "Arcade Anywhere";
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        if (!this.invisible && this.arcadeButtonBounds.Contains(x, y))
        {
            if (playSound)
                Game1.playSound("smallSelect");

            Game1.activeClickableMenu = new ArcadeLauncherPage(
                this.xPositionOnScreen,
                this.yPositionOnScreen,
                this.width,
                this.height,
                this.launchJunimoKart,
                this.launchPrairieKing
            );
            return;
        }

        base.receiveLeftClick(x, y, playSound);
    }

    public override void draw(SpriteBatch b)
    {
        base.draw(b);

        if (this.invisible)
            return;

        IClickableMenu.drawTextureBox(
            b,
            this.arcadeButtonBounds.X,
            this.arcadeButtonBounds.Y,
            this.arcadeButtonBounds.Width,
            this.arcadeButtonBounds.Height,
            Color.White
        );
        SpriteText.drawString(
            b,
            "A",
            this.arcadeButtonBounds.X + 20,
            this.arcadeButtonBounds.Y + 12
        );
    }
}
