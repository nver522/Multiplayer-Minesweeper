using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Multiplayer_Minesweeper.Gui
{
    public class Textbox
    {
        public string text;
        private int fontSize;
        private Color color;
        private Color outlineColor;
        private Color clickedColor;
        private byte[]? allowedCharacters;
        private string blockedFirstCharacter;

        private int windowWidth;
        private int windowHeight;
        public Rectangle textboxRect;
        private int maxLength;
        private bool clickedOn;
        public bool hidden;

        private bool typingIndicator; // the blinking thing in the textbox to indicate you are typing
        private float timeCount; // to time the typing indicator to make it switch between on and off every half second

        private readonly Color defaultColor = Color.DarkGray; // (80, 80, 80)
        private readonly Color defaultOutlineColor = Color.Black; // new Color(60, 60, 60, 255);
        private readonly Color defaultClickedColor = new Color(100, 100, 100, 255); // lighter than the dark gray
        public Textbox(int x, int y, int width, int maxLength = 99, Color? color = null, Color? outlineColor = null, Color? clickedColor = null, char[]? allowedCharacters = null, string blockedFirstCharacter = "")
        {
            this.text = "";
            this.fontSize = 35;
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

            if (outlineColor == null)
            {
                this.outlineColor = defaultOutlineColor;
            }

            if (clickedColor == null)
            {
                this.clickedColor = defaultClickedColor;
            }
            else
            {
                this.clickedColor = (Color)clickedColor;
            }

            if (allowedCharacters != null)
            {
                this.allowedCharacters = Encoding.ASCII.GetBytes(allowedCharacters);
            }

            this.maxLength = maxLength;
            this.blockedFirstCharacter = blockedFirstCharacter;

            textboxRect = new Rectangle(x, y, width, 40); // height is always 40
            clickedOn = false;
            typingIndicator = false;
            timeCount = 0;
            hidden = false;
        }

        public void Draw()
        {
            if (hidden) return;

            CheckIfResize();

            if (clickedOn)
            {
                Raylib.DrawRectangle(
                    (int)textboxRect.X,
                    (int)textboxRect.Y,
                    (int)textboxRect.Width,
                    (int)textboxRect.Height,
                    clickedColor);
            }
            else
            {
                Raylib.DrawRectangle(
                    (int)textboxRect.X,
                    (int)textboxRect.Y,
                    (int)textboxRect.Width,
                    (int)textboxRect.Height,
                    color);
            }

            Raylib.DrawRectangleLines(
                    (int)textboxRect.X,
                    (int)textboxRect.Y,
                    (int)textboxRect.Width,
                    (int)textboxRect.Height,
                    outlineColor);

            Raylib.DrawText(
                text,
                (int)textboxRect.X + 5,   // x pos
                (int)textboxRect.Y + 5,       // y pos
                fontSize,
                Color.Black);

            if (clickedOn && typingIndicator)
            {
                Raylib.DrawLine(
                    (int)textboxRect.X + Raylib.MeasureText(text, fontSize) + 10,
                    (int)textboxRect.Y + 5,
                    (int)textboxRect.X + Raylib.MeasureText(text, fontSize) + 10,
                    (int)(textboxRect.Y + textboxRect.Height - 5),
                    Color.Black);
            }
        }

        public void Update()
        {
            if (hidden)
            {
                if (clickedOn) clickedOn = false;
                if (typingIndicator) typingIndicator = false;
            }

            HandleInput();

            UpdateClickedOn();
            UpdateTypingIndicator();
            // check for input
        }

        private void HandleInput() // make it so when backspace is pressed the last key is removed
        {
            if (!clickedOn) // if the textbox isn't clicked on, input won't go into textbox
                return;

            byte[] key = new byte[1]{ (byte)Raylib.GetCharPressed() };
            string keyStr;

            if ((bool)Raylib.IsKeyPressed(KeyboardKey.Backspace) && text.Length != 0)
            {
                text = text.Substring(0, text.Length - 1); // take off last letter of text
            }

            while (key[0] != 0)
            {
                if (allowedCharacters != null && KeyIsAllowed(key[0]))
                {
                    keyStr = Encoding.ASCII.GetString(key);

                    if (text.Length == 0 && keyStr == blockedFirstCharacter) // don't allow character if if it first letter and it is blocked
                        break;

                    if (Raylib.MeasureText(text + Encoding.ASCII.GetString(key), fontSize) <= (int)textboxRect.X + Raylib.MeasureText(text, fontSize) + 5 &&
                        text.Length + 1 <= maxLength)                               // check if text width will keep indicator inside textbox and checks if the new text length is less than or equal to the max character length
                        text += Encoding.ASCII.GetString(key);
                }

                key[0] = (byte)Raylib.GetCharPressed();
            }
        }

        private void UpdateClickedOn()
        {
            if (Raylib.IsMouseButtonReleased(MouseButton.Left) && MouseOverTextbox())
            {
                clickedOn = true;
                typingIndicator = true;
            }
            else if (Raylib.IsMouseButtonReleased(MouseButton.Left) && !MouseOverTextbox())
            {
                clickedOn = false;
                typingIndicator = false;
            }
        }

        private void UpdateTypingIndicator()
        {
            if (clickedOn)
            {
                timeCount += Raylib.GetFrameTime();
                if (timeCount >= 0.5)
                {
                    if (typingIndicator) typingIndicator = false; // switch typing indicator every half second
                    else typingIndicator = true;
                    timeCount = 0;
                }
            }
            else
            {
                typingIndicator = false;
            }
        }

        public bool MouseOverTextbox()
        {
            if (hidden) return false;

            Vector2 mousePos = Raylib.GetMousePosition();

            if (mousePos.X >= textboxRect.X && mousePos.X <= textboxRect.X + textboxRect.Width &&
                mousePos.Y >= textboxRect.Y && mousePos.Y <= textboxRect.Y + textboxRect.Height)
            {
                return true;
            }

            return false;
        }

        private bool KeyIsAllowed(byte key)
        {
            if (allowedCharacters == null)
                return true;

            foreach (byte b in allowedCharacters)
            {
                if (key == b) return true;
            }

            return false;
        }

        private void CheckIfResize()
        {
            int tempWidth = Raylib.GetScreenWidth();
            int tempHeight = Raylib.GetScreenHeight();

            if (windowWidth != tempWidth)
            {
                // textboxRect.Width = (int)(textboxRect.Width * (tempWidth / (double)windowWidth));
                textboxRect.X = (int)((textboxRect.X * tempWidth) / (double)windowWidth);
                // fontSize = (int)((fontSize * tempWidth) / (double)windowWidth);
                windowWidth = tempWidth;
            }
            if (windowHeight != tempHeight)
            {
                // textboxRect.Height = (int)(textboxRect.Height * (tempHeight / (double)windowHeight));
                textboxRect.Y = (int)((textboxRect.Y * tempHeight) / (double)windowHeight);
                windowHeight = tempHeight;
            }

            // fontSize = fontSize * tempWidth / windowWidth;
        }

        public void Hide()
        {
            hidden = true;
        }

        public void Show()
        {
            hidden = false;
        }
    }
}
