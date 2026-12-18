using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes_Objects
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Card card = new Card() { Face = "King", Suit = "Spades" }; 
            //List<Game> games = new List<Game>(); //polymorphism
            //Game game = new TwentyOne();
            //games.Add(game);
            //TwentyOne game = new TwentyOne();
            //game.Players = new List<string>() { "Pomi", "Goldie", "Pearl" };
            //game.ListPlayers();
            //Console.ReadLine();

            ///Overload Opeator///
            //Game game = new TwentyOne();
            //game.Players = new List<Player>();
            //Player player = new Player();
            //player.Name = "Pomi";
            //game += player;
            //game -= player;




            Deck deck = new Deck();

            //foreach loop//
            //int counter = 0;
            //foreach (Card card in deck.Cards)
            //{
            //    if (card.Face == Face.Ace)
            //    {
            //        counter++;
            //    }
            //}

            //Console.WriteLine(counter);

            //end foreach loop//

            //lambda function//
            //int count = deck.Cards.Count(x => x.Face == Face.Ace);

            //Console.WriteLine(count);
            ////end lambda function//

            //fast way of filtering list//
            //List<Card> newList = deck.Cards.Where(x => x.Face == Face.King).ToList();
           
            //foreach (Card card in newList)
            //{
            //    Console.WriteLine(card.Face);
            //}
            //end//

            //another example//
            //List<int> numberList = new List<int>() { 1, 2, 3, 535, 342, 23 };
            //int sum = numberList.Sum();
            //Console.WriteLine(sum);
            //end example//




            //deck.Shuffle(3);


            //foreach (Card card in deck.Cards)
            //{
            //    Console.WriteLine(card.Face + " of " + card.Suit);
            //}
            //Console.WriteLine(deck.Cards.Count);

            Console.ReadLine();
        }
        


        //public static Deck Shuffle(Deck deck, int times)
        //{
        //    for (int i = 0; i < times; i++)
        //    {
        //        deck = Shuffle(deck);
        //    }
        //    return deck;
        //}
    }
}
