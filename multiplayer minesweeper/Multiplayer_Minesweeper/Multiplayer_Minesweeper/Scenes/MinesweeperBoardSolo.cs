using Raylib_cs;
using System.Numerics;
using Multiplayer_Minesweeper.Minesweeper;
using static Multiplayer_Minesweeper.Minesweeper.MinesweeperTools;

namespace Multiplayer_Minesweeper.Scenes
{
    public static class MinesweeperBoardSolo
    {
        private static MinesweeperBoard board;

        public static void Init() // initalize MinesweeperBoardSolo scene
        {
            MinesweeperBoardSoloGui.Init();
        }

        public static void SceneLoad(int horizontalTiles, int verticalTiles, int mines) // initalize board and gui elements relative to board stuff (if any)
                                                                                        // this is called when the board is actually being generated
        {
            MakeBoard(horizontalTiles, verticalTiles, mines);

            MinesweeperBoardSoloGui.InitGui();
        }

        public static void Draw()
        {
            board.DrawBoard();

            MinesweeperBoardSoloGui.Draw(); // draw gui after everything in scene is drawn to put gui on top
        }

        public static void Update()
        {
            board.UpdateBoard(); // update board gets input by itself

            MinesweeperBoardSoloGui.Update();
        }

        private static void MakeBoard(int horizontalTiles, int verticalTiles, int mines)
        {
            board = new MinesweeperBoard(horizontalTiles, verticalTiles, mines);
        }

        public static ref MinesweeperBoard GetBoard()
        {
            return ref board;
        }
    }

    public static class MinesweeperBoardSoloGui
    {
        public enum GuiButton
        {
            MinesweeperBoardSolo_MainMenu = 0
        };

        public enum GuiLabel
        {
            MinesweeperBoardSolo_WinnerLabel = 0,
            MinesweeperBoardSolo_LoserLabel = 1,
        };

        private static Button[] guiButtons;
        private static Label[] guiLabels;

        public static void Init() // Init() initalizes the objects, while InitGui() is called when the board is made and the gui text and positions are being set relative to the board
        {
            guiButtons = new Button[Enum.GetValues(typeof(GuiButton)).Length];
            guiLabels = new Label[Enum.GetValues(typeof(GuiLabel)).Length];

            guiButtons[(int)GuiButton.MinesweeperBoardSolo_MainMenu] = new Button(
                20,
                20,
                100,
                50,
                "Main Menu",
                18);

            guiLabels[(int)GuiLabel.MinesweeperBoardSolo_LoserLabel] = new Label(
                0, // initalized after board is generated
                0,
                "You lose!",
                48,
                Color.Red,
                true,
                true);

            guiLabels[(int)GuiLabel.MinesweeperBoardSolo_WinnerLabel] = new Label(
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
            guiLabels[(int)GuiLabel.MinesweeperBoardSolo_LoserLabel].position.X = Game.WINDOW_WIDTH / 2;
            guiLabels[(int)GuiLabel.MinesweeperBoardSolo_LoserLabel].position.Y = 20;

            guiLabels[(int)GuiLabel.MinesweeperBoardSolo_WinnerLabel].position.X = Game.WINDOW_WIDTH / 2;
            guiLabels[(int)GuiLabel.MinesweeperBoardSolo_WinnerLabel].position.Y = 20;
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
        }

        public static void Update()
        {
            if (MinesweeperBoardSolo.GetBoard().gameWon && MinesweeperBoardSoloGui.getGuiLabels()[(int)MinesweeperBoardSoloGui.GuiLabel.MinesweeperBoardSolo_WinnerLabel].hidden != false)
            {
                MinesweeperBoardSoloGui.getGuiLabels()[(int)MinesweeperBoardSoloGui.GuiLabel.MinesweeperBoardSolo_WinnerLabel].Show();
            }
            if (MinesweeperBoardSolo.GetBoard().gameLost && MinesweeperBoardSoloGui.getGuiLabels()[(int)MinesweeperBoardSoloGui.GuiLabel.MinesweeperBoardSolo_LoserLabel].hidden != false)
            {
                MinesweeperBoardSoloGui.getGuiLabels()[(int)MinesweeperBoardSoloGui.GuiLabel.MinesweeperBoardSolo_LoserLabel].Show();
            }

            if (guiButtons[(int)GuiButton.MinesweeperBoardSolo_MainMenu].IsClicked())
            {
                guiLabels[(int)GuiLabel.MinesweeperBoardSolo_LoserLabel].Hide();   // hide labels when going back to main menu
                guiLabels[(int)GuiLabel.MinesweeperBoardSolo_WinnerLabel].Hide();

                MinesweeperBoard.UnInit();

                Game.SetCurrentScene((int)Scene.MainMenu);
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
