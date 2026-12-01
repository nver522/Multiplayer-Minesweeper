using Raylib_cs;
using System.Numerics;

namespace Multiplayer_Minesweeper
{
    public class Label
    {
        public Vector2 position;
        public string text;
        private int fontSize;
        private Color color;
        private int windowWidth;
        private int windowHeight;
        private bool centered;
        public bool hidden;
        private bool autoScale;

        private readonly Color defaultColor = Color.DarkGray;
        public Label(int x, int y, string text, int fontSize, Color? color = null, bool centered = false, bool hidden = false, bool autoScale = true)
        {
            position = new Vector2(x, y);
            this.text = text;
            this.fontSize = fontSize;
            this.windowWidth = Game.WINDOW_WIDTH;
            this.windowHeight = Game.WINDOW_HEIGHT;
            this.centered = centered;
            this.hidden = hidden;
            this.autoScale = autoScale;

            if (color == null)
            {
                this.color = defaultColor;
            }
            else
            {
                this.color = (Color)color;
            }
        }

        public void Draw()
        {
            if (hidden)
                return;

            if (centered)
            {
                Raylib.DrawText(
                    text,
                    (int)position.X - (int)(Raylib.MeasureText(text, fontSize) / 2),
                    (int)position.Y,
                    fontSize,
                    color);
            }
            else
            {
                Raylib.DrawText(
                    text,
                    (int)position.X,
                    (int)position.Y,
                    fontSize,
                    color);
            }
        }

        public void Update()
        {
            CheckIfResize();
        }

        public void CheckIfResize()
        {
            if (!autoScale)
                return;

            int tempWidth = Raylib.GetScreenWidth();
            int tempHeight = Raylib.GetScreenHeight();

            if (windowWidth != tempWidth)
            {
                position.X = (int)((position.X * tempWidth) / (double)windowWidth);
                fontSize = (int)((fontSize * tempWidth) / (double)windowWidth);
                windowWidth = tempWidth;
            }
            if (windowHeight != tempHeight)
            {
                position.Y = (int)((position.Y * tempHeight) / (double)windowHeight);
                windowHeight = tempHeight;
            }

            fontSize = fontSize * tempWidth / windowWidth;
        }

        public void Hide()
        {
            this.hidden = true;
        }

        public void Show()
        {
            this.hidden = false;
        }
    }
}
