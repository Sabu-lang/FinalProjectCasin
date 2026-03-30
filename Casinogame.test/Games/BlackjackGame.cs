public class BlackjackGame : IGame
{
    public void Play(Player player)
    {
        Console.Clear();

        decimal bet;

        while (true)
        {
            Console.Write("Enter bet: ");
            string input = Console.ReadLine();

            if (decimal.TryParse(input, out bet) && bet > 0)
                break;

            Console.WriteLine("Invalid bet.");
        }

        if (!player.Wallet.Withdraw(bet))
            return;

        player.GamesPlayed++;
        player.TotalWagered += bet;

        Deck deck = new Deck();

        List<Card> playerCards = new List<Card>();
        List<Card> dealerCards = new List<Card>();

        playerCards.Add(deck.Draw());
        playerCards.Add(deck.Draw());

        dealerCards.Add(deck.Draw());
        dealerCards.Add(deck.Draw());

        int playerTotal = CalculateTotal(playerCards);
        int dealerTotal = CalculateTotal(dealerCards);

        if (playerTotal == 21)
        {
            Console.Clear();

            Console.WriteLine("BLACKJACK!");

            foreach (var c in playerCards)
                Console.Write(c + " ");

            decimal win = bet * 2.5m;

            player.Wallet.Deposit(win);
            player.GamesWon++;
            player.TotalWon += win;

            WriteColored($"\nYou win {win}", ConsoleColor.Green);
            Console.ReadLine();
            return;
        }

        while (true)
        {
            Console.Clear();

            Console.WriteLine("===== BLACKJACK =====\n");

            Console.WriteLine("Dealer:");
            Console.WriteLine($"{dealerCards[0]}  ?");

            Console.WriteLine("\nPlayer:");

            foreach (var card in playerCards)
                Console.Write(card + " ");

            playerTotal = CalculateTotal(playerCards);

            Console.WriteLine($"\nTotal: {playerTotal}");

            Console.WriteLine("\n1 Hit");
            Console.WriteLine("2 Stand");

            int choice;

            while (true)
            {
                string input = Console.ReadLine();

                if (int.TryParse(input, out choice) && (choice == 1 || choice == 2))
                    break;

                Console.WriteLine("Invalid option.");
            }

            if (choice == 1)
            {
                Card newCard = deck.Draw();
                playerCards.Add(newCard);

                Console.WriteLine($"\nYou drew {newCard}");
                Thread.Sleep(1200);

                playerTotal = CalculateTotal(playerCards);

                if (playerTotal > 21)
                {
                    Console.Clear();

                    Console.WriteLine("Bust!\n");

                    foreach (var c in playerCards)
                        Console.Write(c + " ");

                    Console.WriteLine($"\nTotal: {playerTotal}");
                    WriteColored("\nYou lose.", ConsoleColor.Red);

                    Console.ReadLine();
                    return;
                }
            }
            else
            {
                break;
            }
        }

        Console.Clear();
        Console.WriteLine("Dealer turn...\n");

        Thread.Sleep(1500);

        while (CalculateTotal(dealerCards) < 17)
        {
            Card card = deck.Draw();
            dealerCards.Add(card);

            Console.WriteLine($"Dealer drew {card}");
            Thread.Sleep(1200);
        }

        playerTotal = CalculateTotal(playerCards);
        dealerTotal = CalculateTotal(dealerCards);

        Console.Clear();

        Console.WriteLine("Dealer:");

        foreach (var c in dealerCards)
            Console.Write(c + " ");

        Console.WriteLine($"\nDealer Total: {dealerTotal}");

        Console.WriteLine("\nPlayer:");

        foreach (var c in playerCards)
            Console.Write(c + " ");

        Console.WriteLine($"\nPlayer Total: {playerTotal}");

        if (dealerTotal > 21 || playerTotal > dealerTotal)
        {
            decimal win = bet * 2;
            player.Wallet.Deposit(win);
            player.GamesWon++;
            player.TotalWon += win;

            WriteColored($"\nYou win {win}", ConsoleColor.Green);
        }
        else if (dealerTotal == playerTotal)
        {
            player.Wallet.Deposit(bet);
            Console.WriteLine("\nPush");
        }
        else
        {
            WriteColored("\nDealer wins", ConsoleColor.Red);
        }

        Console.WriteLine($"\nBalance: {player.Wallet.Balance}");
        Console.WriteLine("\nPress ENTER...");
        Console.ReadLine();
    }

    int CalculateTotal(List<Card> cards)
    {
        int total = cards.Sum(c => c.Value);

        int aceCount = cards.Count(c => c.Value == 11);

        while (total > 21 && aceCount > 0)
        {
            total -= 10;
            aceCount--;
        }

        return total;
    }

    private void WriteColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}