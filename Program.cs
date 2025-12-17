// cspell:disable

using System;
using System.Numerics;

namespace BlackJack;

public class Game()
{
    public bool isProgramRunning = false;
    public bool isGameRunning = false;
    public static bool isDebugging = true;

    Stack<string> latestWinnerStack = new Stack<string>();
    static void Main(string[] args)
    {
        Game game = new Game();
        Random rnd = new Random();
        game.isProgramRunning = true;

        while (game.isProgramRunning)
        {
            UIManager.title = "=== BLACK JACK ===";
            UIManager.Clear();

            UIManager.Space();
            game.DisplayMenu();

            ConsoleKeyInfo command = game.GetInputKey();

            switch (command.KeyChar)
            {
                case 's':
                    UIManager.Clear();

                    game.isGameRunning = true;
                    UIManager.WriteLine("Enter your name:");
                    string? playerName = Console.ReadLine();

                    UIManager.WriteLine("How do you wish to versus?", ConsoleColor.DarkYellow);

                    if (Int32.TryParse(Console.ReadLine(), out int result))
                    {
                    }
                    else
                    {
                        UIManager.WriteLine("A number!", ConsoleColor.White);
                        break;
                    }

                    Player[] players = new Player[result+1];

                    for (int i = 0; i < players.Length; i++)
                    {
                        Player initPlayer = new Player();
                        if (i == 0) // Player
                        {
                            initPlayer.SetName($"{playerName}");
                            initPlayer.isPlayerControlled = true;
                        }
                        else // Bot
                        {
                            initPlayer.SetName($"{Data.GetRandomFullName()}");
                        }
                        players[i] = initPlayer;
                    }

                    int gameRound = 1;
                    while (game.isGameRunning)
                    {
                        UIManager.title = $"=== Black Jack {gameRound} ===";

                        UIManager.Clear();

                        Deck deck = new Deck();
                        deck.StartDeck();
                        deck.ShuffleDeck();

                        foreach (Player player in players)
                        {
                            player.GiveCard(deck.DrawRandomCard(true));
                            player.GiveCard(deck.DrawRandomCard(true));
                        }

                        game.DisplayPlayerCards(players);

                        UIManager.WriteLine($"Enter any key to continue, your value: {players[0].GetTotalHandValue()}");
                        game.GetInputKey();
                        UIManager.Clear();
                        UIManager.Space(2);

                        int stands = 0;
                        while (stands < players.Count())
                        {
                            stands = 0;
                            foreach (Player player in players)
                            {
                                if (player.isStand)
                                {
                                    stands++;
                                    continue;
                                }

                                UIManager.WriteLine("----------------------------------------------------", ConsoleColor.Green);
                                UIManager.Space(1);
                                if (player.isPlayerControlled)
                                {
                                    UIManager.WriteLine($"Your value: {player.GetTotalHandValue()}");
                                    UIManager.Space();
                                    UIManager.WriteLine("[H] HIT", ConsoleColor.DarkYellow);
                                    UIManager.WriteLine("[S] STAND", ConsoleColor.DarkYellow);

                                    switch (game.GetInputKey().KeyChar)
                                    {
                                        case 'h':
                                            Card drawnCard = deck.DrawRandomCard(true);
                                            player.GiveCard(drawnCard);
                                            UIManager.WriteLine($"You've drawn: {drawnCard.ReadCard()}");
                                            Thread.Sleep(1000);
                                            UIManager.WriteLine($"{player.name}'s stack: {player.GetTotalHandValue()}", ConsoleColor.Blue);
                                            break;
                                        case 's':
                                            player.isStand = true;
                                            break;
                                        default:
                                            UIManager.WriteLine("Faulty command! Assumes STAND", ConsoleColor.White);
                                            break;
                                    }
                                }
                                else
                                {
                                    int total = player.GetTotalHandValue();
                                    int randomness = rnd.Next(-2, 3);

                                    if (total + randomness < 16)
                                    {
                                        UIManager.WriteLine($"{player.name} - HIT");
                                        Thread.Sleep(1000);

                                        Card drawnCard = deck.DrawRandomCard(true);
                                        player.GiveCard(drawnCard);
                                        UIManager.WriteLine($"{player.name} drawn: {drawnCard.ReadCard()}");
                                        UIManager.Space();
                                        UIManager.WriteLine($"{player.name}'s stack: {player.GetTotalHandValue()}", ConsoleColor.Blue);
                                        player.lost = player.GetTotalHandValue() > 21;
                                    }
                                    else
                                    {
                                        player.isStand = true;
                                        UIManager.WriteLine($"{player.name} - STAND");
                                        Thread.Sleep(1000);

                                        UIManager.Space();
                                        UIManager.WriteLine($"{player.name}'s stack: {player.GetTotalHandValue()}", ConsoleColor.Blue);
                                    }
                                    UIManager.Space();
                                    UIManager.WriteLine("----------------------------------------------------", ConsoleColor.Green);
                                }
                                player.lost = player.GetTotalHandValue() > 21;
                            }
                        }
                        

                        Player wonPlayer = players[0];
                        int wonDistance = 21 - wonPlayer.GetTotalHandValue();
                        foreach (Player player in players)
                        {
                            if (player.lost) continue;

                            int distance = 21 - player.GetTotalHandValue();                            
                            if (distance < wonDistance)
                            {
                                wonDistance = distance;
                                wonPlayer = player;
                            }
                        }

                        UIManager.Space();
                        UIManager.WriteLine($"Winner of this round is {wonPlayer.name}");
                        UIManager.WriteLine($"Enjoy your stay on the leaderboard {wonPlayer.name}");
                        game.latestWinnerStack.Push($"{wonPlayer.name} - {wonPlayer.GetTotalHandValue()}");
                        UIManager.Space();

                        if (players[0].lost)
                        {
                            UIManager.WriteLine($"You lost with a value of {players[0].GetTotalHandValue()}");
                            UIManager.Space();
                        }
                        else
                        {
                            UIManager.WriteLine($"Do you wish to CONTINUE to round {gameRound + 1}?");
                            UIManager.WriteLine($"[C] - Continue later, [E] - Exit");
                        }
                        switch (game.GetInputKey().KeyChar)
                        {
                            case 'c':
                                gameRound++;
                                break;
                            case 'e':
                                game.isGameRunning = false;
                                break;
                            default:
                                UIManager.WriteLine("Faulty command! Assumes CONTINUE", ConsoleColor.White);
                                break;
                        }
                    }
                    break;
                case 'v':
                    UIManager.title = "=== LEADERBOARD ===";
                    UIManager.Clear();
                    UIManager.Space();

                    if (game.latestWinnerStack.Count == 0)
                    {
                        UIManager.WriteLine("No late winners", ConsoleColor.White);
                    }

                    foreach (string entry in game.latestWinnerStack)
                    {
                        UIManager.WriteLine(entry);
                    }
                    game.GetInputKey();
                    break;
                case 'l':
                    UIManager.title = "=== RULES ===";
                    UIManager.Clear();
                    UIManager.Space();

                    game.DisplayRules();

                    game.GetInputKey();
                    break;
                case 'a':
                    game.isProgramRunning = false;
                    return;

            }
            UIManager.Clear();
        }
        
    }
    private void DisplayPlayerCards(Player[] players)
    {
        foreach (Player player in players)
        {
            UIManager.Space();
            UIManager.WriteLine($"{player.name}'s cards:");

            foreach (Card card in player.cardsInHand)
            {
                UIManager.WriteLine($"{card.ReadCard()}");
            }
            UIManager.WriteLine($"Total stack: {player.GetTotalHandValue()}");
        }
    }
    private void DisplayMenu()
    {
        UIManager.WriteLine("[S]pela Black Jack");
        UIManager.WriteLine("[V]isa senaste vinnare");
        UIManager.WriteLine("[L]äs spelets regler");
        UIManager.WriteLine("[A]vsluta programet");
    }
    private void DisplayRules()
    {
        Console.WriteLine("Ditt mål är att tvinga datorn att få mer än 21 poäng.");
        Console.WriteLine("Du får poäng genom att dra kort, varje kort har 1 - 10 poäng");
        Console.WriteLine("Om du får mer än 21 poäng har du förlorat");
        Console.WriteLine("Både du och datorn får två kort i början.Därefter får du ");
        Console.WriteLine("dra fler kort tills du är nöjd eller får över 21.");
        Console.WriteLine("När du är färdig drar datorn kort till den har");
        Console.WriteLine("mer poäng än dig eller över 21 poäng.");
    }
    private ConsoleKeyInfo GetInputKey()
    {
        ConsoleKeyInfo key = Console.ReadKey();
        return key;
    }
}

