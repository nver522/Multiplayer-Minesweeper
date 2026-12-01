using Multiplayer_Minesweeper.Scenes;
using Raylib_cs;
using Riptide;
using System.Numerics;
using static Multiplayer_Minesweeper.Minesweeper.MinesweeperTools;

namespace Multiplayer_Minesweeper.Minesweeper
{
    public class MinesweeperBoard
    {
        private static bool alreadyInit = false;
        private static bool alreadyUnInit = false;

        private int windowWidth;
        private int windowHeight;

        private int horizontalTiles;
        private int verticalTiles;
        private int mines;
        public int closedNonMineTiles;
        public int flaggedTiles;
        private Cell[][] boardCells;
        private Rectangle outlineRect; // outline of board

        private Vector2 holdLeftClickedTilePos;  // this is to replicate minesweeper's way of doing something when the player holds click down on a mine
        private Vector2 holdRightClickedTilePos; // the positions are relative to the positions in the boardCells array
                                                 // the right click one is when holding right click on mines with flags and do the flag reveal thing (its called chording)

        public bool gameWon;
        public bool gameLost;
        private bool openedFirstTile;

        private bool isMultiplayer;
        public Vector2 mousePosition;
        public bool leftMouseButtonReleased;
        public bool rightMouseButtonReleased;
        public List<KeyValuePair<Vector2, int>> affectedTiles; // 0 - ifOpenedTile, 1 - ifChordedTile, 2 - ifFlaggedTile

        public const int tileWidth = 28;
        private static Texture2D closedTileTexture;
        private static Texture2D flaggedTileTexture;
        private static Texture2D mineTileTexture;
        private static Texture2D incorrectFlagTexture;
        private static readonly Color openTileColor = new Color(192, 192, 192, 255);

        public static Music music;
        public static Sound winSound;
        public static Sound loseSound;

        public MinesweeperBoard(int horizontalTiles, int verticalTiles, int numMines, bool isMultiplayer = false, string boardStr = "")
        {
            this.isMultiplayer = isMultiplayer;

            windowWidth = Game.WINDOW_WIDTH;   // used for centering board
            windowHeight = Game.WINDOW_HEIGHT;

            holdLeftClickedTilePos = new Vector2(-1, -1);
            holdRightClickedTilePos = new Vector2(-1, -1);

            if (numMines > horizontalTiles * verticalTiles)
                numMines = horizontalTiles * verticalTiles;

            GenerateBoard(horizontalTiles, verticalTiles, numMines, false, boardStr);

            if (!alreadyInit) // if stuff isn't initalized when making new board, call Init() to initalize stuff
            {
                Init();
                alreadyInit = true;
            }

            Raylib.PlayMusicStream(music);

            if (isMultiplayer)
            {
                leftMouseButtonReleased = false;
                rightMouseButtonReleased = false;
                mousePosition = new Vector2(0, 0);
                affectedTiles = new List<KeyValuePair<Vector2, int>>();
            }
        }

        public static void Init()
        {
            if (alreadyInit) // if already initalized
                return;

            alreadyInit = true;
            alreadyUnInit = false;

            closedTileTexture = Raylib.LoadTexture("assets\\closed_tile.png");
            flaggedTileTexture = Raylib.LoadTexture("assets\\flagged_tile.png");
            mineTileTexture = Raylib.LoadTexture("assets\\mine_tile.png");
            incorrectFlagTexture = Raylib.LoadTexture("assets\\not_flag_tile.png");

            music = Raylib.LoadMusicStream("assets\\music.mp3");
            music.Looping = true;

            winSound = Raylib.LoadSound("assets\\win.mp3");
            loseSound = Raylib.LoadSound("assets\\lose.mp3");
        }

        public static void UnInit()
        {
            if (alreadyUnInit) // if already uninitalized
                return;

            alreadyInit = false;
            alreadyUnInit = true;

            Raylib.StopMusicStream(music);
            Raylib.StopSound(winSound);
            Raylib.StopSound(loseSound);

            Raylib.UnloadTexture(closedTileTexture);
            Raylib.UnloadTexture(flaggedTileTexture);
            Raylib.UnloadTexture(mineTileTexture);
            Raylib.UnloadTexture(incorrectFlagTexture);

            Raylib.UnloadMusicStream(music);
            Raylib.UnloadSound(winSound);
            Raylib.UnloadSound(loseSound);
        }

