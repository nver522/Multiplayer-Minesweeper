using Multiplayer_Minesweeper.Minesweeper;
using Raylib_cs;
using Riptide;

namespace Multiplayer_Minesweeper.Scenes
{
    public static class MinesweeperBoardMultiplayer
    {
        private static MinesweeperBoard board;

        public static void Init() // initalize MinesweeperBoardSolo scene
        {
            MinesweeperBoardMultiplayerGui.Init();
        }

        public static void SceneLoad(int horizontalTiles, int verticalTiles, int numberOfMines,  string boardStr = "") // initalize board and gui elements relative to board stuff (if any)
                                       // this is called when the going into the scene
        {
            MakeBoard(horizontalTiles, verticalTiles, numberOfMines, boardStr);

            MinesweeperBoardMultiplayerGui.InitGui();
        }

        public static void Draw()
        {
            board.DrawBoard();

            MinesweeperBoardMultiplayerGui.Draw(); // draw gui after everything in scene is drawn to put gui on top

            MinesweeperNetworking.DrawMousePositions(); // draw mouse positions last to put on top of gui elements
        }

        public static void Update()
        {
            board.UpdateBoard(); // update board gets input by itself

            MinesweeperNetworking.Update();

            MinesweeperBoardMultiplayerGui.Update();
        }

        private static void MakeBoard(int horizontalTiles, int verticalTiles, int numberOfMines, string boardStr = "") // test with the mine at the top right corner thing
        {
            board = new MinesweeperBoard(horizontalTiles, verticalTiles, numberOfMines, true, boardStr);

            if (MinesweeperNetworking.isHost) // if host, send the board to all clients
            {
                boardStr = MinesweeperTools.boardToStr(ref board);

                Message startMessage = Message.Create(MessageSendMode.Reliable, MinesweeperNetworking.ToClientMessage.StartGame);
                startMessage.AddBool(true); // if initial game start
                startMessage.AddInt(WaitingMenu.horizontalTiles);
                startMessage.AddInt(WaitingMenu.verticalTiles);
                startMessage.AddInt(WaitingMenu.numberOfMines);
                startMessage.AddString(boardStr);

                MinesweeperNetworking.server.Send(startMessage);

                Console.WriteLine("Sent start message to clients");
            }
        }

        public static ref MinesweeperBoard GetBoard()
        {
            return ref board;
        }
    }

    public static class MinesweeperBoardMultiplayerGui
    {
        public enum GuiButton
        {
            MinesweeperBoardMultiplayer_Back = 0
        };

        public enum GuiLabel
        {
            MinesweeperBoardMultiplayer_WinnerLabel = 0,
            MinesweeperBoardMultiplayer_LoserLabel = 1,
        };

        private static Button[] guiButtons;
        private static Label[] guiLabels;

        public static void Init() // Init() initalizes the objects, while InitGui() is called when the scene is loaded
        {
            guiButtons = new Button[Enum.GetValues(typeof(GuiButton)).Length];
            guiLabels = new Label[Enum.GetValues(typeof(GuiLabel)).Length];

            guiButtons[(int)GuiButton.MinesweeperBoardMultiplayer_Back] = new Button(
                20,
                20,
                100,
                50,
                "Back",
                18);

            guiLabels[(int)GuiLabel.MinesweeperBoardMultiplayer_LoserLabel] = new Label(
                0, // initalized after board is generated
                0,
                "You lose!",
                48,
                Color.Red,
                true,
                true);

            guiLabels[(int)GuiLabel.MinesweeperBoardMultiplayer_WinnerLabel] = new Label(
                0, // initalized after board is generated
                0,
                "You win!",
                48,
                Color.Gold,
                true,
                true);

            // initalize gui buttons and labels
        }

        public static void InitGui() // initalize positions and values for gui objects after board is generated
                                     // this is called after board is generated
        {
            guiLabels[(int)GuiLabel.MinesweeperBoardMultiplayer_LoserLabel].position.X = Game.WINDOW_WIDTH / 2;
            guiLabels[(int)GuiLabel.MinesweeperBoardMultiplayer_LoserLabel].position.Y = 20;

            guiLabels[(int)GuiLabel.MinesweeperBoardMultiplayer_WinnerLabel].position.X = Game.WINDOW_WIDTH / 2;
            guiLabels[(int)GuiLabel.MinesweeperBoardMultiplayer_WinnerLabel].position.Y = 20;

            MinesweeperBoardMultiplayerGui.getGuiLabels()[(int)MinesweeperBoardMultiplayerGui.GuiLabel.MinesweeperBoardMultiplayer_LoserLabel].hidden = true;
            MinesweeperBoardMultiplayerGui.getGuiLabels()[(int)MinesweeperBoardMultiplayerGui.GuiLabel.MinesweeperBoardMultiplayer_WinnerLabel].hidden = true;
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
            if (MinesweeperBoardMultiplayer.GetBoard().gameWon && MinesweeperBoardMultiplayerGui.getGuiLabels()[(int)MinesweeperBoardMultiplayerGui.GuiLabel.MinesweeperBoardMultiplayer_WinnerLabel].hidden != false)
            {
                MinesweeperBoardMultiplayerGui.getGuiLabels()[(int)MinesweeperBoardMultiplayerGui.GuiLabel.MinesweeperBoardMultiplayer_WinnerLabel].Show();
            }
            if (MinesweeperBoardMultiplayer.GetBoard().gameLost && MinesweeperBoardMultiplayerGui.getGuiLabels()[(int)MinesweeperBoardMultiplayerGui.GuiLabel.MinesweeperBoardMultiplayer_LoserLabel].hidden != false)
            {
                MinesweeperBoardMultiplayerGui.getGuiLabels()[(int)MinesweeperBoardMultiplayerGui.GuiLabel.MinesweeperBoardMultiplayer_LoserLabel].Show();
            }

            if (guiButtons[(int)GuiButton.MinesweeperBoardMultiplayer_Back].IsClicked())
            {
                guiLabels[(int)GuiLabel.MinesweeperBoardMultiplayer_LoserLabel].Hide();   // hide labels when going back to main menu
                guiLabels[(int)GuiLabel.MinesweeperBoardMultiplayer_WinnerLabel].Hide();

                if (MinesweeperNetworking.isHost)
                {
                    MinesweeperNetworking.server.Disconnect();
                }
                else
                {
                    MinesweeperNetworking.client.Disconnect();
                }

                Game.SetCurrentScene((int)Scene.GameOptions);

                MinesweeperBoard.UnInit();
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