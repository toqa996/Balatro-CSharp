
using BalatroConsole;
Console.OutputEncoding = System.Text.Encoding.UTF8;

// Create and shuffle deck
Deck deck = new Deck();
deck.Shuffle();

// Create round and fill player's hand
Round round = new Round(deck);
round.FillHand();

// Display player's cards
Console.WriteLine("Your cards:");

foreach (Card card in round.hand.Cards)
{
    Console.WriteLine(card.GetDisplayName());
}

// Check poker combinations
PokerChecker pokerChecker = new PokerChecker();

Console.WriteLine($"Pair: {pokerChecker.HasPair(round.hand.Cards)}");
Console.WriteLine($"Three of a Kind: {pokerChecker.HasThreeOfAKind(round.hand.Cards)}");
Console.WriteLine($"Four of a Kind: {pokerChecker.HasFourOfAKind(round.hand.Cards)}");
Console.WriteLine($"Full House: {pokerChecker.HasFullHouse(round.hand.Cards)}");

// Select the first two cards
round.hand.SelectCard(round.hand.Cards[0]);
round.hand.SelectCard(round.hand.Cards[1]);

// Play selected cards
round.PlayHand();

// Display score and remaining cards
Console.WriteLine($"Total Score: {round.TotalScore}");
Console.WriteLine($"Hand Cards: {round.hand.Cards.Count}");


string handType = pokerChecker.GetHandType(round.hand.Cards);
Console.WriteLine(handType);

Deck deck1 = new Deck();

Round round1 = new Round(deck1);

// Create two Kings
Card card1 = new Card(Suit.Hearts, Rank.King);
Card card2 = new Card(Suit.Spades, Rank.King);

// Add cards to player's hand
round1.hand.AddCard(card1);
round1.hand.AddCard(card2);

// Select the two cards
round1.hand.SelectCard(card1);
round1.hand.SelectCard(card2);

// Play the cards
round1.PlayHand();

// Print final score
Console.WriteLine($"Total Score: {round1.TotalScore}");