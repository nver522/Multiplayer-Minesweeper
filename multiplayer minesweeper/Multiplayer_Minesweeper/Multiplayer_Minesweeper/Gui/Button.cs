using Raylib_cs;
using System.Numerics;

namespace Multiplayer_Minesweeper
{
    public class Button
    {
        public string text;
        private int fontSize;
        private Color color;
        private Color hoverColor;
        private int windowWidth;
        private int windowHeight;
        public Rectangle buttonRect;
        public bool hidden;

        private readonly Color defaultColor = Color.DarkGray;
        private readonly Color defaultHoverColor = new Color(100, 100, 100, 255); // lighter than the dark gray
        public Button(int x, int y, int width, int height, string text, int fontSize, Color? color = null, Color? hoverColor = null)
        {
            this.text = text;
            this.fontSize = fontSize;
            this.windowWidth = Game.WINDOW_WIDTH;
            this.windowHeight = Game.WINDOW_HEIGHT;

            if (color == null)
            {
                this.color = defaultColor;
            }
            else
            {
                this.color = (Color)color;
            }

            if (hoverColor == null)
            {
                this.hoverColor = defaultHoverColor;
            }
            else
            {
                this.hoverColor = (Color)hoverColor;
            }

            buttonRect = new Rectangle(x, y, width, height);
            hidden = false;
        }

        public void Draw()
        {
            if (hidden) return;

            CheckIfResize();

            if (HoveringOverButton())
            {
                Raylib.DrawRectangleRounded(buttonRect, 0.5f, 1, hoverColor);
            }
            else
            {
                Raylib.DrawRectangleRounded(buttonRect, 0.5f, 1, color);
            }

            Raylib.DrawText(
                text,
                (int)(buttonRect.X + (buttonRect.Width / 2)) - (Raylib.MeasureText(text, fontSize) / 2), // x pos
                (int)(buttonRect.Y + (buttonRect.Height) / 2) - fontSize / 2,                            // y pos
                fontSize,
                Color.Black);
        }

        public bool HoveringOverButton()
        {
            if (hidden) return false;

            Vector2 mousePos = Raylib.GetMousePosition();

            if (mousePos.X >= buttonRect.X && mousePos.X <= buttonRect.X + buttonRect.Width &&
                mousePos.Y >= buttonRect.Y && mousePos.Y <= buttonRect.Y + buttonRect.Height)
            {
                return true;
            }

            return false;
        }

        public bool IsClicked()
        {
            if (hidden) return false;

            if (Raylib.IsMouseButtonReleased(MouseButton.Left) && HoveringOverButton())
            {
                return true;
            }

            return false;
        }

        public void Hide()
        {
            hidden = true;
        }

        public void Show()
        {
            hidden = false;
        }

        private void CheckIfResize()
        {
            int tempWidth = Raylib.GetScreenWidth();
            int tempHeight = Raylib.GetScreenHeight();

            if (windowWidth != tempWidth)
            {
                buttonRect.Width = (int)(buttonRect.Width * (tempWidth / (double)windowWidth));
                buttonRect.X = (int)((buttonRect.X * tempWidth) / (double)windowWidth);
                fontSize = (int)((fontSize * tempWidth) / (double)windowWidth);
                windowWidth = tempWidth;
            }
            if (windowHeight != tempHeight)
            {
                buttonRect.Height = (int)(buttonRect.Height * (tempHeight / (double)windowHeight));
                buttonRect.Y = (int)((buttonRect.Y * tempHeight) / (double)windowHeight);
                windowHeight = tempHeight;
            }

            fontSize = fontSize * tempWidth / windowWidth;
        }
    }
}