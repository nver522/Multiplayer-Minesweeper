using Multiplayer_Minesweeper.Scenes;
using Raylib_cs;
using Riptide;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static Multiplayer_Minesweeper.Minesweeper.MinesweeperTools;

namespace Multiplayer_Minesweeper.Minesweeper
{
    public enum CellType
    {
        Closed = 0,
        ClosedMine = 1,
        Open = 2,
        OpenedMine = 3,
        FlaggedNothing = 4,
        FlaggedMine = 5,
        IncorrectFlag_Nothing = 6, // 6 and 7 are used for when a game is ended because the player tried to chord a tile with incorrectly placed flags
        IncorrectFlag_Missing = 7 // IncorrectFlagNothing is when a flag is incorrectly placed on a safe tile, IncorrectFlagMissing is when a flag isn't placed on a mine
    };

    public static class MinesweeperTools
    {
        public struct Cell
        {
            public int cellType;
            public Vector2 position;
            public int cellMultiplayerState; // only used in multiplayer and player is not hosting, used to hold textures to make them not flicked | 0 - nothing, 1 - waiting for open, 2 - waiting for chord, 3 - waiting for flag
        }

        public enum CellMultiplayerState
        {
            Nothing = 0,
            WaitingForOpen = 1,
            WaitingForChord = 2,
            WaitingForFlag = 3
        }

        public static readonly Color oneMineAroundOpenTile = new Color(0, 0, 255, 255);
        public static readonly Color twoMinesAroundOpenTile = new Color(1, 126, 2, 255);
        public static readonly Color threeMinesAroundOpenTile = new Color(255, 0, 0, 255);
        public static readonly Color fourMinesAroundOpenTile = new Color(0, 0, 128, 255);
        public static readonly Color fiveMinesAroundOpenTile = new Color(128, 0, 0, 255);
        public static readonly Color sixMinesAroundOpenTile = new Color(0, 128, 128, 255);
        public static readonly Color sevenMinesAroundOpenTile = new Color(0, 0, 0, 255);
        public static readonly Color eightMinesAroundOpenTile = new Color(128, 128, 128, 255);

        public static string boardToStr(ref MinesweeperBoard board)
        {
            string boardStr = ""; // board is represented as 1's and 0's, with 1's being mines and 0's being safe tiles
            for (int y = 0; y < board.GetVerticalTiles(); y++)
            {
                for (int x = 0; x < board.GetHorizontalTiles(); x++)// goes through each row
                {
                    boardStr += board.GetBoard()[x][y].cellType;
                }
            }

            return boardStr;
        }

        public static string boardToStr(ref Cell[][] boardCells)
        {
            string boardStr = ""; // board is represented as 1's and 0's, with 1's being mines and 0's being safe tiles
            for (int y = 0; y < boardCells[0].Length; y++)
            {
                for (int x = 0; x < boardCells.Length; x++)// goes through each row
                {
                    boardStr += boardCells[x][y].cellType;
                }
            }

            return boardStr;
        }

        // multiplayer stuff
        public static void AddVector2(ref Message message, Vector2 vec)
        {
            message.AddFloat(vec.X);
            message.AddFloat(vec.Y);
        }

        public static Vector2 GetVector2(ref Message message)
        {
            return new Vector2(message.GetFloat(), message.GetFloat());
        }
    }
}
