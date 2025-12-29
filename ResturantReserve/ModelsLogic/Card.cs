using ResturantReserve.Models;

namespace ResturantReserve.ModelsLogic
{
    public class Card: CardModel
    {
        public event EventHandler? OnClick;


        public Card(string suit, int value) : base(value)
        {
            Suit = suit;
            Clicked += OnCardClick;
        }

        private void OnCardClick(object? sender, EventArgs e)
        {
            OnClick?.Invoke(this, EventArgs.Empty);
        }
        
    }
}
