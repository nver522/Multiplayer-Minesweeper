using Raylib_cs;
using System.Data;
using System.Net;
using Multiplayer_Minesweeper.Minesweeper;
using System.Text;
using Riptide;

namespace Multiplayer_Minesweeper.Scenes
{
    public static class WaitingMenu
    {
        public static int horizontalTiles;
        public static int verticalTiles;
        public static int numberOfMines;

        public static void Init()
        {
            WaitingMenuGui.Init();
        }

        public static void SceneLoadClient(string ip, string gamePassword) // called before going into scene
        {
            MinesweeperNetworking.StartClient(ip, gamePassword);

            WaitingMenuGui.GuiLoad();
        }

        public static void SceneLoadHost(string ip, string accessPassword, string gamePassword, int horizontalTiles, int verticalTiles, int numberOfMines)
        {
            WaitingMenu.horizontalTiles = horizontalTiles;
            WaitingMenu.verticalTiles = verticalTiles;
            WaitingMenu.numberOfMines = numberOfMines;

            MinesweeperNetworking.StartServer(ip, accessPassword, gamePassword);

            WaitingMenuGui.GuiLoad();
        }

        public static void Draw()
        {
            WaitingMenuGui.Draw(); // draw gui after everything in scene is drawn to put gui on top

            MinesweeperNetworking.DrawMousePositions(); // draw mouse positions on top of gui
        }

        public static void Update()
        {
            if (MinesweeperNetworking.isHost) // if player is hosting
            {
                WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_PlayerCount].text = "Player Count: " + MinesweeperNetworking.playerMousePositions.Count;
            }

            MinesweeperNetworking.Update();
            MinesweeperNetworking.SendMousePositions(); // only call this function in the waiting room because it uses GameData received function and this function sends 0's and false for all of the game data information

            WaitingMenuGui.Update();
        }

        public static void BackToGameOptions(bool error = false, string errorMessage = "")
        {
            Console.WriteLine("BackToGameOptions called with error: \"" + errorMessage + "\"");
            if (MinesweeperBoardMultiplayer.GetBoard() != null)
            {
                MinesweeperBoard.UnInit();
            }

            WaitingMenuGui.getGuiButtons()[(int)WaitingMenuGui.GuiButton.WaitingMenu_Leave].hidden = true;
            WaitingMenuGui.getGuiButtons()[(int)WaitingMenuGui.GuiButton.WaitingMenu_StartGame].hidden = true;

            if (error)
            {
                GameOptionsGui.getGuiLabels()[(int)GameOptionsGui.GuiLabel.GameOptions_Error].text = errorMessage;
                GameOptionsGui.timeWhenError = DateTime.Now;
            }

            MinesweeperBoardMultiplayerGui.getGuiLabels()[(int)MinesweeperBoardMultiplayerGui.GuiLabel.MinesweeperBoardMultiplayer_LoserLabel].hidden = true;
            MinesweeperBoardMultiplayerGui.getGuiLabels()[(int)MinesweeperBoardMultiplayerGui.GuiLabel.MinesweeperBoardMultiplayer_WinnerLabel].hidden = true;

            Game.SetCurrentScene((int)Scene.GameOptions);
        }
    }

    public static class WaitingMenuGui
    {
        public enum GuiButton
        {
            WaitingMenu_Leave = 0,
            WaitingMenu_StartGame = 1
        };

        public enum GuiLabel
        {
            WaitingMenu_Title = 0,
            WaitingMenu_PlayerCount = 1,
            WaitingMenu_HorizontalTiles = 2,
            WaitingMenu_VerticalTiles = 3,
            WaitingMenu_NumberOfMines = 4
        };

        private static Button[] guiButtons;
        private static Label[] guiLabels;

        public static void Init()
        {
            guiButtons = new Button[Enum.GetValues(typeof(GuiButton)).Length];
            guiLabels = new Label[Enum.GetValues(typeof(GuiLabel)).Length];

            guiButtons[(int)GuiButton.WaitingMenu_Leave] = new Button(
                20,
                Game.WINDOW_HEIGHT - 50 - 20, // 20 pixels above bottom of screen
                100,
                50,
                "Leave",
                18);

            guiButtons[(int)GuiButton.WaitingMenu_StartGame] = new Button(
                Game.WINDOW_WIDTH - 200 - 20, // 20 pixels from right of screen
                Game.WINDOW_HEIGHT - 50 - 20, // 20 pixels above bottom of screen
                200,
                50,
                "Start Game",
                18);

            guiLabels[(int)GuiLabel.WaitingMenu_Title] = new Label(
                Game.WINDOW_WIDTH / 2,
                Game.WINDOW_HEIGHT / 40, // top of screen
                "Waiting for players ...",
                72,
                Color.Black,
                true);

            guiLabels[(int)GuiLabel.WaitingMenu_PlayerCount] = new Label(
                40,
                Game.WINDOW_HEIGHT / 40 + 100, // top of screen under title
                "Player Count: 0",
                48,
                Color.Black,
                false);

            guiLabels[(int)GuiLabel.WaitingMenu_HorizontalTiles] = new Label(
                40,
                Game.WINDOW_HEIGHT / 40 + 200, // under player count
                "Width: 0",
                36,
                Color.Black,
                false);

            guiLabels[(int)GuiLabel.WaitingMenu_VerticalTiles] = new Label(
                40,
                Game.WINDOW_HEIGHT / 40 + 200 + 50 * 1,
                "Height: 0",
                36,
                Color.Black,
                false);

            guiLabels[(int)GuiLabel.WaitingMenu_NumberOfMines] = new Label(
                40,
                Game.WINDOW_HEIGHT / 40 + 200  + 50 * 2,
                "Mines: 0",
                36,
                Color.Black,
                false);
        }

        public static void GuiLoad() // called when going into scene
        {
            WaitingMenuGui.getGuiButtons()[(int)WaitingMenuGui.GuiButton.WaitingMenu_StartGame].hidden = true;

            if (MinesweeperNetworking.isHost)
            {
                WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_Title].text = "Hosting game ...";
                WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_PlayerCount].hidden = true;

                WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_HorizontalTiles].hidden = true;
                WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_VerticalTiles].hidden = true;
                WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_NumberOfMines].hidden = true;

                WaitingMenuGui.getGuiButtons()[(int)WaitingMenuGui.GuiButton.WaitingMenu_Leave].hidden = true;
            }
            else // if player is joining game
            {
                WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_HorizontalTiles].hidden = true;
                WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_VerticalTiles].hidden = true;
                WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_NumberOfMines].hidden = true;

                WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_Title].text = "Joining game ...";
                WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_PlayerCount].hidden = true;
            }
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

            if (guiButtons[(int)GuiButton.WaitingMenu_Leave].IsClicked())
            {
                if (MinesweeperNetworking.isHost)
                {
                    MinesweeperNetworking.server.Disconnect();
                }
                else
                {
                    MinesweeperNetworking.client.Disconnect();
                }

                WaitingMenu.BackToGameOptions();
            }
            else if (guiButtons[(int)GuiButton.WaitingMenu_StartGame].IsClicked())
            {
                guiButtons[(int)GuiButton.WaitingMenu_StartGame].hidden = true;

                MinesweeperBoardMultiplayer.SceneLoad(WaitingMenu.horizontalTiles, WaitingMenu.verticalTiles, WaitingMenu.numberOfMines);
                Game.SetCurrentScene((int)Scene.MinesweeperBoardMultiplayer);
            }
        }

        private static void HandleInput()
        {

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