using Multiplayer_Minesweeper.Gui;
using Multiplayer_Minesweeper.Minesweeper;
using Raylib_cs;
using System.Numerics;

namespace Multiplayer_Minesweeper.Scenes
{
    public static class GameOptions
    {
        public static void Init()
        {
            GameOptionsGui.Init();
        }

        public static void Draw()
        {
            GameOptionsGui.Draw(); // draw gui after everything in scene is drawn to put gui on top
        }

        public static void Update()
        {
            GameOptionsGui.Update();
        }
    }

    public static class GameOptionsGui
    {
        public enum GuiButton
        {
            GameOptions_Host = 0,
            GameOptions_Solo = 1,
            GameOptions_Join = 2
        };

        public enum GuiLabel
        {
            GameOptions_Title = 0,
            GameOptions_HorizontalTiles = 1,
            GameOptions_VerticalTiles = 2,
            GameOptions_NumberOfMines = 3,
            GameOptions_ServerIP = 4,
            GameOptions_HostAccessPassword = 5,
            GameOptions_HostGamePassword = 6,
            GameOptions_JoinIP = 7,
            GameOptions_JoinPassword = 8,
            GameOptions_Error = 9
        }
        public enum GuiTextbox
        {
            GameOptions_HorizontalTiles = 0,
            GameOptions_VerticalTiles = 1,
            GameOptions_NumberOfMines = 2,
            GameOptions_ServerIP = 3,
            GameOptions_HostAccessPassword = 4,
            GameOptions_HostGamePassword = 5,
            GameOptions_JoinIP = 6,
            GameOptions_JoinPassword = 7
        };

        private static Button[] guiButtons;
        private static Label[] guiLabels;
        private static Textbox[] guiTextboxes;

        private static int windowWidth; // for scaling stuff when the window is resized
        private static int windowHeight;
        private static int line1YPos; // Y position for line separator under title bar
        private static int line2YPos; // Y position for line separating hosting game and joining game

        public static DateTime? timeWhenError; // for keeping track of time when showing error


