using Multiplayer_Minesweeper.Minesweeper;
using Raylib_cs;

namespace Multiplayer_Minesweeper.Scenes
{
    public static class MainMenu
    {
        public static void Init()
        {
            MainMenuGui.Init();
        }

        public static void Draw()
        {
            MainMenuGui.Draw(); // draw gui after everything in scene is drawn to put gui on top
        }

        public static void Update()
        {
            MainMenuGui.Update();
        }
    }

    public static class MainMenuGui
    {
        public enum GuiButton
        {
            MainMenu_Play = 0,
            MainMenu_Quit = 1
        };

        public enum GuiLabel
        {
            MainMenu_Title = 0,
        };

        private static Button[] guiButtons;
        private static Label[] guiLabels;

        public static void Init() // top 1/3 of screen is title and stuff, while bottom 2/3 of screen is buttons and stuff
        {
            guiButtons = new Button[Enum.GetValues(typeof(GuiButton)).Length];
            guiLabels = new Label[Enum.GetValues(typeof(GuiLabel)).Length];

            int buttonYPosStart = Game.WINDOW_HEIGHT / 3; // buttons start at 1/3 of screen height going downwards

            int buttonWidth = (int)(Game.WINDOW_WIDTH / 5);                                         // 1/5 of window width
            int buttonHeight = (int)((Game.WINDOW_HEIGHT - Game.WINDOW_HEIGHT / 3) / 4);        // button height is equal to vertical space
            int buttonXPos = (int)(Game.WINDOW_WIDTH / 2) - (int)(buttonWidth / 2);
            int verticalSpacing = buttonHeight;

            guiButtons[(int)GuiButton.MainMenu_Play] = new Button(
                buttonXPos,                                      // x pos
                buttonYPosStart,                                 // y pos
                buttonWidth,                                     // width
                buttonHeight,                                    // height
                "Play",                                          // text
                24);                                             // font size

            guiButtons[(int)GuiButton.MainMenu_Quit] = new Button(
                buttonXPos,
                buttonYPosStart + buttonHeight + verticalSpacing,
                buttonWidth,
                buttonHeight,
                "Quit",
                24);

            guiLabels[(int)GuiLabel.MainMenu_Title] = new Label(
                Game.WINDOW_WIDTH / 2,
                buttonYPosStart / 3,
                "Minesweepa",
                96,
                Color.Black,
                true);
        }

        public static void Draw()
        {
            foreach (Button button in guiButtons)
            {
                button.Draw();
            }

            foreach (Label label in guiLabels)
            {
                label.Draw();
            }
        }

        public static void Update()
        {
            HandleInput();

            foreach (Label label in guiLabels)
            {
                if (!label.hidden)
                {
                    label.Update();
                }
            }
        }

        private static void HandleInput()
        {
            if (guiButtons[(int)GuiButton.MainMenu_Play].IsClicked())
            {
                Game.SetCurrentScene((int)Scene.GameOptions);
            }
            else if (guiButtons[(int)GuiButton.MainMenu_Quit].IsClicked())
            {
                Game.UnInit();
            }
        }

        public static Button[] getGuiButtons()
        {
            return guiButtons;
        }

        public static Label[] getGuiLabels()
        {
            return guiLabels;
        }
    }
}
