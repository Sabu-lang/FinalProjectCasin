public class Deck
{
    private List<Card> cards = new List<Card>();
    private Random rand = new Random();

    public Deck()
    {
        string[] suits = { "♠", "♥", "♦", "♣" };
        string[] ranks =
        {
            "A","2","3","4","5","6","7","8","9","10","J","Q","K"
        };

        foreach (var suit in suits)
        {
            foreach (var rank in ranks)
            {
                cards.Add(new Card(suit, rank));
            }
        }
    }

    public Card Draw()
    {
        int index = rand.Next(cards.Count);
        Card card = cards[index];
        cards.RemoveAt(index);
        return card;
    }
}