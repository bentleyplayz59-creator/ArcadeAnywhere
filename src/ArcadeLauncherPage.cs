using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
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

    private const int OuterMargin = 28;
    private const int ButtonGap = 22;
    private const int ButtonHeight = 92;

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
        int safeWidth = System.Math.Max(160, this.width - OuterMargin * 2);
        int buttonWidth = System.Math.Min(560, safeWidth);
        int left = this.xPositionOnScreen + (this.width - buttonWidth) / 2;

        int safeHeight = System.Math.Max(220, this.height - 180);
        int totalHeight = ButtonHeight * 2 + ButtonGap;
        int top = this.yPositionOnScreen + System.Math.Max(110, (this.height - totalHeight) / 2);

        if (top + totalHeight > this.yPositionOnScreen + this.height - 24)
            top = this.yPositionOnScreen + System.Math.Max(24, (safeHeight - totalHeight) / 2 + 72);

        this.junimoKartBounds = new Rectangle(left, top, buttonWidth, ButtonHeight);
        this.prairieKingBounds = new Rectangle(left, top + ButtonHeight + ButtonGap, buttonWidth, ButtonHeight);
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

    private void DrawFitLabel(SpriteBatch b, string label, Rectangle bounds, bool hovered)
    {
        IClickableMenu.drawTextureBox(
            b,
            bounds.X,
            bounds.Y,
            bounds.Width,
            bounds.Height,
            hovered ? Color.Wheat : Color.White
        );

        Vector2 measured = Game1.dialogueFont.MeasureString(label);
        float maxTextWidth = bounds.Width - 36;
        float scale = System.Math.Min(1f, maxTextWidth / measured.X);
        Vector2 scaledSize = measured * scale;
        Vector2 position = new Vector2(
            bounds.Center.X - scaledSize.X / 2f,
            bounds.Center.Y - scaledSize.Y / 2f
        );

        b.DrawString(
            Game1.dialogueFont,
            label,
            position,
            Game1.textColor,
            0f,
            Vector2.Zero,
            scale,
            SpriteEffects.None,
            1f
        );
    }

    public override void draw(SpriteBatch b)
    {
        IClickableMenu.drawTextureBox(
            b,
            this.xPositionOnScreen,
            this.yPositionOnScreen,
            this.width,
            this.height,
            Color.White
        );

        string title = "PLAY ARCADE";
        Vector2 titleSize = Game1.dialogueFont.MeasureString(title);
        b.DrawString(
            Game1.dialogueFont,
            title,
            new Vector2(
                this.xPositionOnScreen + (this.width - titleSize.X) / 2f,
                this.yPositionOnScreen + 28
            ),
            Game1.textColor
        );

        string subtitle = "Choose a game";
        Vector2 subtitleSize = Game1.smallFont.MeasureString(subtitle);
        b.DrawString(
            Game1.smallFont,
            subtitle,
            new Vector2(
                this.xPositionOnScreen + (this.width - subtitleSize.X) / 2f,
                this.yPositionOnScreen + 70
            ),
            Game1.textColor
        );

        this.DrawFitLabel(b, "Junimo Kart", this.junimoKartBounds, this.hoveringJunimoKart);
        this.DrawFitLabel(
            b,
            "Journey of the Prairie King",
            this.prairieKingBounds,
            this.hoveringPrairieKing
        );

        base.draw(b);
        this.drawMouse(b);
    }
}
