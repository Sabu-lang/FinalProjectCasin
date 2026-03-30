class Program
{
    static async Task Main()
    {
        Casino casino = new Casino();

        await casino.LoadPlayers(); 

        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== CASINO =====");
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Register");
            Console.WriteLine("3. Exit");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Player player = casino.Login();

                if (player != null)
                {
                    await casino.Start(player);
                }
            }
            else if (choice == "2")
            {
                await casino.Register();
            }
            else if (choice == "3")
            {
                return;
            }
        }
    }
}