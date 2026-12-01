using System.Net;
using Riptide;
using Riptide.Utils;
using Multiplayer_Minesweeper.Scenes;
using System.Numerics;
using Raylib_cs;
using System.Runtime.CompilerServices;

namespace Multiplayer_Minesweeper.Minesweeper
{
    public static class MinesweeperNetworking
    {
        public enum ToHostMessage : ushort // message to host
        {
            Hosted = 0, // confirmation message to host to show that server was successfully hosted
            Join = 1, // client sends this when joining
            GameData = 2,
            Leave = 3 // client sends this when leaving
        };

        public enum ToClientMessage : ushort // message to client
        {
            JoinedGame = 4,
            StartGame = 5,
            GameData = 6,
            ImportantGameData = 7,
            EndGame = 8
        };

        public enum ToServerMessage : ushort // message to dedicated server
        {
            Start = 8 // start hosting game
        };

        public static bool isHost;
        public static Client? server = null; // used when player is a host
        private static string accessPassword;
        public static string gamePassword;

        public static Client? client = null; // used when player is joining a game
        public static ushort hostId;
        private static DateTime? lastJoinRequest = null; // used to prevent spamming join requests
        private static string joinPassword;
        private static Thread? connectThread = null; // used to connect to the server if the player is hosting or joining so the window doesn't hang

        public static Dictionary<uint, Vector2> playerMousePositions;
        public static List<uint> connectedClients;

        public static void InitNetworking()
        {
            RiptideLogger.Initialize(Console.WriteLine, Console.WriteLine, Console.WriteLine, Console.WriteLine, false);

            playerMousePositions = new Dictionary<uint, Vector2>();
            connectedClients = new List<uint>();
        }

        // public static void UnInitNetworking()
        // {
        //     // disconnect client
        // }

        public static void Update()
        {
            if (isHost) // host stuff
            {
                server.Update();

                if (server.IsConnected)
                {
                    UpdateHostMousePos(); // update host mouse position while server is hosted
                }

                foreach (KeyValuePair<uint, Vector2> clientMousePos in playerMousePositions)
                {
                    if (clientMousePos.Key == hostId)
                        continue;

                    bool foundId = false;
                    foreach (uint clientId in connectedClients)
                    {
                        if (clientMousePos.Key == clientId)
                        {
                            foundId = true;
                        }
                    }

                    if (!foundId)
                    {
                        playerMousePositions.Remove(clientMousePos.Key);
                    }
                }
            }
            else // player joining game stuff
            {
                client.Update();
            }
        }

        public static void StartServer(string ip, string accessPassword = "", string gamePassword = "")
        {
            server = new Client();

            playerMousePositions.Clear();
            connectedClients.Clear();

            isHost = true;

            MinesweeperNetworking.accessPassword = accessPassword;
            MinesweeperNetworking.gamePassword = gamePassword;

            server.Connected += Host_OnConnect;
            server.ClientConnected += Host_ClientConnected;
            server.Disconnected += Host_OnDisconnect;
            server.ClientDisconnected += Host_ClientDisconnected;
            server.ConnectionFailed += Host_ConnectionFailed;

            ConnectToServer(ip, isHost); // dedicated server ip
        }