        private void GenerateBoard(int horizontalTiles, int verticalTiles, int mines, bool regenerating = false, string boardStr = "")
        {
            this.horizontalTiles = horizontalTiles;
            this.verticalTiles = verticalTiles;
            this.mines = mines;

            if (!regenerating)
                flaggedTiles = 0;

            gameWon = false;
            gameLost = false;
            openedFirstTile = false;

            closedNonMineTiles = horizontalTiles * verticalTiles - mines;

            boardCells = new Cell[horizontalTiles][];

            for (int x = 0; x < horizontalTiles; x++)
            {
                boardCells[x] = new Cell[verticalTiles];
            }

            for (int x = 0; x < horizontalTiles; x++)
            {
                for (int y = 0; y < verticalTiles; y++)
                {
                    if (regenerating && boardCells[x][y].cellType == (int)CellType.FlaggedMine)
                        boardCells[x][y].cellType = (int)CellType.FlaggedNothing;

                    boardCells[x][y].cellType = (int)CellType.Closed;
                    boardCells[x][y].position = new Vector2(
                        ((windowWidth - (tileWidth * horizontalTiles - 5)) / 2) + (x * tileWidth) + 5 + x,
                        ((windowHeight - (tileWidth * verticalTiles - 5)) / 2) + (y * tileWidth) + 5 + y);

                    boardCells[x][y].cellMultiplayerState = 0;
                }
            }

            if (mines > horizontalTiles * verticalTiles)
            {
                mines = horizontalTiles * verticalTiles;
            }

            if (boardStr == "")
            {
                int tempMines = mines;
                Random random = new Random();
                while (tempMines > 0)
                {
                    int randomX = random.Next(horizontalTiles);
                    int randomY = random.Next(verticalTiles);
                
                    if (boardCells[randomX][randomY].cellType != (int)CellType.ClosedMine)
                    {
                        boardCells[randomX][randomY].cellType = (int)CellType.ClosedMine;
                        tempMines--;

                        if (regenerating && boardCells[randomX][randomY].cellType == (int)CellType.FlaggedNothing)
                            boardCells[randomX][randomY].cellType = (int)CellType.FlaggedMine;
                    }
                }
            }
            else
            {
                for (int y = 0; y < verticalTiles; y++)
                {
                    for (int x = 0; x < horizontalTiles; x++)
                    {
                        int cell = Convert.ToInt32(boardStr.Substring(x + y * horizontalTiles, 1));

                        boardCells[x][y].cellType = cell;

                        if (cell == (int)CellType.FlaggedNothing ||
                            cell == (int)CellType.FlaggedMine)
                            flaggedTiles++;

                        if (cell == (int)CellType.Open)
                            closedNonMineTiles--;
                    }
                }
            }

            outlineRect = new Rectangle(
                (windowWidth - (tileWidth * horizontalTiles - 5)) / 2,    // tile image is 28 x 28
                (windowHeight - (tileWidth * verticalTiles - 5)) / 2,      // 5 is outline thickness
                tileWidth * horizontalTiles + 10 + (horizontalTiles - 1),
                tileWidth * verticalTiles + 10 + (verticalTiles - 1));
        }

        private void RegenerateAndSendBoard()
        {
            GenerateBoard(horizontalTiles, verticalTiles, mines, true);

            if (isMultiplayer && MinesweeperNetworking.isHost)
            {
                Message startMessage = Message.Create(MessageSendMode.Reliable, MinesweeperNetworking.ToClientMessage.StartGame);
                startMessage.AddBool(true);
                startMessage.AddInt(WaitingMenu.horizontalTiles);
                startMessage.AddInt(WaitingMenu.verticalTiles);
                startMessage.AddInt(WaitingMenu.numberOfMines);
                startMessage.AddString(boardToStr(ref boardCells));

                MinesweeperNetworking.server.Send(startMessage);
            }
        }

