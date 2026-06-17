//using LinqFaroShuffle;
var startingDeck = (from s in Suits().LogQuery("Suit generation")
                    from r in Ranks().LogQuery("Rank generation")
                    select new{Suit = s, Rank = r}).LogQuery("Starting deck").ToArray();


foreach(var card in startingDeck)
{
    Console.WriteLine(card);
} 

var top = startingDeck.Take(26);
var bottom = startingDeck.Skip(26);


var shuffledDeck = top.InterleaveSequenceWith(bottom);
foreach( var c in shuffledDeck)
{
    Console.WriteLine(c);
}    

Console.WriteLine();
var times = 0;

var shuffle = startingDeck;

/*do
{
    shuffledDeck = shuffledDeck.Skip(26).InterleaveSequenceWith(shuffledDeck.Take(26));

    foreach(var card in shuffledDeck)
    {
        Console.WriteLine(card);
    }

    Console.WriteLine();
    times++;
}
*/

do
{
    //Out shuffle
    /*
        shuffle = shuffle.Take(26)
        .LogQuery("Top Half")
        .InterleaveSequenceWith(shuffle.Skip(26))
        .LogQuery(Bottom Half)
        .LogQuery("Shuffle");
    */

    //In shuffle
    shuffle = shuffle.Skip(26).LogQuery("Bottom Half")
    .InterleaveSequenceWith(shuffle.Take(26)).LogQuery("Top Half")
    .LogQuery("Shuffle").ToArray();

    foreach( var c in shuffle)
    {
        Console.WriteLine(c);
    }

    times++;
    Console.WriteLine(times);
}
while (!startingDeck.SequenceEquals(shuffle));
Console.WriteLine(times);




static IEnumerable<string> Suits()
{
    yield return "clubs";
    yield return "spades";
    yield return "diamonds";
    yield return "hearts";
}

Console.WriteLine("Hello, World!");

static IEnumerable<string> Ranks()
{
    yield return "two";
    yield return "three";
    yield return "four";
    yield return "five";
    yield return "six";
    yield return "seven";
    yield return "eight";
    yield return "nine";
    yield return "ace";
    yield return "jack";
    yield return "queen";
    yield return "king";
}


