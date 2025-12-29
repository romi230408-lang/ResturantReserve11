using ResturantReserve.ModelsLogic;

namespace ResturantReserve.Models
{
    public class CardsSetModel
    {
        protected Random rnd;

        protected readonly List<Card> cards;

        public CardsSetModel() { cards = []; }

        public bool SingleSelect { protected get; set; }

        public int Count
        {
            get
            {
                return cards.Count;
            }
        }
    }
}
