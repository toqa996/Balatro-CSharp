using BalatroConsole;

Deck deck = new Deck();
Hand hand = new Hand();

deck.Shuffle();

// Draw 5 cards
for (int i = 0; i < 5; i++)
{
    Card card = deck.Draw();
    hand.AddCard(card);
}

// Print the player's cards
foreach (Card card in hand.Cards)
{
    Console.WriteLine($"{card.Suit} {card.Rank}");
}

// Print the number of cards
Console.WriteLine($"Deck: {deck.Cards.Count}");
Console.WriteLine($"Hand: {hand.Cards.Count}");

//Pair two cards
PokerChecker pokerChecker = new PokerChecker();
bool hasPair = pokerChecker.HasPair(hand.Cards);
Console.WriteLine($"Pair: {hasPair}");

//Three of a kind
bool hasThree = pokerChecker.HasThreeOfAKind(hand.Cards);
Console.WriteLine($"Three of a Kind: {hasThree}");

//Has four of a kind
bool hasFour = pokerChecker.HasFourOfAKind(hand.Cards);
Console.WriteLine($"Four of a kind: {hasFour}");


List<Card> cards = new List<Card>()
{
    new Card(Suit.Hearts, Rank.King),
    new Card(Suit.Spades, Rank.King),
    new Card(Suit.Diamonds, Rank.King),
    new Card(Suit.Clubs, Rank.Two),
    new Card(Suit.Hearts, Rank.Seven)
};
PokerChecker pokerChecker1 = new PokerChecker();
bool hasFullHouse = pokerChecker1.HasFullHouse(cards);
Console.WriteLine(hasFullHouse);