        public void DrawBoard()
        {
            Raylib.DrawRectangleLinesEx(outlineRect, 5, Color.DarkGray); // outline

            for (int x = 0; x < boardCells.Length; x++) // x and y pos start at distance to outline + 5 (5 is outline thickness)
            {
                for (int y = 0; y < verticalTiles; y++)
                {
                    int cellType = boardCells[x][y].cellType;
                    int cellMultiplayerState = boardCells[x][y].cellMultiplayerState;

                    if (isMultiplayer && !MinesweeperNetworking.isHost && cellMultiplayerState != 0)
                    {
                        if (cellMultiplayerState == (int)CellMultiplayerState.WaitingForOpen) // waiting for open
                        {
                            DrawOpenTile((int)boardCells[x][y].position.X, (int)boardCells[x][y].position.Y); // to highlight tile as if it was clicked on
                        }
                        else if (cellMultiplayerState == (int)CellMultiplayerState.WaitingForChord) // waiting for chord
                        {
                            DrawOpenTile((int)boardCells[x][y].position.X, (int)boardCells[x][y].position.Y); // to draw the background of the cell
                            DrawNumberOnTile(x, y); // to draw number on tile
                            HighlightSurroundingTiles(x, y, true);
                        }
                        else if (cellMultiplayerState == (int)CellMultiplayerState.WaitingForFlag) // waiting for flag
                        {
                            Raylib.DrawTexture(                    // draw flagged tile texture
                                flaggedTileTexture,
                                (int)boardCells[x][y].position.X,
                                (int)boardCells[x][y].position.Y,
                                Color.White);
                        }

                        continue;
                    }

                    if (cellType == (int)CellType.Closed || cellType == (int)CellType.ClosedMine)
                    {
                        if ((holdRightClickedTilePos.X != -1 && holdRightClickedTilePos.Y != -1) &&        // check if holding right click on a tile
                            ((x == holdRightClickedTilePos.X + 1 && y == holdRightClickedTilePos.Y - 1) || // top right
                            (x == holdRightClickedTilePos.X + 1 && y == holdRightClickedTilePos.Y) ||      // right
                            (x == holdRightClickedTilePos.X + 1 && y == holdRightClickedTilePos.Y + 1) ||  // bottom right
                            (x == holdRightClickedTilePos.X && y == holdRightClickedTilePos.Y + 1)))       // bottom
                            continue;  // this prevents drawing a closed tile on top of affected tile shown by holding right click

                        if (holdLeftClickedTilePos.X == x && holdLeftClickedTilePos.Y == y) // holding left click on tile makes it look like the tile is clicked on
                        {
                            DrawOpenTile((int)boardCells[x][y].position.X, (int)boardCells[x][y].position.Y);
                        }
                        else
                        {
                            if ((x != 0 && y != verticalTiles - 1 && boardCells[x - 1][y + 1].cellMultiplayerState == (int)CellMultiplayerState.WaitingForChord) ||
                                (x != 0 && boardCells[x - 1][y].cellMultiplayerState == (int)CellMultiplayerState.WaitingForChord) ||
                                (x != 0 && y != 0 && boardCells[x - 1][y - 1].cellMultiplayerState == (int)CellMultiplayerState.WaitingForChord) ||
                                (y != 0 && boardCells[x][y - 1].cellMultiplayerState == (int)CellMultiplayerState.WaitingForChord))
                            {
                                continue; // if tile is part of a tile that is waiting to be chorded, this prevents drawing over tiles that are supposed to be highlighted
                            }

                            Raylib.DrawTexture(                    // draw closed tile texture
                                closedTileTexture,
                                (int)boardCells[x][y].position.X,
                                (int)boardCells[x][y].position.Y,
                                Color.White);
                        }
                    }
                    else if (cellType == (int)CellType.Open)
                    {
                        DrawOpenTile((int)boardCells[x][y].position.X, (int)boardCells[x][y].position.Y);

                        HighlightSurroundingTiles(x, y);
                        DrawNumberOnTile(x, y);
                    }
                    else if (cellType == (int)CellType.FlaggedMine || cellType == (int)CellType.FlaggedNothing)
                    {
                        Raylib.DrawTexture(                    // draw flagged tile texture
                            flaggedTileTexture,
                            (int)boardCells[x][y].position.X,
                            (int)boardCells[x][y].position.Y,
                            Color.White);
                    }
                    else if (cellType == (int)CellType.OpenedMine)
                    {
                        Raylib.DrawTexture(                    // draw opened mine tile texture
                            mineTileTexture,
                            (int)boardCells[x][y].position.X,
                            (int)boardCells[x][y].position.Y,
                            Color.White);
                    }
                    else if (cellType == (int)CellType.IncorrectFlag_Missing)
                    {
                        Raylib.DrawTexture(                    // draw missing flag tile texture
                            mineTileTexture,                   // tile for when player loses game and there was not flag at mine tile
                            (int)boardCells[x][y].position.X,
                            (int)boardCells[x][y].position.Y,
                            Color.White);
                    }
                    else if (cellType == (int)CellType.IncorrectFlag_Nothing)
                    {
                        Raylib.DrawTexture(                    // draw incorrect flag tile texture
                            incorrectFlagTexture,              // tile for when player loses game and there was not mine at flagged tile
                            (int)boardCells[x][y].position.X,
                            (int)boardCells[x][y].position.Y,
                            Color.White);
                    }
                }
            }
        }

        public void UpdateBoard()
        {
            HandleInput();

            if (!gameWon && !gameLost)
            {
                int gameState = CheckIfWin(); // check the board every frame to see if board is in winning, losing, or neither state
                if (gameState == 1)
                {
                    gameLost = true;
                    Raylib.StopMusicStream(music);
                    Raylib.PlaySound(loseSound);
                }
                else if (gameState == 2)
                {
                    gameWon = true;
                    Raylib.StopMusicStream(music);
                    Raylib.PlaySound(winSound);
                    flaggedTiles = mines; // the CheckIfWin function automatically flags all mines if the game is won and there are mines not flagged,
                }                         // there might be mines were not flagged when the function was called, and this makes sure flaggedTiles is updated
            }

            if (isMultiplayer)
            {
                SendMultiplayerData();
            }

            Raylib.UpdateMusicStream(music);

            CheckIfResize();

            // implement flag count on the left (maybe?)
        }

