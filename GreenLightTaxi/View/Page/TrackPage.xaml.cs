using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using GreenLightTaxi.ViewModel;

namespace GreenLightTaxi
{
    public partial class TrackPage : Page
    {
        private readonly TrackViewModel viewModel = new TrackViewModel();
        private int currentOrderId;
        private DateTime currentOrderDate;
        private int selectedRating;
        private TextBlock[] stars;
        private bool etaSequenceStarted;

        public TrackPage()
        {
            InitializeComponent();
            stars = new[] { Star1, Star2, Star3, Star4, Star5 };
            LoadOrder();
        }

        private Brush Res(string key) => (Brush)Application.Current.FindResource(key);

        private void LoadOrder()
        {
            var order = viewModel.GetActiveOrder();

            if (order == null)
            {
                currentOrderId = 0;
                FromValue.Text = "—";
                ToValue.Text = "—";
                CostValue.Text = "—";
                DriverName.Text = "—";
                CarInfo.Text = "—";
                DriverRating.Text = "—";
                EtaText.Text = "—";
                EtaLabel.Text = "Приблизительное время прибытия";
                etaSequenceStarted = false;

                ReviewButton.IsEnabled = false;
                CancelButton.IsEnabled = false;
                CommentBox.IsEnabled = false;
                CommentBox.Text = string.Empty;
                ResetStars();
                return;
            }

            currentOrderId = order.Id;
            currentOrderDate = order.CreateDate;

            FromValue.Text = order.FromAddress;
            ToValue.Text = order.ToAddress;
            CostValue.Text = $"{order.Cost:0} руб.";

            var driver = viewModel.GetDriverInfo(order.Id);
            if (driver != null)
            {
                DriverName.Text = driver.DriverName;
                CarInfo.Text = driver.CarInfo;
                EtaText.Text = driver.Eta;
                DriverRating.Text = driver.Rating;

                // запускаем смену статуса один раз
                if (!etaSequenceStarted)
                {
                    etaSequenceStarted = true;
                    _ = RunEtaSequence();
                }
            }
            else
            {
                DriverName.Text = "Поиск водителя...";
                CarInfo.Text = "—";
                EtaText.Text = "—";
                DriverRating.Text = "—";

                _ = AssignAndRefresh(order.Id);
            }

            ReviewButton.IsEnabled = true;
            CancelButton.IsEnabled = true;
            CommentBox.IsEnabled = true;
        }

        // ждём назначения водителя, затем обновляем интерфейс
        private async Task AssignAndRefresh(int orderId)
        {
            await viewModel.AssignDriverAfterDelay(orderId);
            LoadOrder();
        }

        private async Task RunEtaSequence()
        {
            await Task.Delay(10000);   // через 10 сек после назначения
            EtaLabel.Text = "Водитель ожидает";

            await Task.Delay(10000);   // ещё через 10 сек
            EtaLabel.Text = "Приблизительное время в пути";
        }

        private void Star_Click(object sender, MouseButtonEventArgs e)
        {
            if (currentOrderId == 0) return;

            var tb = sender as TextBlock;
            if (tb?.Tag == null) return;

            selectedRating = int.Parse(tb.Tag.ToString());
            PaintStars(selectedRating);
        }

        private void PaintStars(int rating)
        {
            for (int i = 0; i < stars.Length; i++)
                stars[i].Foreground = i < rating ? Res("Amber") : Res("StarGray");
        }

        private void ResetStars()
        {
            selectedRating = 0;
            PaintStars(0);
        }

        private void Review_Click(object sender, RoutedEventArgs e)
        {
            if (currentOrderId == 0) return;

            if (selectedRating == 0)
            {
                MessageBox.Show("Поставьте оценку поездке (от 1 до 5 звёзд).",
                    "Оценка не указана", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool ok = viewModel.LeaveReview(currentOrderId, selectedRating, CommentBox.Text.Trim());
            if (!ok) { LoadOrder(); return; }

            MessageBox.Show("Спасибо за отзыв! Поездка завершена.", "Готово",
                MessageBoxButton.OK, MessageBoxImage.Information);

            LoadOrder();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            if (currentOrderId == 0) return;

            if (!viewModel.RequiresPenalty(currentOrderDate))
            {
                var confirm = MessageBox.Show("Отменить заказ?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirm != MessageBoxResult.Yes) return;

                viewModel.CancelOrder(currentOrderId, false);

                MessageBox.Show("Заказ отменён.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                var confirm = MessageBox.Show(
                    "С момента создания заказа прошло более 5 минут.\n" +
                    "При отмене будет списан штраф 50 руб.\n\nОтменить заказ?",
                    "Отмена со штрафом", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (confirm != MessageBoxResult.Yes) return;

                viewModel.CancelOrder(currentOrderId, true);

                MessageBox.Show("Штраф 50 руб. списан.\nЗаказ отменён.",
                    "Штраф списан", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            LoadOrder();
        }
    }
}