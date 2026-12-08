using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.BellsAndWhistles;
using StardewValley.Menus;

namespace BentleyPlayz.ArcadeAnywhere;

internal sealed class ArcadeLauncherPage : IClickableMenu
{
    private readonly System.Action launch;
    private Rectangle buttonBounds;
    private bool hovering;

    public ArcadeLauncherPage(int x, int y, int width, int height, System.Action launch)
        : base(x, y, width, height)
    {
        this.launch = launch;
        this.RepositionButton();
    }

    private void RepositionButton()
    {
        int buttonWidth = System.Math.Min(440, System.Math.Max(220, this.width - 96));
        const int buttonHeight = 72;
        this.buttonBounds = new Rectangle(
            this.xPositionOnScreen + (this.width - buttonWidth) / 2,
            this.yPositionOnScreen + (this.height / 2) - (buttonHeight / 2),
            buttonWidth,
            buttonHeight
        );
    }

    public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds)
    {
        base.gameWindowSizeChanged(oldBounds, newBounds);
        this.RepositionButton();
    }

    public override void performHoverAction(int x, int y)
    {
        this.hovering = this.buttonBounds.Contains(x, y);
        base.performHoverAction(x, y);
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        if (this.buttonBounds.Contains(x, y))
        {
            if (playSound)
                Game1.playSound("smallSelect");
            this.launch();
            return;
        }

        base.receiveLeftClick(x, y, playSound);
    }

    public override void draw(SpriteBatch b)
    {
        IClickableMenu.drawTextureBox(b, this.xPositionOnScreen, this.yPositionOnScreen, this.width, this.height, Color.White);
        SpriteText.drawString(b, "ARCADE ANYWHERE", this.xPositionOnScreen + 48, this.yPositionOnScreen + 64);

        IClickableMenu.drawTextureBox(
            b,
            this.buttonBounds.X,
            this.buttonBounds.Y,
            this.buttonBounds.Width,
            this.buttonBounds.Height,
            this.hovering ? Color.Wheat : Color.White
        );
        SpriteText.drawString(b, "Play Junimo Kart", this.buttonBounds.X + 32, this.buttonBounds.Y + 24);
        drawMouse(b);
    }
}
