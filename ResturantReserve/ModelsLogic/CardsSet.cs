using ResturantReserve.Models;

namespace ResturantReserve.ModelsLogic
{
    public class CardsSet: CardsSetModel
    {
        public CardsSet(bool full) : base()
        {
            rnd = new Random();
        }

        public void FillPakage()
        {
            for (int value = 1; value <= 9; value++)
                for (int copy = 0; copy < 4; copy++)
                    cards.Add(new Card("Number", value));

            for (int i = 0; i < 3; i++)
                cards.Add(new Card("Peek", 0));
  
            for (int i = 0; i < 3; i++)
                cards.Add(new Card("Swap", 0));
        }


        public void Reset(bool full)
        {
            cards.Clear();
            if (full)
                FillPakage();
        }

        public void Add(Card card)
        {
            cards.Add(card); 
        }

        public Card TakeCard()
        {
            if (cards.Count > 0)
            {
                int index = rnd.Next(0, cards.Count);  // rnd זמין מהבנאי!
                Card card = cards[index];
                cards.RemoveAt(index);
                return card;
            }
            return null;
        }
    }
}
