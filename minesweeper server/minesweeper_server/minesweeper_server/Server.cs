using Riptide;
using Riptide.Utils;

namespace minesweeper_server
{
    public class MinesweeperServer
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


        public static Server server;
        private static string ACCESS_PASSWORD; // password to host server
        public static bool serverStarted;
        private static bool gameStarted; // if game is started
        private static ushort hostId; // id of host
        private static string gamePassword;

        private static Dictionary<uint, DateTime> unVerifiedClients; // list of client ids (or host id) and join times of clients who aren't verified,
                                                        // the server gives an unverified client 0.5 seconds to send the game password or they will be kicked

        public static void Init()
        {
            RiptideLogger.Initialize(Console.WriteLine, Console.WriteLine, Console.WriteLine, Console.WriteLine, false);

            unVerifiedClients = new Dictionary<uint, DateTime>();

            server = new Server();
            server.ClientConnected += Server_ClientConnected;
            server.ClientDisconnected += Server_ClientDisconnected;

            ACCESS_PASSWORD = File.ReadAllText("password.txt");
            if (ACCESS_PASSWORD.Length > 10)
            {
                Console.WriteLine("(INIT): Password longer than 10 characters, shortening password");
                ACCESS_PASSWORD = ACCESS_PASSWORD.Substring(0, 10); // get first 10 characters if string is greater than 10 characters which is the limit for the textbox
            }

            string temp = "";
            foreach (char c in ACCESS_PASSWORD)
            {
                if (c != 10) // if not newline
                {
                    temp += c;
                }
            }
            ACCESS_PASSWORD = temp;

            Console.WriteLine("(INIT): Access password set to \"" + ACCESS_PASSWORD + "\"");

            hostId = 0;
            gamePassword = "";
        }
        
        public static void Start()
        {
            if (serverStarted) // if server already started
                return;

            lock (server)
            {
                server.Start(9991, 20);
            }

            serverStarted = true;
            gameStarted = false;
            unVerifiedClients.Clear();

            Thread thread = new Thread(() => UpdateThread());
            thread.Start();
        }

        public static void Stop()
        {
            if (!serverStarted) // if server not started
                return;

            lock (server)
            {
                server.Stop();
            }

            serverStarted = false;
        }

        public static void Restart()
        {
            hostId = 0;
            unVerifiedClients.Clear();

            Stop(); // restart server
            Start();
        }

        private static void UpdateThread()
        {
            while (MinesweeperServer.serverStarted)
            {
                lock (server)
                {
                    MinesweeperServer.server.Update();
                }
            }
        }

        private static void ClientPasswordCheck(ushort id)
        {
            while (unVerifiedClients.ContainsKey(id)) // if client id is still in list
            {
                DateTime joinTime;

                unVerifiedClients.TryGetValue(id, out joinTime);

                if (joinTime - DateTime.Now > TimeSpan.FromSeconds(0.5)) // if client has been connected to server for over half a second without sending game password
                {
                    Console.WriteLine("Disconnected client because client has not sent game password, client id: " + id + " (ClientPasswordCheck)");

                    DisconnectClient(id);

                    unVerifiedClients.Remove(id);
                    break;
                }
            }
        }

        private static bool IsVerifiedClient(ushort id)
        {
            return !unVerifiedClients.ContainsKey(id);
        }

        private static void Server_ClientConnected(object? sender, ServerConnectedEventArgs e)
        {
            if (gameStarted) // if there is currently a game running
            {
                Console.WriteLine("client connected");

                unVerifiedClients.Add(e.Client.Id, DateTime.Now);

                Thread thread = new Thread(() => ClientPasswordCheck(e.Client.Id));
                thread.Start();
            }
            else // if there is no game running, the player is probably trying to host a game
            {
                hostId = e.Client.Id;

                Thread thread = new Thread(() => ClientPasswordCheck(hostId)); // give the new host 0.5 seconds to send the host password or else kick them
                thread.Start();
            }
        }

        private static void Server_ClientDisconnected(object? sender, ServerDisconnectedEventArgs e)
        {
            if (e.Client.Id == hostId)
            {
                Console.WriteLine("Host disconnected from server, restarting server ...");
                Restart(); // restart server if host disconnects
            }
        }

