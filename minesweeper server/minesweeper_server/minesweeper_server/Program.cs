namespace minesweeper_server
{
    class Program
    {
        static void Main(string[] args)
        {
            MinesweeperServer.Init();
            MinesweeperServer.Start();

            while (true)
            {
                string input = Console.ReadLine();

                if (input == "start")
                {
                    MinesweeperServer.Start();
                }
                else if (input == "stop")
                {
                    MinesweeperServer.Stop();
                }
                else if (input == "restart")
                {
                    MinesweeperServer.Restart();
                }
                else if (input == "exit")
                {
                    MinesweeperServer.Stop();
                    break;
                }
            }
        }
    }
}