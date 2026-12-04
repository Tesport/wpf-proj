using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.VisualBasic;
using GreenLightTaxi.ViewModel;

namespace GreenLightTaxi
{
    public partial class PaymentPage : Page
    {
        private readonly PaymentViewModel viewModel = new PaymentViewModel();

        public PaymentPage()
        {
            InitializeComponent();
            LoadCards();
        }

        private Brush Res(string key) => (Brush)Application.Current.FindResource(key);

        private void LoadCards()
        {
            var cards = viewModel.GetCards();

            var items = cards.Select(c =>
            {
                bool selected = viewModel.IsCardSelected(c.Id);
                return new CardView
                {
                    Id = c.Id,
                    Brand = c.Brand,
                    MaskedNumber = c.MaskedNumber,
                    Background = selected ? Res("CardSelected") : Brushes.White,
                    BorderBrush = selected ? Res("Primary") : Res("Border")
                };
            }).ToList();

            CardsList.ItemsSource = items;
            NoCardsText.Visibility = items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            RefreshCashHighlight();
        }

        private void RefreshCashHighlight()
        {
            bool cashSelected = viewModel.IsCashSelected();
            CashBorder.Background = cashSelected ? Res("CardSelected") : Brushes.White;
            CashBorder.BorderBrush = cashSelected ? Res("Primary") : Res("Border");
            CashBorder.BorderThickness = new Thickness(cashSelected ? 1.5 : 1);
        }

        private void Card_Click(object sender, RoutedEventArgs e)
        {
            var border = sender as FrameworkElement;
            if (border?.Tag == null) return;

            int id = (int)border.Tag;
            viewModel.SelectCard(id);
            LoadCards();
        }

        private void Cash_Click(object sender, RoutedEventArgs e)
        {
            viewModel.SelectCash();
            LoadCards();
        }

        private void AddCard_Click(object sender, RoutedEventArgs e)
        {
            string numberInput = Interaction.InputBox("Номер карты (16 цифр):", "Добавление карты", "");
            if (string.IsNullOrWhiteSpace(numberInput)) return;

            string digits = new string(numberInput.Where(char.IsDigit).ToArray());
            if (digits.Length != 16)
            {
                MessageBox.Show("Номер карты должен содержать 16 цифр.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string owner = Interaction.InputBox("Имя владельца:", "Добавление карты", "");
            if (string.IsNullOrWhiteSpace(owner)) return;

            string expire = Interaction.InputBox("Срок действия (ММ/ГГ):", "Добавление карты", "");
            if (string.IsNullOrWhiteSpace(expire)) return;

            viewModel.AddCard(digits, owner.Trim(), expire.Trim());
            LoadCards();
        }

        private void DeleteCard_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn?.Tag == null) return;

            int id = (int)btn.Tag;

            var confirm = MessageBox.Show("Удалить эту карту?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            viewModel.DeleteCard(id);
            viewModel.ClearSelectionIfCard(id);

            LoadCards();
        }

        private class CardView
        {
            public int Id { get; set; }
            public string Brand { get; set; }
            public string MaskedNumber { get; set; }
            public Brush Background { get; set; }
            public Brush BorderBrush { get; set; }
        }
    }
}