        [MessageHandler((ushort)ToHostMessage.Hosted)]
        private static void Host_SuccessfulHost(Message message)
        {
            hostId = server.Id;

            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_Title].text = "Waiting for players ...";
            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_PlayerCount].hidden = false;
            WaitingMenuGui.getGuiButtons()[(int)WaitingMenuGui.GuiButton.WaitingMenu_StartGame].hidden = false;

            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_HorizontalTiles].hidden = false;
            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_VerticalTiles].hidden = false;
            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_NumberOfMines].hidden = false;
            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_HorizontalTiles].text = "Width: " + GameOptionsGui.getTextboxes()[(int)GameOptionsGui.GuiTextbox.GameOptions_HorizontalTiles].text;
            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_VerticalTiles].text = "Height: " + GameOptionsGui.getTextboxes()[(int)GameOptionsGui.GuiTextbox.GameOptions_VerticalTiles].text;
            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_NumberOfMines].text = "Mines: " + GameOptionsGui.getTextboxes()[(int)GameOptionsGui.GuiTextbox.GameOptions_NumberOfMines].text;

            WaitingMenuGui.getGuiButtons()[(int)WaitingMenuGui.GuiButton.WaitingMenu_Leave].hidden = false;
        }

        [MessageHandler((ushort)ToHostMessage.Join)]
        private static void Host_ClientJoiningGame(Message message)
        {
            uint id = message.GetUInt();

            Console.WriteLine("Client with id " + id + " successfully joined game (Host_ClientJoiningGame)");
            connectedClients.Add(id);

            Message joinMessage = Message.Create(MessageSendMode.Reliable, ToClientMessage.JoinedGame);
            joinMessage.AddUInt(id);
            joinMessage.AddUShort(hostId); // add host id to message
            joinMessage.AddInt(WaitingMenu.horizontalTiles);
            joinMessage.AddInt(WaitingMenu.verticalTiles);
            joinMessage.AddInt(WaitingMenu.numberOfMines);

            server.Send(joinMessage);

            if (Game.GetCurrentScene() == (int)Scene.MinesweeperBoardMultiplayer) // if there is a game in progress
            {
                Message startMessage = Message.Create(MessageSendMode.Reliable, ToClientMessage.StartGame);
                startMessage.AddBool(false); // not initial game start
                startMessage.AddUInt(id);
                startMessage.AddInt(MinesweeperBoardMultiplayer.GetBoard().GetHorizontalTiles());
                startMessage.AddInt(MinesweeperBoardMultiplayer.GetBoard().GetVerticalTiles());
                startMessage.AddInt(MinesweeperBoardMultiplayer.GetBoard().GetMines());
                startMessage.AddString(MinesweeperTools.boardToStr(ref MinesweeperBoardMultiplayer.GetBoard()));

                server.Send(startMessage);
            }
        }

        [MessageHandler((ushort)ToHostMessage.GameData)]
        private static void Host_ReceiveGameData(Message message)
        {
            uint id = message.GetUInt(); // id of client

            Vector2 mousePos = MinesweeperTools.GetVector2(ref message);
            bool mousePosLeftReleased = message.GetBool();
            bool mousePosRightReleased = message.GetBool();

            MinesweeperBoard board = MinesweeperBoardMultiplayer.GetBoard();
            bool foundMousePos = false; // see if mouse pos in in playerMousePositions list and it if is, change it to current mousePos, if it is not, add it to the list
            for (int i = 0; i < playerMousePositions.Count; i++)
            {
                if (playerMousePositions.ContainsKey(id)) // check if mousePosition has client ID
                {
                    playerMousePositions[id] = mousePos; // update client mousePos
                    foundMousePos = true;
                }
            }
            if (!foundMousePos)
            {
                playerMousePositions.Add(id, mousePos);
            }

            if (Game.GetCurrentScene() == (int)Scene.WaitingMenu) // exit method if in waiting menu because if in waiting menu, the only thing that is needed is mouse position
                return;

            Vector2 tilePos = board.MouseOverTile(true, (int)mousePos.X, (int)mousePos.Y);

            if (tilePos.X != -1 && tilePos.Y != -1)
            {
                if (mousePosLeftReleased)
                {
                    if (board.CanOpenTile(tilePos))
                    {
                        board.OpenTile((int)tilePos.X, (int)tilePos.Y);
                        board.affectedTiles.Add(new KeyValuePair<Vector2, int>(tilePos, 0));
                    }
                }
                else if (mousePosRightReleased)
                {
                    if (board.CanChordTile(tilePos))
                    {
                        board.ChordTile((int)tilePos.X, (int)tilePos.Y);
                        board.affectedTiles.Add(new KeyValuePair<Vector2, int>(tilePos, 1));
                    }
                    else if (board.CanFlagTile(tilePos))
                    {
                        board.FlagTile((int)tilePos.X, (int)tilePos.Y);
                        board.affectedTiles.Add(new KeyValuePair<Vector2, int>(tilePos, 2));
                    }
                }
            }
        }

        // [MessageHandler((ushort)ToHostMessage.Leave)]
        // private static void Host_ClientLeavingGame(ushort id, Message message)
        // {
        //     // do something with client id and gamedata stuff
        // }


        private static void Host_OnConnect(object? sender, EventArgs e) // if host connects to dedicated server
        {
            hostId = server.Id;

            Message message = Message.Create(MessageSendMode.Reliable, ToServerMessage.Start);
            
            message.AddString(accessPassword); // password for hosting server
            message.AddString(gamePassword);

            server.Send(message);
                        // make it so player has to type in password for hosting server -------------------------------------------------------------------
        }

        private static void Host_ClientConnected(object? sender, ClientConnectedEventArgs e)
        {
            if (playerMousePositions.ContainsKey(e.Id))
            {
                playerMousePositions.Remove(e.Id);
            }

            playerMousePositions.Add(e.Id, Vector2.Zero); // add placeholder for client mouse position
        }

        private static void Host_OnDisconnect(object? sender, DisconnectedEventArgs e) // if host disconnects from dedicated server
        {
            hostId = 0;

            WaitingMenu.BackToGameOptions(true, "Disconnected");
        }
        
        private static void Host_ClientDisconnected(object? sender, ClientDisconnectedEventArgs e)
        {
            Console.WriteLine("Client disconnected from game with id " + e.Id);

            connectedClients.Remove(e.Id);
        }

        private static void Host_ConnectionFailed(object? sender, ConnectionFailedEventArgs e)
        {
            WaitingMenu.BackToGameOptions(true, "Error connecting to server");
        }




        public static void StartClient(string ip, string joinPassword = "")
        {
            client = new Client();

            playerMousePositions.Clear();

            hostId = 0; // placeholder for host id because client id can't be 0

            isHost = false;

            MinesweeperNetworking.joinPassword = joinPassword;

            client.Connected += Client_OnConnect;
            client.Disconnected += Client_OnDisconnect;
            client.ConnectionFailed += Client_ConnectionFailed;

            ConnectToServer(ip, isHost);
        }

        [MessageHandler((ushort)ToClientMessage.JoinedGame)]
        private static void Client_SuccessfullyJoinedGame(Message message)
        {
            hostId = message.GetUShort(); // set host id

            Console.WriteLine("Received join confirmation");

            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_Title].text = "Successfully joined game!";

            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_HorizontalTiles].hidden = false;
            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_VerticalTiles].hidden = false;
            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_NumberOfMines].hidden = false;
            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_HorizontalTiles].text = "Width: " + message.GetInt();
            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_VerticalTiles].text = "Height: " + message.GetInt();
            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_NumberOfMines].text = "Mines: " + message.GetInt();

            WaitingMenuGui.getGuiButtons()[(int)WaitingMenuGui.GuiButton.WaitingMenu_Leave].hidden = false;
        }

        [MessageHandler((ushort)ToClientMessage.StartGame)]
        private static void Client_GameStarting(Message message)
        {
            Console.WriteLine("Received start message");

            int horizontalTiles = message.GetInt();
            int verticalTiles = message.GetInt();
            int numberOfMines = message.GetInt();
            string boardStr = message.GetString();

            MinesweeperBoardMultiplayer.SceneLoad(horizontalTiles, verticalTiles, numberOfMines, boardStr);

            Game.SetCurrentScene((int)Scene.MinesweeperBoardMultiplayer);
        }

        [MessageHandler((ushort)ToClientMessage.GameData)]
        private static void Client_ReceiveGameData(Message message)
        {
            int numberOfMousePositions = message.GetInt();

            playerMousePositions.Clear();
            for (int i = 0; i < numberOfMousePositions; i++)
            {
                playerMousePositions.Add(message.GetUInt(), MinesweeperTools.GetVector2(ref message));
            }
        }

        [MessageHandler((ushort)ToClientMessage.ImportantGameData)]
        private static void Client_ReceiveImportantGameData(Message message)
        {
            Vector2 affectedTile = MinesweeperTools.GetVector2(ref message);

            bool ifOpenedTile = message.GetBool();
            bool ifChordedTile = message.GetBool();
            bool ifFlaggedTile = message.GetBool();

            MinesweeperBoard board = MinesweeperBoardMultiplayer.GetBoard();
            if (ifOpenedTile)
            {
                board.OpenTile((int)affectedTile.X, (int)affectedTile.Y);
            }
            else if (ifChordedTile)
            {
                board.ChordTile((int)affectedTile.X, (int)affectedTile.Y);
            }
            else if (ifFlaggedTile)
            {
                board.FlagTile((int)affectedTile.X, (int)affectedTile.Y);
            }

            board.GetBoard()[(int)affectedTile.X][(int)affectedTile.Y].cellMultiplayerState = 0;
        }

        [MessageHandler((ushort)ToClientMessage.EndGame)]
        private static void Client_GameEnding(Message message)
        {

        }

        private static void Client_OnConnect(object? sender, EventArgs e)
        {
            if (lastJoinRequest == null)
            {
                lastJoinRequest = DateTime.Now;
            }
            else if (DateTime.Now - lastJoinRequest < TimeSpan.FromMilliseconds(100)) // don't send join request if it hasn't been 100 milliseconds since last join request
            {
                return;
            }

            lastJoinRequest = DateTime.Now;

            Console.WriteLine("Sent join request (Client_OnConnect)");

            WaitingMenuGui.getGuiLabels()[(int)WaitingMenuGui.GuiLabel.WaitingMenu_Title].text = "Joining game ...";

            Message message = Message.Create(MessageSendMode.Reliable, ToHostMessage.Join); // request to join game
            message.AddString(joinPassword);

            client.Send(message);
        }

        private static void Client_OnDisconnect(object? sender, DisconnectedEventArgs e)
        {
            WaitingMenu.BackToGameOptions(true, "Disconnected");
        }

        private static void Client_ConnectionFailed(object? sender, ConnectionFailedEventArgs e)
        {
            WaitingMenu.BackToGameOptions(true, "Error connecting to game");
        }

        private static void ConnectToServer(string ip, bool isHost, bool runningAsSeparateThread = false) // only for joining games
        {
            if (!runningAsSeparateThread)
            {
                Thread thread = new Thread(() => ConnectToServer(ip, isHost, true));
                thread.Start();
                return;
            }

            string parsedIP = GetIpAddress(ip);

            if (parsedIP == "null")
            {
                WaitingMenu.BackToGameOptions(true, "Error connecting to server");
                return;
            }

            string serverIP = parsedIP + ":9991";

            if (isHost)
            {
                Console.WriteLine("Attempting to connect to " + serverIP);
                server.Connect(serverIP);
            }
            else
            {
                client.Connect(serverIP);
            }
        }

        public static void DrawMousePositions()
        {
            foreach (var mousePosDict in playerMousePositions) // loop through mouse positions
            {
                if ((mousePosDict.Key == hostId && isHost) || (!isHost && mousePosDict.Key == client.Id)) // if trying to draw mouse position of person playing game
                {
                    continue;
                }

                // int normalizedX = (int)((Raylib.GetScreenWidth() * mousePosDict.Value.X) / 1200); // normalize player mouse positions for screen width if screen width was changed
                // int normalizedY = (int)((Raylib.GetScreenHeight() * mousePosDict.Value.Y) / 800);

                if (mousePosDict.Key == hostId)
                {
                    Raylib.DrawRectangle((int)(mousePosDict.Value.X - 5), (int)(mousePosDict.Value.Y - 5), 10, 10, Color.DarkBlue); // if mouse position is host, draw blue box
                }
                else
                {
                    Raylib.DrawRectangle((int)(mousePosDict.Value.X - 5), (int)(mousePosDict.Value.Y - 5), 10, 10, Color.Black); // draw mouse positions as black box
                }
            }
        }

        private static void UpdateHostMousePos()
        {
            if (isHost)
            {
                if (hostId == 0) // if host id is 0, then the host hasn't connected to the server yet
                    return;

                if (!playerMousePositions.ContainsKey(hostId))
                {
                    playerMousePositions.Add(hostId, Raylib.GetMousePosition()); // add host mouse position playerMousePositions
                }
                else
                {
                    playerMousePositions[hostId] = Raylib.GetMousePosition(); // if host mouse position already exists, update it
                }
            }
        }

        public static void SendMousePositions() // this is only used in the waiting room
        {
            if (isHost)
            {
                if (!server.IsConnected)
                    return;

                Message message = Message.Create(MessageSendMode.Unreliable, MinesweeperNetworking.ToClientMessage.GameData);

                message.AddInt(playerMousePositions.Count);

                foreach (var mousePosDict in playerMousePositions)
                {
                    message.AddUInt(mousePosDict.Key);
                    MinesweeperTools.AddVector2(ref message, mousePosDict.Value);
                }

                server.Send(message);
            }
            else
            {
                if (!client.IsConnected) // if client is not connected
                    return;

                Message message = Message.Create(MessageSendMode.Unreliable, ToHostMessage.GameData);
                MinesweeperTools.AddVector2(ref message, Raylib.GetMousePosition());
                message.AddBool(false);
                message.AddBool(false);

                client.Send(message);
            }
        }

        private static string GetIpAddress(string input)
        {
            // Try to parse the input as an IP address
            IPAddress ipAddress;
            if (IPAddress.TryParse(input, out ipAddress))
            {
                // If it's a valid IP address, return it
                return ipAddress.ToString();
            }
            else
            {
                // If it's not a valid IP address, try to resolve it as a hostname
                try
                {
                    IPAddress hostEntry = Dns.GetHostAddresses(input)[0];
                    return hostEntry.ToString();
                }
                catch
                {
                    // If the hostname resolution fails, return null
                    return "null";
                }
            }
        }
    }
}