        [MessageHandler((ushort)ToHostMessage.Join)]
        private static void Host_ClientJoiningGame(ushort id, Message message)
        {
            Console.WriteLine("Client trying to join game with id " + id);

            if (!gameStarted) // if there is no game started and a client is trying to send password, there is probably no game hosted
            {
                Console.WriteLine("Disconnected client because game not started (Host_ClientJoiningGame)");
                DisconnectClient(id);
                return;
            }

            if (message.GetString() != gamePassword && gamePassword != "") // if password sent by client is not correct
            {
                Console.WriteLine("Disconnected client because of incorrect password");
                DisconnectClient(id);
                return;
            }

            foreach (KeyValuePair<uint, DateTime> client in unVerifiedClients)
            {
                if (client.Key == id)
                {
                    Console.WriteLine("Removed client from unverified clients list"); // debug -------------------------
                    unVerifiedClients.Remove(id); // remove client from unverified client list
                    break;
                }
            }

            Console.WriteLine("Forwarding join request to host for client with id " + id);
            Message joinConfirmation = Message.Create(MessageSendMode.Reliable, ToHostMessage.Join);
            joinConfirmation.AddUInt((uint)id); // add client id to message
            server.Send(joinConfirmation, hostId);
        }

        [MessageHandler((ushort)ToHostMessage.GameData)]
        private static void Host_ReceiveGameData(ushort id, Message message)
        {
            if (!IsVerifiedClient(id))
            {
                Console.WriteLine("Disconnected client because client is not verified and is sending game data (Host_ReceiveGameData)");
                unVerifiedClients.Remove(id);
                DisconnectClient(id);
                return;
            }

            if (!gameStarted)
            {
                Console.WriteLine("Disconnected client because game not started (Host_ReceiveGameData)");
                DisconnectClient(id);
                return;
            }

            Message gameData = Message.Create(MessageSendMode.Unreliable, ToHostMessage.GameData);

            gameData.AddUInt((uint)id); // add client id

            gameData.AddFloat(message.GetFloat());
            gameData.AddFloat(message.GetFloat()); // add Vector2

            gameData.AddBool(message.GetBool()); // if left mouse button released
            gameData.AddBool(message.GetBool()); // if right mouse button released

            server.Send(gameData, hostId);
        }

        // [MessageHandler((ushort)ToHostMessage.Leave)]
        // private static void Host_ClientLeavingGame(ushort id, Message message)
        // {
        //     // do something with client id and gamedata stuff
        // }



        [MessageHandler((ushort)ToClientMessage.JoinedGame)]
        private static void Client_SuccessfullyJoinedGame(ushort id, Message message)
        {
            if (!IsVerifiedClient(id) || id != hostId)
            {
                Console.WriteLine("Disconnected client because unverified client or client who is not host is sending false join confirmations (Client_SuccessfullyJoinedGame)");
                unVerifiedClients.Remove(id);
                DisconnectClient(id);
                return;
            }

            Console.WriteLine("Sending join confirmation to client with id " + id);

            uint clientId = message.GetUInt();

            Message joinConfirmation = Message.Create(MessageSendMode.Reliable, ToClientMessage.JoinedGame);
            joinConfirmation.AddUShort(message.GetUShort()); // host id
            joinConfirmation.AddInt(message.GetInt());
            joinConfirmation.AddInt(message.GetInt());
            joinConfirmation.AddInt(message.GetInt());

            server.Send(joinConfirmation, (ushort)clientId);
        }

        [MessageHandler((ushort)ToClientMessage.StartGame)]
        private static void Client_GameStarting(ushort id, Message message)
        {
            if (!IsVerifiedClient(id) || id != hostId)
            {
                Console.WriteLine("Disconnected client because client is not verified or is not host and is sending false game starting messages (Client_GameStarting)");
                unVerifiedClients.Remove(id);
                DisconnectClient(id);
                return;
            }

            bool initialStart = message.GetBool();

            if (initialStart)
            {
                Console.WriteLine("Sending initial start message to all connected clients");

                Message startMessage = Message.Create(MessageSendMode.Reliable, ToClientMessage.StartGame); // the first bool is removed from the message to the host
                startMessage.AddInt(message.GetInt()); // horizontal tiles
                startMessage.AddInt(message.GetInt()); // vertical tiles
                startMessage.AddInt(message.GetInt()); // number of mines
                startMessage.AddString(message.GetString()); // board string

                SendToAll(ref startMessage);

                Console.WriteLine("sent start message to clients");
            }
            else
            {
                uint clientId = message.GetUInt();

                Console.WriteLine("Sending uninitial start message to client with id " + clientId);

                Message startMessage = Message.Create(MessageSendMode.Reliable, ToClientMessage.StartGame); // the first bool and the clientId is removed from the message to the host
                startMessage.AddInt(message.GetInt()); // horizontal tiles
                startMessage.AddInt(message.GetInt()); // vertical tiles
                startMessage.AddInt(message.GetInt()); // number of mines
                startMessage.AddString(message.GetString()); // board string

                server.Send(startMessage, (ushort)clientId);
            }
        }

