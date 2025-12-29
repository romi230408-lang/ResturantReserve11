using Microsoft.Maui.Controls.Shapes;
using Plugin.CloudFirestore;

namespace ResturantReserve.Models
{
    public class CardModel:ImageButton
    {
        private static readonly string[] cardsImage =
        {
            "startingCard.png","zero.png","one.png","two.png","three.png","four.png",
            "five.png","six.png","seven.png","eight.png","nine.png","peek.png","swap.png",
        };

        public int Value { get; set; }
        public string Suit { get; set; } = string.Empty;
        public bool IsEmpty => Value == 0;

        public CardModel(int value)
        {
          
            Value = value;
            if (value > 0)
                Source = cardsImage[ value - 1];
            Aspect = Aspect.AspectFit;
            HorizontalOptions = new LayoutOptions(LayoutAlignment.Start, false);
            WidthRequest = 100;
        }
    }
}
