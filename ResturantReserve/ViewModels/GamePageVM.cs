using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using ResturantReserve.Models;
using ResturantReserve.ModelsLogic;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ResturantReserve.ViewModels
{
    public partial class GamePageVM : ObservableObject
    {
        private readonly Game game;
        public string MyName => game.MyName;
        public string OpponentName => game.OpponentName;
        private readonly CardsSet deck;
        private readonly ObservableCollection<Card> myCards = new();
        public ObservableCollection<Card> MyCards => myCards;
        public ICommand TakeCardCommand { get; }
        public ICommand ResetGameCommand { get; }
        public ICommand SelectCardCommand { get; }

        public GamePageVM(Game game)
        {
            game.OnGameChanged += OnGameChanged;
            this.game = game;
            if (!game.IsHostUser)
                game.UpdateGuestUser(OnComplete);
            deck = new CardsSet(true);  
            deck.Reset(true);
            TakeCardCommand = new Command(TakePackageCard);
            ResetGameCommand = new Command(ResetGame);
            SelectCardCommand = new Command<Card>(SelectCard);

        }
        private void TakePackageCard()
        {
            Card card = deck.TakeCard();
            if (card != null)
            {
                myCards.Add(card);
                OnPropertyChanged(nameof(MyCards));  
            }
        }

        private void SelectCard(Card card) 
        {
            if (card != null)
            {
                if (card.Suit == "Peek")
                {
                    Toast.Make("הצצה!", ToastDuration.Short).Show();
                }
                else if (card.Suit == "Swap")
                {
                    Toast.Make("החלף!", ToastDuration.Short).Show();
                }
                else
                {
                    myCards.Remove(card);
                }

                OnPropertyChanged(nameof(MyCards));
            }
        }

        private void ResetGame()
        {
            myCards.Clear();
            deck.Reset(true);
            
            for (int i = 0; i < 4; i++)
                TakePackageCard();
        }

        private void OnGameChanged(object? sender, EventArgs e)
        {
            OnPropertyChanged(nameof(OpponentName));
        }

        private void OnComplete(Task task)
        {
            if (!task.IsCompletedSuccessfully)
                Toast.Make(Strings.JoinGameErr, CommunityToolkit.Maui.Core.ToastDuration.Long, 14);

        }

        public void AddSnapshotListener()
        {
            game.AddSnapshotListener();
        }

        public void RemoveSnapshotListener()
        {
            game.RemoveSnapshotListener();
        }
    }
}
