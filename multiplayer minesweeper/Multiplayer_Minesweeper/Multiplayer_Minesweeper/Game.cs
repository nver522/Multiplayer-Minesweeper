using Multiplayer_Minesweeper.Minesweeper;
using Multiplayer_Minesweeper.Properties;
using Multiplayer_Minesweeper.Scenes;
using Raylib_cs;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Multiplayer_Minesweeper
{
    public enum Scene
    {
        MainMenu = 0,
        GameOptions = 1,
        MinesweeperBoardSolo = 2,
        WaitingMenu = 3,
        MinesweeperBoardMultiplayer = 4
    };

    public static class Game
    {
        public static int WINDOW_WIDTH = 1200;
        public static int WINDOW_HEIGHT = 800;

        private static bool alreadyUnInit = false;

        public static readonly Color backgroundColor = Color.Gray; //new Color(100, 100, 100, 255);

        private static int currentScene;

        public static void Init()
        {
            // Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);
            Raylib.InitWindow(WINDOW_WIDTH, WINDOW_HEIGHT, "Multiplayer Minesweeper");
            Raylib.SetTargetFPS(60); // 60 fps for game
            Raylib.InitAudioDevice();

            LoadWindowIcon();

            MainMenu.Init();
            GameOptions.Init();
            MinesweeperBoardSolo.Init();
            WaitingMenu.Init();
            MinesweeperBoardMultiplayer.Init();

            MinesweeperNetworking.InitNetworking();

            currentScene = (int)Scene.MainMenu;
        }

        public static void UnInit()
        {
            if (alreadyUnInit) // prevent uninitalizing more than once
                return;

            MinesweeperBoard.UnInit(); // frees textures from memory
            Raylib.CloseAudioDevice();
            Raylib.CloseWindow();

            alreadyUnInit = true;
        }

        public static void Run()
        {
            Init();
            Loop();
        }

        public static void Loop()
        {
            while (!Raylib.WindowShouldClose())
            {
                Draw();
                Update();
            }

            UnInit();
        }

        public static void Draw()
        {
            Raylib.ClearBackground(backgroundColor);

            Raylib.BeginDrawing();

            switch (currentScene)
            {
                case (int)Scene.MainMenu:
                    MainMenu.Draw(); break;
                case (int)Scene.GameOptions:
                    GameOptions.Draw(); break;
                case (int)Scene.MinesweeperBoardSolo:
                    MinesweeperBoardSolo.Draw(); break;
                case (int)Scene.WaitingMenu:
                    WaitingMenu.Draw(); break;
                case (int)Scene.MinesweeperBoardMultiplayer:
                    MinesweeperBoardMultiplayer.Draw(); break;
            }

            Raylib.EndDrawing();
        }

        public static void Update()
        {
            WINDOW_WIDTH = Raylib.GetScreenWidth();
            WINDOW_HEIGHT = Raylib.GetScreenHeight();

            switch (currentScene)
            {
                case (int)Scene.MainMenu:
                    MainMenu.Update(); break;
                case (int)Scene.GameOptions:
                    GameOptions.Update(); break;
                case (int)Scene.MinesweeperBoardSolo:
                    MinesweeperBoardSolo.Update(); break;
                case (int)Scene.WaitingMenu:
                    WaitingMenu.Update(); break;
                case (int)Scene.MinesweeperBoardMultiplayer:
                    MinesweeperBoardMultiplayer.Update(); break;
            }
        }

        public static void LoadWindowIcon()
        {
            Image image = Raylib.LoadImage("assets\\icon.png");
        
            Raylib.SetWindowIcon(image);

            Raylib.UnloadImage(image);
        }

        public static int GetCurrentScene()
        {
            return currentScene;
        }

        public static void SetCurrentScene(int scene)
        {
            currentScene = scene;
        }
    }
}