        private void HandleInput()
        {
            Vector2 cellPos = MouseOverTile();

            if (isMultiplayer && !MinesweeperNetworking.isHost) // what client sends to server
            {
                mousePosition = Raylib.GetMousePosition();
            }

            if (gameWon || gameLost) // don't take in input if game lost
                return;

            if (cellPos.X == -1 && cellPos.Y == -1) // if cell is not over tile
            {
                HighlightTile(MouseButton.Back, 0, 0, true); // unhighlight tile
                return;
            }

            if (Raylib.IsMouseButtonDown(MouseButton.Left))
            {
                HighlightTile(MouseButton.Left, (int)cellPos.X, (int)cellPos.Y);
            }
            else if (Raylib.IsMouseButtonReleased(MouseButton.Left))
            {
                HighlightTile(MouseButton.Back, 0, 0, true); // unhighlight tile

                leftMouseButtonReleased = true;

                if (CanOpenTile(cellPos))
                {
                    if (!isMultiplayer) // if it is singleplayer
                    {
                        OpenTile((int)cellPos.X, (int)cellPos.Y);
                    }
                    else // if it is multiplayer
                    {
                        if (MinesweeperNetworking.isHost) // if the player is a host
                        {
                            OpenTile((int)cellPos.X, (int)cellPos.Y);
                            affectedTiles.Add(new KeyValuePair<Vector2, int>(cellPos, 0));
                        }
                        else if (!MinesweeperNetworking.isHost) // if the player is a client
                        {
                            boardCells[(int)cellPos.X][(int)cellPos.Y].cellMultiplayerState = (int)CellMultiplayerState.WaitingForOpen;
                        }
                    }
                }

                holdLeftClickedTilePos.X = -1;
                holdLeftClickedTilePos.Y = -1;
                holdRightClickedTilePos.X = -1;
                holdRightClickedTilePos.Y = -1;
            }
            else if (Raylib.IsMouseButtonDown(MouseButton.Right))
            {
                HighlightTile(MouseButton.Right, (int)cellPos.X, (int)cellPos.Y);
            }
            else if (Raylib.IsMouseButtonReleased(MouseButton.Right))
            {
                HighlightTile(MouseButton.Back, 0, 0, true); // unhighlight tile

                rightMouseButtonReleased = true;

                if (CanChordTile(cellPos))
                {
                    if (!isMultiplayer)
                    {
                        ChordTile((int)cellPos.X, (int)cellPos.Y);
                    }
                    else
                    {
                        if (MinesweeperNetworking.isHost)
                        {
                            ChordTile((int)cellPos.X, (int)cellPos.Y);
                            affectedTiles.Add(new KeyValuePair<Vector2, int>(cellPos, 1));
                        }
                        else if (!MinesweeperNetworking.isHost)
                        {
                            boardCells[(int)cellPos.X][(int)cellPos.Y].cellMultiplayerState = (int)CellMultiplayerState.WaitingForChord;
                        }
                    }
                }
                else if (CanFlagTile(cellPos))
                {
                    if (!isMultiplayer)
                    {
                        FlagTile((int)cellPos.X, (int)cellPos.Y); // 1 is returned if flag is set, while -1 is returned if flag is removed
                    }
                    else
                    {
                        if (MinesweeperNetworking.isHost)
                        {
                            FlagTile((int)cellPos.X, (int)cellPos.Y); // 1 is returned if flag is set, while -1 is returned if flag is removed
                            affectedTiles.Add(new KeyValuePair<Vector2, int>(cellPos, 2));
                        }
                        else if (!MinesweeperNetworking.isHost)
                        {
                            boardCells[(int)cellPos.X][(int)cellPos.Y].cellMultiplayerState = (int)CellMultiplayerState.WaitingForFlag;
                        }
                    }
                }
            }
        }

        public void OpenTile(int x, int y)
        {
            if ((!isMultiplayer || (isMultiplayer && MinesweeperNetworking.isHost)) && !openedFirstTile) // if playing single player or if multiplayer and the player is a host
            {
                if (boardCells[x][y].cellType == (int)CellType.ClosedMine && closedNonMineTiles != 0) // if there are open tiles
                {
                    while (boardCells[x][y].cellType == (int)CellType.ClosedMine) // if tile clicked on is a mine
                    {
                        RegenerateAndSendBoard(); // if player clicks on a mine when no other tiles are opened
                    }
                }
            }

            openedFirstTile = true;
            closedNonMineTiles -= OpenBoardTile(x, y, true);
        }

        private int OpenBoardTile(int x, int y, bool first) // opens tile, first is used to show if the method is on its first iteration because it is recursive
                                                            // first makes it so the method wont open mines when it is recursively opening tiles
                                                            // the return value is the number of non mine tiles opened
                                                            // returns -1 if the game is lost
        {
            // Check if the coordinates are within the grid bounds
            if (x < 0 || x >= boardCells.Length || y < 0 || y >= boardCells[0].Length)
            {
                return 0;
            }

            if (boardCells[x][y].cellType == (int)CellType.ClosedMine && first == true) // if player tries to open mine
            {
                boardCells[x][y].cellType = (int)CellType.OpenedMine;
                return 0;
            }

            if (boardCells[x][y].cellType != (int)CellType.Closed) // if tile is not a closed tile, don't open tile
                return 0;

            boardCells[x][y].cellType = (int)CellType.Open;

            // If there are no mines around, open all adjacent tiles
            if (CountMines(x, y) == 0)
            {
                int count = 1; // count the current tile
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        if (dx == 0 && dy == 0) continue; // skip the current tile if it is tile that was passed into function

                        count += OpenBoardTile(x + dx, y + dy, false);
                    }
                }
                return count;
            }