public class Deck()
{
    public List<Card> cardsInDeck = new List<Card>();

    public Card DrawRandomCard(bool remove = false)
    {
        Random rnd = new Random();
        int randomNum = rnd.Next(0, cardsInDeck.Count);

        Card drawnCard = cardsInDeck[randomNum];
        if (remove) cardsInDeck.RemoveAt(randomNum);

        return drawnCard;
    }
    public void StartDeck()
    {
        int index = 0;
        for (int suit = 1; suit <= 4; suit++)
        {
            for (int value = 1; value <= 13; value++)
            {
                Card card = new Card();
                card.AssignSuit(suit);
                card.AssignValue(value);

                cardsInDeck.Add(card);
            }
            index++;
        }
    }
    public void ShuffleDeck()
    {
        Random rnd = new Random();
        for (int i = cardsInDeck.Count - 1; i >= 0; i--)
        {
            int j = rnd.Next(i + 1);

            Card temp = cardsInDeck[i];
            cardsInDeck[i] = cardsInDeck[j];
            cardsInDeck[j] = temp;
        }

        foreach (Card card in cardsInDeck)
        {
            string cardName = card.ReadCard();
            //if (Game.isDebugging) UIManager.WriteLine(cardName);
        }
    }
    public void RemoveCard(Card card)
    {
        cardsInDeck.Remove(card);
    }
    public void RemoveCardByIndex(int index)
    {
        cardsInDeck.RemoveAt(index);
    }
}
public class Player
{
    public string name { get; protected set; } = "PlayerNum1";
    public bool isPlayerControlled = false;
    public bool isStand = false;
    public bool lost = false;