        [MessageHandler((ushort)ToClientMessage.GameData)]
        private static void Client_ReceiveGameData(ushort id, Message message)
        {
            if (!IsVerifiedClient(id) || id != hostId)
            {
                Console.WriteLine("Disconnected client because client is not verified or is not host and is sending game data (Client_ReceiveGameData)");
                unVerifiedClients.Remove(id);
                DisconnectClient(id);
                return;
            }

            Message toClientGameData = Message.Create(MessageSendMode.Unreliable, ToClientMessage.GameData);

            int numberOfMousePositions = message.GetInt();
            toClientGameData.AddInt(numberOfMousePositions);

            for (int i = 0; i < numberOfMousePositions; i++)
            {
                toClientGameData.AddUInt(message.GetUInt()); // client id of mouse position

                toClientGameData.AddFloat(message.GetFloat());
                toClientGameData.AddFloat(message.GetFloat()); // add Vector2 (mouse position)
            }

            SendToAll(ref toClientGameData);
        }

        [MessageHandler((ushort)ToClientMessage.ImportantGameData)]
        private static void Client_ReceiveImportantGameData(ushort id, Message message)
        {
            if (!IsVerifiedClient(id) || id != hostId)
            {
                Console.WriteLine("Disconnected client because client is not verified or is not host and is sending game data (Client_ReceiveGameData)");
                unVerifiedClients.Remove(id);
                DisconnectClient(id);
                return;
            }

            Message toClientGameData = Message.Create(MessageSendMode.Reliable, ToClientMessage.ImportantGameData);

            toClientGameData.AddFloat(message.GetFloat());
            toClientGameData.AddFloat(message.GetFloat()); // add Vector2 (affected tile if any)

            toClientGameData.AddBool(message.GetBool()); // if opened tile
            toClientGameData.AddBool(message.GetBool()); // if chorded tile
            toClientGameData.AddBool(message.GetBool()); // if flagged tile

            SendToAll(ref toClientGameData);
        }

        // [MessageHandler((ushort)ToClientMessage.EndGame)]
        // private static void Client_GameEnding(Message message)
        // {
        // 
        // }

        [MessageHandler((ushort)ToServerMessage.Start)] // when host wants to host game
        private static void Server_ReceiveStartMessage(ushort id, Message message)
        {
            if (gameStarted)
            {
                Console.WriteLine("Disconnected client because another client is already hosting (Server_ReceiveStartMessage)");
                unVerifiedClients.Remove(id);
                DisconnectClient(id);
                return;
            }

            string hostPassword = message.GetString(); // password to host server, to prevent anyone from hosting a server
            string gamePassword = message.GetString(); // password for game

            if (hostPassword != ACCESS_PASSWORD && ACCESS_PASSWORD != "") // password to host server
            {
                Console.WriteLine("Disconnected client because of incorrect host password (Server_ReceiveStartMessage)");
                unVerifiedClients.Remove(id);
                DisconnectClient(id);
                return;
            }

            unVerifiedClients.Remove(id); // remove host from unverified client list

            gameStarted = true;
            hostId = id;
            MinesweeperServer.gamePassword = gamePassword;

            server.Send(Message.Create(MessageSendMode.Reliable, ToHostMessage.Hosted), (ushort)hostId);
        }

        private static void SendToAll(ref Message message) // send to all clients except for client who is hosting
        {
            foreach (Connection client in server.Clients)
            {
                if (!unVerifiedClients.ContainsKey(client.Id) && client.Id != hostId)
                {
                    server.Send(message, client.Id);
                }
            }
        }

        private static void DisconnectClient(ushort id) // thread-safe method for disconnecting clients
        {
            lock (server)
            {
                server.DisconnectClient(id);
            }
        }
    }
}