            // Return 1 if the tile was a safe tile and it was opened
            return 1;
        }

        public void ChordTile(int x, int y)
        {
            closedNonMineTiles -= ChordBoardTile(x, y);
        }

        private int ChordBoardTile(int x, int y)    // in minesweeper, chording is when you middle click on a tile with flags on all of the mines around it,
                                                                                   // and all of the other tiles around that tile that arent mines are opened
                                                                                   // if the flags are in the incorrect spots, the mines are opened and the player loses the game
                                                                                   // returns total number of opened tiles
        {
            if (CountFlags(x, y) == 0 || (CountFlags(x, y) != CountMines(x, y)))
            {
                return 0; // do nothing because if there are no flags or if there are not enough flags, you cant chord tile
            }

            int minesAroundTile = CountMines(x, y);
            bool incorrectFlagsFound = false;
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0)
                        continue; // skip the current tile

                    int neighborX = x + dx;
                    int neighborY = y + dy;

                    if (neighborX >= 0 && neighborX < boardCells.Length &&
                        neighborY >= 0 && neighborY < boardCells[0].Length)
                    {
                        if (boardCells[neighborX][neighborY].cellType == (int)CellType.FlaggedMine)
                        {
                            minesAroundTile--;
                        }
                        else if (boardCells[neighborX][neighborY].cellType == (int)CellType.FlaggedNothing) // if a safe tile was flagged
                        {
                            incorrectFlagsFound = true;
                            boardCells[neighborX][neighborY].cellType = (int)CellType.IncorrectFlag_Nothing;
                        }
                        else if (boardCells[neighborX][neighborY].cellType == (int)CellType.ClosedMine) // if a mine wasn't flagged
                        {
                            incorrectFlagsFound = true;
                            boardCells[neighborX][neighborY].cellType = (int)CellType.IncorrectFlag_Missing;
                        }
                    }
                }
            }

            if (incorrectFlagsFound == true)
            {
                return 0; // don't continue because the game ends because player chorded tile with incorrect flags
            }

            int totalOpenedTiles = 0;
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0)
                        continue; // skip the current tile

                    int neighborX = x + dx;
                    int neighborY = y + dy;

                    if (neighborX >= 0 && neighborX < boardCells.Length &&
                        neighborY >= 0 && neighborY < boardCells[0].Length)
                    {
                        if (boardCells[neighborX][neighborY].cellType == (int)CellType.Closed) // open safe tiles around chorded tile
                        {
                            totalOpenedTiles += OpenBoardTile(neighborX, neighborY, true); // always opens safe tile (not a mine)
                        }
                    }
                }
            }

            return totalOpenedTiles;
        }

        public void FlagTile(int x, int y)
        {
            flaggedTiles += FlagBoardTile(x, y);
        }

        private int FlagBoardTile(int x, int y) // returns 1 if a flag is set, and return -1 if a flag is removed
        {
            if (boardCells[x][y].cellType == (int)CellType.FlaggedMine) // flag and unflag tiles, respectively
            {
                boardCells[x][y].cellType = (int)CellType.ClosedMine;
                return -1;
            }
            else if (boardCells[x][y].cellType == (int)CellType.ClosedMine)
            {
                boardCells[x][y].cellType = (int)CellType.FlaggedMine;
                return 1;
            }
            else if (boardCells[x][y].cellType == (int)CellType.FlaggedNothing)
            {
                boardCells[x][y].cellType = (int)CellType.Closed;
                return -1;
            }
            else if (boardCells[x][y].cellType == (int)CellType.Closed)
            {
                boardCells[x][y].cellType = (int)CellType.FlaggedNothing;
                return 1;
            }

            return 0; // if tile is not flag or flaggable tile (this shouldn't be returned)
        }

        public int CountMines(int x, int y)
        {
            int numMines = 0;
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0)
                        continue; // skip the current tile if it is the input tile

                    int neighborX = x + dx;
                    int neighborY = y + dy;

                    if (neighborX >= 0 && neighborX < horizontalTiles &&
                        neighborY >= 0 && neighborY < verticalTiles)
                    {
                        if (boardCells[neighborX][neighborY].cellType == (int)CellType.ClosedMine ||
                            boardCells[neighborX][neighborY].cellType == (int)CellType.OpenedMine ||
                            boardCells[neighborX][neighborY].cellType == (int)CellType.FlaggedMine ||
                            boardCells[neighborX][neighborY].cellType == (int)CellType.IncorrectFlag_Missing)
                        {
                            numMines++;
                        }
                    }
                }
            }

            return numMines;
        }

        public int CountFlags(int x, int y)
        {
            int numFlags = 0;
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0)
                        continue; // skip the current tile if it is the input tile

                    int neighborX = x + dx;
                    int neighborY = y + dy;

                    if (neighborX >= 0 && neighborX < boardCells.Length &&
                        neighborY >= 0 && neighborY < boardCells[0].Length)
                    {
                        if (boardCells[neighborX][neighborY].cellType == (int)CellType.FlaggedNothing || boardCells[neighborX][neighborY].cellType == (int)CellType.FlaggedMine)
                        {
                            numFlags++;
                        }
                    }
                }
            }

            return numFlags;
        }

        public int CheckIfWin() // 0 nothing, 1 lose, 2 win
        {
            for (int x = 0; x < boardCells.Length; x++)
            {
                for (int y = 0; y < boardCells[0].Length; y++)
                {
                    if (boardCells[x][y].cellType == (int)CellType.OpenedMine ||
                        boardCells[x][y].cellType == (int)CellType.IncorrectFlag_Missing ||
                        boardCells[x][y].cellType == (int)CellType.IncorrectFlag_Nothing)
                    {
                        ShowAllMines();
                        return 1;
                    }
                }
            }

            if (closedNonMineTiles == 0) // no other tiles were found so the game is won
            {
                MarkAllMines();
                return 2; // game is won
            }

            return 0; // game has not been won or lost
        }

        public bool CanOpenTile(Vector2 tilePos)
        {
            return boardCells[(int)tilePos.X][(int)tilePos.Y].cellType == (int)CellType.Closed ||
                   boardCells[(int)tilePos.X][(int)tilePos.Y].cellType == (int)CellType.ClosedMine;
        }

        public bool CanChordTile(Vector2 tilePos)
        {
            return boardCells[(int)tilePos.X][(int)tilePos.Y].cellType == (int)CellType.Open;
        }

        public bool CanFlagTile(Vector2 tilePos)
        {
            return boardCells[(int)tilePos.X][(int)tilePos.Y].cellType == (int)CellType.Closed ||
                   boardCells[(int)tilePos.X][(int)tilePos.Y].cellType == (int)CellType.ClosedMine ||
                   boardCells[(int)tilePos.X][(int)tilePos.Y].cellType == (int)CellType.FlaggedNothing ||
                   boardCells[(int)tilePos.X][(int)tilePos.Y].cellType == (int)CellType.FlaggedMine;
        }

        public void MarkAllMines() // this is called when game is won to mark all of the mines if only mines are left
        {
            for (int x = 0; x < boardCells.Length; x++)
            {
                for (int y = 0; y < boardCells[0].Length; y++)
                {
                    if (boardCells[x][y].cellType == (int)CellType.ClosedMine)
                    {
                        boardCells[x][y].cellType = (int)CellType.FlaggedMine;
                    }
                }
            }
        }

        public void ShowAllMines() // this is called when game is lost to show all of the mines
        {
            for (int x = 0; x < boardCells.Length; x++)
            {
                for (int y = 0; y < boardCells[0].Length; y++)
                {
                    if (boardCells[x][y].cellType == (int)CellType.ClosedMine || boardCells[x][y].cellType == (int)CellType.FlaggedMine)
                    {
                        boardCells[x][y].cellType = (int)CellType.OpenedMine;
                    }
                    else if (boardCells[x][y].cellType == (int)CellType.FlaggedNothing)
                    {
                        boardCells[x][y].cellType = (int)CellType.IncorrectFlag_Nothing;
                    }
                }
            }
        }

        private void DrawNumberOnTile(int x, int y)
        {
            int numMines = CountMines(x, y);

            int fontSize = 18;
            switch (numMines)
            {
                case 1:
                    Raylib.DrawText("1", (int)(boardCells[x][y].position.X + 12 - Raylib.MeasureText("1", fontSize) / 2), (int)(boardCells[x][y].position.Y + 6), fontSize, MinesweeperTools.oneMineAroundOpenTile); break;
                case 2:
                    Raylib.DrawText("2", (int)(boardCells[x][y].position.X + 12 - Raylib.MeasureText("2", fontSize) / 2), (int)(boardCells[x][y].position.Y + 6), fontSize, MinesweeperTools.twoMinesAroundOpenTile); break;
                case 3:
                    Raylib.DrawText("3", (int)(boardCells[x][y].position.X + 12 - Raylib.MeasureText("3", fontSize) / 2), (int)(boardCells[x][y].position.Y + 6), fontSize, MinesweeperTools.threeMinesAroundOpenTile); break;
                case 4:
                    Raylib.DrawText("4", (int)(boardCells[x][y].position.X + 12 - Raylib.MeasureText("4", fontSize) / 2), (int)(boardCells[x][y].position.Y + 6), fontSize, MinesweeperTools.fourMinesAroundOpenTile); break;
                case 5:
                    Raylib.DrawText("5", (int)(boardCells[x][y].position.X + 12 - Raylib.MeasureText("5", fontSize) / 2), (int)(boardCells[x][y].position.Y + 6), fontSize, MinesweeperTools.fiveMinesAroundOpenTile); break;
                case 6:
                    Raylib.DrawText("6", (int)(boardCells[x][y].position.X + 12 - Raylib.MeasureText("6", fontSize) / 2), (int)(boardCells[x][y].position.Y + 6), fontSize, MinesweeperTools.sixMinesAroundOpenTile); break;
                case 7:
                    Raylib.DrawText("7", (int)(boardCells[x][y].position.X + 12 - Raylib.MeasureText("7", fontSize) / 2), (int)(boardCells[x][y].position.Y + 6), fontSize, MinesweeperTools.sevenMinesAroundOpenTile); break;
                case 8:
                    Raylib.DrawText("8", (int)(boardCells[x][y].position.X + 12 - Raylib.MeasureText("8", fontSize) / 2), (int)(boardCells[x][y].position.Y + 6), fontSize, MinesweeperTools.eightMinesAroundOpenTile); break;
            }
        }

        private void DrawOpenTile(int x, int y)
        {
            Raylib.DrawRectangle(
                x,
                y,
                tileWidth,
                tileWidth,
                openTileColor);
        }

        private void HighlightTile(MouseButton mouseButton, int tileX, int tileY, bool unHighlightTile = false) // highlights tile based on mouse button down
                                                                                                                // this is to make it so it feels like you're doing something when you hold click like in minesweeper
        {
            if (unHighlightTile)
            {
                holdLeftClickedTilePos.X = -1;
                holdLeftClickedTilePos.Y = -1;
                holdRightClickedTilePos.X = -1;
                holdRightClickedTilePos.Y = -1;
                return;
            }

            bool foundTile = false;
            if (mouseButton == MouseButton.Left)
            {
                if (boardCells[tileX][tileY].cellType == (int)CellType.Closed ||
                    boardCells[tileX][tileY].cellType == (int)CellType.ClosedMine)
                {
                    holdLeftClickedTilePos.X = tileX;
                    holdLeftClickedTilePos.Y = tileY;
                    foundTile = true;
                }

                if (!foundTile)
                {
                    holdLeftClickedTilePos.X = -1;
                    holdLeftClickedTilePos.Y = -1;
                }

                holdRightClickedTilePos.X = -1;
                holdRightClickedTilePos.Y = -1;
            }
            else if (mouseButton == MouseButton.Right)
            {
                if ((boardCells[tileX][tileY].cellType == (int)CellType.Open))
                {
                    holdRightClickedTilePos.X = tileX;
                    holdRightClickedTilePos.Y = tileY;
                    foundTile = true;
                }

                if (!foundTile)
                {
                    holdRightClickedTilePos.X = -1;
                    holdRightClickedTilePos.Y = -1;
                }

                holdLeftClickedTilePos.X = -1;
                holdLeftClickedTilePos.Y = -1;
            }
        }

        private void HighlightSurroundingTiles(int x, int y, bool bypassMousePos = false) // bypassMousePos is used for when a player who joined is chording a tile to hold the open tile texture to make it not flicker
        {
            if ((holdRightClickedTilePos.X == x && holdRightClickedTilePos.Y == y) || bypassMousePos == true) // show affected tiles when hold right click on open tile
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        if (dx == 0 && dy == 0)
                            continue; // skip the current tile

                        int neighborX = x + dx;
                        int neighborY = y + dy;

                        if (neighborX >= 0 && neighborX < horizontalTiles &&
                            neighborY >= 0 && neighborY < verticalTiles)
                        {
                            if (boardCells[neighborX][neighborY].cellType == (int)CellType.Closed ||
                                boardCells[neighborX][neighborY].cellType == (int)CellType.ClosedMine)
                            {
                                Raylib.DrawRectangle(
                                    (int)boardCells[neighborX][neighborY].position.X,
                                    (int)boardCells[neighborX][neighborY].position.Y,
                                    tileWidth,
                                    tileWidth,
                                    openTileColor);
                            }
                        }
                    }
                }
            }
        }

        public Vector2 MouseOverTile(bool passMousePos = false, int mouseX = -1, int mouseY = -1) // returns -1, -1 if mouse is not over tile
        {
            Vector2 cellPos = new Vector2(-1, -1); // the positions are relative to the positions in the boardCells array
            Vector2 mousePos = Raylib.GetMousePosition();

            for (int x = 0; x < boardCells.Length; x++)
            {
                for (int y = 0; y < boardCells[0].Length; y++) // check if current mouse position is on a tile
                {
                    if (!passMousePos)
                    {
                        if (mousePos.X >= boardCells[x][y].position.X && mousePos.X < boardCells[x][y].position.X + tileWidth + 1 && // + 1 because of outline between tiles
                            mousePos.Y >= boardCells[x][y].position.Y && mousePos.Y < boardCells[x][y].position.Y + tileWidth + 1)
                        {
                            cellPos.X = x;
                            cellPos.Y = y;
                        }
                    }
                    else
                    {
                        if (mouseX >= boardCells[x][y].position.X && mouseX < boardCells[x][y].position.X + tileWidth + 1 &&
                            mouseY >= boardCells[x][y].position.Y && mouseY < boardCells[x][y].position.Y + tileWidth + 1)
                        {
                            cellPos.X = x;
                            cellPos.Y = y;
                        }
                    }
                }
            }

            return cellPos;
        }

        private void SendMultiplayerData()
        {
            if (MinesweeperNetworking.isHost) // if host
            {
                if (!MinesweeperNetworking.server.IsConnected)
                    return;

                Message unreliableGameData = Message.Create(MessageSendMode.Unreliable, MinesweeperNetworking.ToClientMessage.GameData);

                // Vector2 hostMousePos = Raylib.GetMousePosition();
                // hostMousePos.X = (int)((Raylib.GetScreenWidth() * hostMousePos.X) / 1200); // normalize screen coordinates if width and height of window is changed
                // hostMousePos.Y = (int)((Raylib.GetScreenHeight() * hostMousePos.Y) / 800);

                unreliableGameData.AddInt(MinesweeperNetworking.playerMousePositions.Count);

                foreach (var mousePosDict in MinesweeperNetworking.playerMousePositions)
                {
                    unreliableGameData.AddUInt(mousePosDict.Key);
                    MinesweeperTools.AddVector2(ref unreliableGameData, mousePosDict.Value);
                }

                MinesweeperNetworking.server.Send(unreliableGameData);



                if (affectedTiles.Count == 0) // if no changes to board state
                    return;

                foreach (KeyValuePair<Vector2, int> affectedTile in affectedTiles)
                {
                    Message reliableGameData = Message.Create(MessageSendMode.Reliable, MinesweeperNetworking.ToClientMessage.ImportantGameData);

                    MinesweeperTools.AddVector2(ref reliableGameData, affectedTile.Key);

                    reliableGameData.AddBool(affectedTile.Value == 0);
                    reliableGameData.AddBool(affectedTile.Value == 1);
                    reliableGameData.AddBool(affectedTile.Value == 2);

                    MinesweeperNetworking.server.Send(reliableGameData);
                }

                affectedTiles.Clear();
            }
            else if (!MinesweeperNetworking.isHost)
            {
                if (!MinesweeperNetworking.client.IsConnected)
                    return;

                Message message = Message.Create(MessageSendMode.Unreliable, MinesweeperNetworking.ToHostMessage.GameData);

                // mousePosition.X = (int)((Raylib.GetScreenWidth() * mousePosition.X) / 1200); // normalize screen coordinates if width and height of window is changed
                // mousePosition.Y = (int)((Raylib.GetScreenHeight() * mousePosition.Y) / 800);

                AddVector2(ref message, mousePosition);
                message.AddBool(leftMouseButtonReleased);
                message.AddBool(rightMouseButtonReleased);

                leftMouseButtonReleased = false;
                rightMouseButtonReleased = false; // reset variables

                MinesweeperNetworking.client.Send(message);
            }
        }

        private void CheckIfResize()
        {
            int tempWidth = Raylib.GetScreenWidth();
            int tempHeight = Raylib.GetScreenHeight();
            bool widthChanged = windowWidth != tempWidth;
            bool heightChanged = windowHeight != tempHeight;

            if (widthChanged)
            {
                outlineRect.X = (tempWidth - (tileWidth * horizontalTiles - 5)) / 2;
            }
            if (heightChanged)
            {
                outlineRect.Y = (tempHeight - (tileWidth * verticalTiles - 5)) / 2;
            }

            if (widthChanged || heightChanged)
            {
                for (int x = 0; x < horizontalTiles; x++)
                {
                    for (int y = 0; y < verticalTiles; y++)
                    {
                        if (x == 0 && y == 0)
                        {
                            if (widthChanged)
                            {
                                boardCells[x][y].position.X = outlineRect.X + 5;
                            }
                            else if (heightChanged)
                            {
                                boardCells[x][y].position.Y = outlineRect.Y + 5;
                            }
                        }
                        else
                        {
                            if (widthChanged)
                            {
                                boardCells[x][y].position.X = boardCells[0][0].position.X + (tileWidth * x) + x; // + x because of the 1 pixel outline between mines
                            }
                            else if (heightChanged)
                            {
                                boardCells[x][y].position.Y = boardCells[0][0].position.Y + (tileWidth * y) + y;
                            }
                        }
                    }
                }
            }

            windowWidth = tempWidth;
            windowHeight = tempHeight;
        }

        public ref Cell[][] GetBoard()
        {
            return ref boardCells;
        }

        public int GetMines()
        {
            return mines;
        }

        public int GetFlaggedTiles()
        {
            return flaggedTiles;
        }

        public int GetHorizontalTiles()
        {
            return boardCells.Length;
        }

        public int GetVerticalTiles()
        {
            return boardCells[0].Length;
        }
    }
}