    public List<Card> cardsInHand = new List<Card>();

    public void SetName(string newName)
    {
        this.name = newName;
    }
    public void GiveCard(Card card)
    {
        cardsInHand.Add(card);
    }
    public void RemoveCard(Card card)
    {
        cardsInHand.Remove(card);
    }

    public int GetTotalHandValue()
    {
        int totalValue = 0;
        foreach (Card card in cardsInHand)
        {
            totalValue += (int)MathF.Min(10, card.value);
        }
        return totalValue;
    }
}
public struct Card()
{
    public int value = 1;
    public int suit = 1;
    public void AssignValue(int value)
    { this.value = value; }
    public void AssignSuit(int suit)
    { this.suit = suit; }
    public string ReadCard()
    {
        string suitName = "null";

        switch (suit)
        {
            case 1:
                suitName = "S";
                break;
            case 2:
                suitName = "H";
                break;
            case 3:
                suitName = "D";
                break;
            case 4:
                suitName = "C";
                break;
        }

        return $"{suitName}{value}";
    }
}
public class UIManager()
{
    public static string title = "?";
    public static void WriteLine(string text, ConsoleColor? textColor = null)
    {
        if (textColor != null) Console.ForegroundColor = (ConsoleColor)textColor;
        Console.WriteLine(text);
        Console.ForegroundColor = ConsoleColor.Cyan;
    }
    public static void Clear()
    {
        Console.Clear();
        WriteLine(title, ConsoleColor.Green);
    }
    public static void Space(int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine();
        }
    }
}
public static class Data
{
    private static Random rnd = new Random();

    private static string[] surnames =
{
    "Ace",
    "Lucky",
    "Dealer",
    "Shuffle",
    "Chip",
    "Stack",
    "Double",
    "Split",
    "Bust",
    "Hit",
    "Stand",
    "River",
    "Jackpot",
    "HighRoller",
    "House"
};

    private static string[] lastnames =
    {
    "Spades",
    "Hearts",
    "Clubs",
    "Diamonds",
    "Blackjack",
    "McCard",
    "Cardwell",
    "Goldstack",
    "Silverchip",
    "Vegas",
    "Monte",
    "Reno",
    "Tableton",
    "Deckard",
    "Kingsley"
};

    public static string GetRandomFullName()
    {
        string surname = surnames[rnd.Next(0, surnames.Length)];
        string lastname = lastnames[rnd.Next(0, lastnames.Length)];

        string name = $"{surname} {lastname}";
        return name;
    }
}