        public static void Init() // top 1/3 of screen is title and stuff, while bottom 2/3 of screen is buttons and stuff
        {
            guiButtons = new Button[Enum.GetValues(typeof(GuiButton)).Length];
            guiLabels = new Label[Enum.GetValues(typeof(GuiLabel)).Length];
            guiTextboxes = new Textbox[Enum.GetValues(typeof(GuiTextbox)).Length];

            //////////////////// buttons

            guiButtons[(int)GuiButton.GameOptions_Host] = new Button(
                Game.WINDOW_WIDTH / 2 - 148,
                175,
                300,
                120,
                "Host Game",
                48);

            guiButtons[(int)GuiButton.GameOptions_Solo] = new Button(
                (int)(guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.X + guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.Width * 4 / 3),
                (int)(guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.Y + guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.Height - 96),
                240,
                96,
                "Start Solo",
                36);

            guiButtons[(int)GuiButton.GameOptions_Join] = new Button(
                (int)guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.X + 150,
                (int)guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.Y + 370,
                300,
                120,
                "Join Game",
                48);

            ////////////////// labels

            guiLabels[(int)GuiLabel.GameOptions_Title] = new Label(
                Game.WINDOW_WIDTH / 2,
                Game.WINDOW_HEIGHT / 40, // top of screen
                "Multiplayer Options",
                72,
                Color.Black,
                true);

            guiLabels[(int)GuiLabel.GameOptions_HorizontalTiles] = new Label(
                290 - Raylib.MeasureText("Width: ", 12),
                230 + 10, // + 10 to center text in the middle on the side of the textbox
                "Width: ",
                24,
                Color.Black,
                false,
                false,
                false);

            guiLabels[(int)GuiLabel.GameOptions_VerticalTiles] = new Label(
                290 - Raylib.MeasureText("Height: ", 12),
                230 + 40 + 21 + 10, // + 10 to center text in the middle on the side of the textbox
                "Height: ",
                24,
                Color.Black,
                false,
                false,
                false);

            guiLabels[(int)GuiLabel.GameOptions_NumberOfMines] = new Label(
                0,
                0, // (0, 0) because the position is being set relative to its textbox every frame
                "Mines: ",
                24,
                Color.Black,
                false,
                false,
                false);

            guiLabels[(int)GuiLabel.GameOptions_ServerIP] = new Label(
                0, // (0, 0) because the position is being set relative to its textbox every frame
                0,
                "Server Hostname: ",
                24,
                Color.Black,
                false,
                false,
                false);

            guiLabels[(int)GuiLabel.GameOptions_HostAccessPassword] = new Label(
                0, // (0, 0) because the position is being set relative to its textbox every frame
                0,
                "Access Password: ",
                24,
                Color.Black,
                false,
                false,
                false);

            guiLabels[(int)GuiLabel.GameOptions_HostGamePassword] = new Label(
                0, // (0, 0) because the position is being set relative to its textbox every frame
                0,
                "Game Password: ",
                24,
                Color.Black,
                false,
                false,
                false);

            guiLabels[(int)GuiLabel.GameOptions_JoinIP] = new Label(
                0, // (0, 0) because the position is being set relative to its textbox every frame
                0,
                "Hostname: ",
                24,
                Color.Black,
                false,
                false,
                false);

            guiLabels[(int)GuiLabel.GameOptions_JoinPassword] = new Label(
                0, // (0, 0) because the position is being set relative to its textbox every frame
                0,
                "Password: ",
                24,
                Color.Black,
                false,
                false,
                false);

            guiLabels[(int)GuiLabel.GameOptions_Error] = new Label(
                Game.WINDOW_WIDTH / 2,
                130,
                "",
                36,
                Color.Red,
                true,
                false);

            ////////////////////// textboxes

            guiTextboxes[(int)GuiTextbox.GameOptions_HorizontalTiles] = new Textbox(
                200,
                210,
                50,
                2,
                null,
                null,
                null,
                "0123456789".ToCharArray(),
                "0");

            guiTextboxes[(int)GuiTextbox.GameOptions_VerticalTiles] = new Textbox(
                200,
                210 + 40 + 21,
                50,
                2,
                null,
                null,
                null,
                "0123456789".ToCharArray(),
                "0");

            guiTextboxes[(int)GuiTextbox.GameOptions_NumberOfMines] = new Textbox(
                200,
                210 + 40 * 2 + 21 * 2,
                75,
                3,
                null,
                null,
                null,
                "0123456789".ToCharArray());

            guiTextboxes[(int)GuiTextbox.GameOptions_ServerIP] = new Textbox(
                (int)guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.X + (int)guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.Width / 4,
                (int)(guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.Y + guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.Height + 20),
                375,
                50,
                null,
                null,
                null,
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.".ToCharArray());

            guiTextboxes[(int)GuiTextbox.GameOptions_HostAccessPassword] = new Textbox(
                (int)guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.X + (int)guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.Width / 4,
                (int)(guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.Y + guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.Height + 20 + 50 * 1),
                225,
                10,
                null,
                null,
                null,
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789".ToCharArray());

            guiTextboxes[(int)GuiTextbox.GameOptions_HostGamePassword] = new Textbox(
                (int)guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.X + (int)guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.Width / 4,
                (int)(guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.Y + guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.Height + 20 + 50 * 2),
                225,
                10,
                null,
                null,
                null,
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789".ToCharArray());

            guiTextboxes[(int)GuiTextbox.GameOptions_JoinIP] = new Textbox(
                (int)guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.X - 300,
                (int)guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.Y + 350,
                375,
                50,
                null,
                null,
                null,
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.".ToCharArray());

            guiTextboxes[(int)GuiTextbox.GameOptions_JoinPassword] = new Textbox(
                (int)guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.X - 150,
                (int)guiButtons[(int)GuiButton.GameOptions_Host].buttonRect.Y + 350 + 70,
                225,
                10,
                null,
                null,
                null,
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789".ToCharArray());

            windowWidth = Game.WINDOW_WIDTH;
            windowHeight = Game.WINDOW_HEIGHT;

            line1YPos = 100;
            line2YPos = 500;

            timeWhenError = null;
        }

        public static void Draw()
        {
            foreach (Button button in guiButtons)
            {
                button.Draw();
            }

            foreach (Label label in guiLabels)
            {
                if (!label.hidden)
                    label.Draw();
            }

            foreach (Textbox textbox in guiTextboxes)
            {
                if (!textbox.hidden)
                {
                    textbox.Draw();
                }
            }

            // line under "Multiplayer Options" title
            Raylib.DrawLine(0, line1YPos, Game.WINDOW_WIDTH, line1YPos, Color.DarkGray);
            Raylib.DrawLine(0, line2YPos, Game.WINDOW_WIDTH, line2YPos, Color.DarkGray);
        }

        public static void Update()
        {
            CheckIfResize();

            HandleInput();

            foreach (Label label in guiLabels)
            {
                if (!label.hidden)
                {
                    label.Update();
                }
            }

            foreach (Textbox textbox in guiTextboxes)
            {
                if (!textbox.hidden)
                {
                    textbox.Update(); // to take in input
                }
            }

            if (guiTextboxes[(int)GuiTextbox.GameOptions_HorizontalTiles].text != "" &&
                Convert.ToInt32(guiTextboxes[(int)GuiTextbox.GameOptions_HorizontalTiles].text) > 35)
            {
                guiTextboxes[(int)GuiTextbox.GameOptions_HorizontalTiles].text = "35"; // set to max amount of horizontal tiles
            }
            if (guiTextboxes[(int)GuiTextbox.GameOptions_VerticalTiles].text != "" &&
                Convert.ToInt32(guiTextboxes[(int)GuiTextbox.GameOptions_VerticalTiles].text) > 21)
            {
                guiTextboxes[(int)GuiTextbox.GameOptions_VerticalTiles].text = "21"; // set to max amount of vertical tiles
            }

            if (guiLabels[(int)GuiLabel.GameOptions_Error].text != "") // if error is showing
            {
                if (DateTime.Now - timeWhenError >= TimeSpan.FromSeconds(1)) // if time count has passed one second
                {
                    guiLabels[(int)GuiLabel.GameOptions_Error].text = "";
                }
            }
        }

        private static void HandleInput()
        {
            if (guiButtons[(int)GuiButton.GameOptions_Solo].IsClicked())
            {
                if (guiTextboxes[(int)GuiTextbox.GameOptions_HorizontalTiles].text != "" &&
                    guiTextboxes[(int)GuiTextbox.GameOptions_VerticalTiles].text != "" &&
                    guiTextboxes[(int)GuiTextbox.GameOptions_NumberOfMines].text != "")
                {
                    MinesweeperBoardSolo.SceneLoad(
                        Convert.ToInt32(guiTextboxes[(int)GuiTextbox.GameOptions_HorizontalTiles].text),
                        Convert.ToInt32(guiTextboxes[(int)GuiTextbox.GameOptions_VerticalTiles].text),
                        Convert.ToInt32(guiTextboxes[(int)GuiTextbox.GameOptions_NumberOfMines].text));

                    Game.SetCurrentScene((int)Scene.MinesweeperBoardSolo);

                    guiLabels[(int)GuiLabel.GameOptions_Error].text = ""; // turn off so it doesn't show when going into scene again
                }
                else
                {
                    if (guiLabels[(int)GuiLabel.GameOptions_Error].text == "") // if error isn't showing
                    {
                        guiLabels[(int)GuiLabel.GameOptions_Error].text = "Some game parameters are empty";
                        timeWhenError = DateTime.Now;
                    }
                }
            }
            else if (guiButtons[(int)GuiButton.GameOptions_Host].IsClicked())
            {
                if (guiTextboxes[(int)GuiTextbox.GameOptions_ServerIP].text != "" &&
                    guiTextboxes[(int)GuiTextbox.GameOptions_HorizontalTiles].text != "" &&
                    guiTextboxes[(int)GuiTextbox.GameOptions_VerticalTiles].text != "" &&
                    guiTextboxes[(int)GuiTextbox.GameOptions_NumberOfMines].text != "")
                {
                    WaitingMenu.SceneLoadHost(
                        guiTextboxes[(int)GuiTextbox.GameOptions_ServerIP].text,
                        guiTextboxes[(int)GuiTextbox.GameOptions_HostAccessPassword].text,
                        guiTextboxes[(int)GuiTextbox.GameOptions_HostGamePassword].text,
                        Convert.ToInt32(guiTextboxes[(int)GuiTextbox.GameOptions_HorizontalTiles].text),
                        Convert.ToInt32(guiTextboxes[(int)GuiTextbox.GameOptions_VerticalTiles].text),
                        Convert.ToInt32(guiTextboxes[(int)GuiTextbox.GameOptions_NumberOfMines].text));

                    Game.SetCurrentScene((int)Scene.WaitingMenu);

                    guiLabels[(int)GuiLabel.GameOptions_Error].text = ""; // turn off so it doesn't show when going into scene again
                }
                else // if some boxes are empty
                {
                    if (guiLabels[(int)GuiLabel.GameOptions_Error].text == "") // if error isn't showing
                    {
                        guiLabels[(int)GuiLabel.GameOptions_Error].text = "Some game parameters are empty";
                        timeWhenError = DateTime.Now;
                    }
                }
            }
            else if (guiButtons[(int)GuiButton.GameOptions_Join].IsClicked())
            {
                if (guiTextboxes[(int)GuiTextbox.GameOptions_JoinIP].text != "")
                {
                    WaitingMenu.SceneLoadClient(
                        guiTextboxes[(int)GuiTextbox.GameOptions_JoinIP].text,
                        guiTextboxes[(int)GuiTextbox.GameOptions_JoinPassword].text);
                        
                    Game.SetCurrentScene((int)Scene.WaitingMenu);
                }
                else // if some boxes are empty
                {
                    if (guiLabels[(int)GuiLabel.GameOptions_Error].text == "") // if error isn't showing
                    {
                        guiLabels[(int)GuiLabel.GameOptions_Error].text = "Some game parameters are empty";
                        timeWhenError = DateTime.Now;
                    }
                }
            }
        }

        private static void CheckIfResize()
        {
            int tempWidth = Raylib.GetScreenWidth();
            int tempHeight = Raylib.GetScreenHeight();

            if (windowWidth != tempWidth)
            {
                line1YPos = (int)((line1YPos * tempWidth) / (double)windowWidth);
                windowWidth = tempWidth;
            }

            // adjust label positions relative to their textbox (runs every frame)

            guiLabels[(int)GuiLabel.GameOptions_HorizontalTiles].position.X =
                guiTextboxes[(int)GuiTextbox.GameOptions_HorizontalTiles].textboxRect.X - Raylib.MeasureText(guiLabels[(int)GuiLabel.GameOptions_HorizontalTiles].text, 24);
            guiLabels[(int)GuiLabel.GameOptions_HorizontalTiles].position.Y =
                guiTextboxes[(int)GuiTextbox.GameOptions_HorizontalTiles].textboxRect.Y + (guiTextboxes[(int)GuiTextbox.GameOptions_HorizontalTiles].textboxRect.Height / 2) - 10;

            guiLabels[(int)GuiLabel.GameOptions_VerticalTiles].position.X =
                guiTextboxes[(int)GuiTextbox.GameOptions_VerticalTiles].textboxRect.X - Raylib.MeasureText(guiLabels[(int)GuiLabel.GameOptions_VerticalTiles].text, 24);
            guiLabels[(int)GuiLabel.GameOptions_VerticalTiles].position.Y =
                guiTextboxes[(int)GuiTextbox.GameOptions_VerticalTiles].textboxRect.Y + (guiTextboxes[(int)GuiTextbox.GameOptions_VerticalTiles].textboxRect.Height / 2) - 10;

            guiLabels[(int)GuiLabel.GameOptions_NumberOfMines].position.X =
                guiTextboxes[(int)GuiTextbox.GameOptions_NumberOfMines].textboxRect.X - Raylib.MeasureText(guiLabels[(int)GuiLabel.GameOptions_NumberOfMines].text, 24);
            guiLabels[(int)GuiLabel.GameOptions_NumberOfMines].position.Y =
                guiTextboxes[(int)GuiTextbox.GameOptions_NumberOfMines].textboxRect.Y + (guiTextboxes[(int)GuiTextbox.GameOptions_NumberOfMines].textboxRect.Height / 2) - 10;

            guiLabels[(int)GuiLabel.GameOptions_ServerIP].position.X =
                guiTextboxes[(int)GuiTextbox.GameOptions_ServerIP].textboxRect.X - Raylib.MeasureText(guiLabels[(int)GuiLabel.GameOptions_ServerIP].text, 24);
            guiLabels[(int)GuiLabel.GameOptions_ServerIP].position.Y =
                guiTextboxes[(int)GuiTextbox.GameOptions_ServerIP].textboxRect.Y + (guiTextboxes[(int)GuiTextbox.GameOptions_ServerIP].textboxRect.Height / 2) - 10;

            guiLabels[(int)GuiLabel.GameOptions_HostAccessPassword].position.X =
                guiTextboxes[(int)GuiTextbox.GameOptions_HostAccessPassword].textboxRect.X - Raylib.MeasureText(guiLabels[(int)GuiLabel.GameOptions_HostAccessPassword].text, 24);
            guiLabels[(int)GuiLabel.GameOptions_HostAccessPassword].position.Y =
                guiTextboxes[(int)GuiTextbox.GameOptions_HostAccessPassword].textboxRect.Y + (guiTextboxes[(int)GuiTextbox.GameOptions_HostAccessPassword].textboxRect.Height / 2) - 10;

            guiLabels[(int)GuiLabel.GameOptions_HostGamePassword].position.X =
                guiTextboxes[(int)GuiTextbox.GameOptions_HostGamePassword].textboxRect.X - Raylib.MeasureText(guiLabels[(int)GuiLabel.GameOptions_HostGamePassword].text, 24);
            guiLabels[(int)GuiLabel.GameOptions_HostGamePassword].position.Y =
                guiTextboxes[(int)GuiTextbox.GameOptions_HostGamePassword].textboxRect.Y + (guiTextboxes[(int)GuiTextbox.GameOptions_HostGamePassword].textboxRect.Height / 2) - 10;

            guiLabels[(int)GuiLabel.GameOptions_JoinIP].position.X =
                guiTextboxes[(int)GuiTextbox.GameOptions_JoinIP].textboxRect.X - Raylib.MeasureText(guiLabels[(int)GuiLabel.GameOptions_JoinIP].text, 24);
            guiLabels[(int)GuiLabel.GameOptions_JoinIP].position.Y =
                guiTextboxes[(int)GuiTextbox.GameOptions_JoinIP].textboxRect.Y + (guiTextboxes[(int)GuiTextbox.GameOptions_JoinIP].textboxRect.Height / 2) - 10;

            guiLabels[(int)GuiLabel.GameOptions_JoinPassword].position.X =
                guiTextboxes[(int)GuiTextbox.GameOptions_JoinPassword].textboxRect.X - Raylib.MeasureText(guiLabels[(int)GuiLabel.GameOptions_JoinPassword].text, 24);
            guiLabels[(int)GuiLabel.GameOptions_JoinPassword].position.Y =
                guiTextboxes[(int)GuiTextbox.GameOptions_JoinPassword].textboxRect.Y + (guiTextboxes[(int)GuiTextbox.GameOptions_JoinPassword].textboxRect.Height / 2) - 10;

            line2YPos = (int)(guiTextboxes[(int)GuiTextbox.GameOptions_HostGamePassword].textboxRect.Y + 50);
        }

        public static Button[] getGuiButtons()
        {
            return guiButtons;
        }

        public static Label[] getGuiLabels()
        {
            return guiLabels;
        }

        public static Textbox[] getTextboxes()
        {
            return guiTextboxes;
        }
    }
}
