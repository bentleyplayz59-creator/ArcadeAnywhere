using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.BellsAndWhistles;
using StardewValley.Menus;

namespace BentleyPlayz.ArcadeAnywhere;

internal sealed class ArcadeLauncherPage : IClickableMenu
{
    private readonly System.Action launchJunimoKart;
    private readonly System.Action launchPrairieKing;
    private Rectangle junimoKartBounds;
    private Rectangle prairieKingBounds;
    private bool hoveringJunimoKart;
    private bool hoveringPrairieKing;

    public ArcadeLauncherPage(
        int x,
        int y,
        int width,
        int height,
        System.Action launchJunimoKart,
        System.Action launchPrairieKing
    ) : base(x, y, width, height, true)
    {
        this.launchJunimoKart = launchJunimoKart;
        this.launchPrairieKing = launchPrairieKing;
        this.RepositionButtons();
    }

    private void RepositionButtons()
    {
        int buttonWidth = System.Math.Min(520, System.Math.Max(220, this.width - 80));
        const int buttonHeight = 84;
        int left = this.xPositionOnScreen + (this.width - buttonWidth) / 2;
        int centerY = this.yPositionOnScreen + this.height / 2;
        int totalHeight = buttonHeight * 2 + 28;
        int top = centerY - totalHeight / 2;

        this.junimoKartBounds = new Rectangle(left, top, buttonWidth, buttonHeight);
        this.prairieKingBounds = new Rectangle(left, top + buttonHeight + 28, buttonWidth, buttonHeight);
    }

    public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds)
    {
        base.gameWindowSizeChanged(oldBounds, newBounds);
        this.RepositionButtons();
    }

    public override void performHoverAction(int x, int y)
    {
        this.hoveringJunimoKart = this.junimoKartBounds.Contains(x, y);
        this.hoveringPrairieKing = this.prairieKingBounds.Contains(x, y);
        base.performHoverAction(x, y);
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        if (this.junimoKartBounds.Contains(x, y))
        {
            if (playSound)
                Game1.playSound("smallSelect");
            this.launchJunimoKart();
            return;
        }

        if (this.prairieKingBounds.Contains(x, y))
        {
            if (playSound)
                Game1.playSound("smallSelect");
            this.launchPrairieKing();
            return;
        }

        base.receiveLeftClick(x, y, playSound);
    }

    public override void draw(SpriteBatch b)
    {
        IClickableMenu.drawTextureBox(b, this.xPositionOnScreen, this.yPositionOnScreen, this.width, this.height, Color.White);
        SpriteText.drawString(b, "PLAY ARCADE", this.xPositionOnScreen + 48, this.yPositionOnScreen + 48);
        SpriteText.drawString(b, "Choose a game", this.xPositionOnScreen + 48, this.yPositionOnScreen + 92);

        IClickableMenu.drawTextureBox(
            b,
            this.junimoKartBounds.X,
            this.junimoKartBounds.Y,
            this.junimoKartBounds.Width,
            this.junimoKartBounds.Height,
            this.hoveringJunimoKart ? Color.Wheat : Color.White
        );
        SpriteText.drawString(b, "Junimo Kart", this.junimoKartBounds.X + 32, this.junimoKartBounds.Y + 30);

        IClickableMenu.drawTextureBox(
            b,
            this.prairieKingBounds.X,
            this.prairieKingBounds.Y,
            this.prairieKingBounds.Width,
            this.prairieKingBounds.Height,
            this.hoveringPrairieKing ? Color.Wheat : Color.White
        );
        SpriteText.drawString(
            b,
            "Journey of the Prairie King",
            this.prairieKingBounds.X + 32,
            this.prairieKingBounds.Y + 30
        );

        base.draw(b);
        this.drawMouse(b);
    }
}
