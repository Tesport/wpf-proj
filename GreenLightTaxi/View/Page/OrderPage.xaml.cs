using System;
using System.Windows;
using System.Windows.Controls;
using GreenLightTaxi.ViewModel;

namespace GreenLightTaxi
{
    public partial class OrderPage : Page
    {
        private readonly OrderViewModel viewModel = new OrderViewModel();

        public OrderPage()
        {
            InitializeComponent();
        }

        private void OrderTaxi_Click(object sender, RoutedEventArgs e)
        {
            string from = FromBox.Text.Trim();
            string to = ToBox.Text.Trim();

            if (viewModel.HasActiveOrder())
            {
                MessageBox.Show("У вас уже есть активный заказ. Дождитесь его завершения или отмените.",
                    "Заказ невозможен", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!viewModel.IsPaymentSelected())
            {
                MessageBox.Show("Сначала выберите способ оплаты на странице «Способы оплаты».",
                    "Способ оплаты не выбран", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!viewModel.IsAddressValid(from))
            {
                MessageBox.Show("Проверьте адрес подачи", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!viewModel.IsAddressValid(to))
            {
                MessageBox.Show("Проверьте адрес назначения", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            viewModel.Calculate(from, to);

            DistanceValue.Text = $"{viewModel.Route.DistanceKm:0.0} км";
            PriceValue.Text = $"{viewModel.Route.Cost} руб.";
            TimeValue.Text = $"{viewModel.Route.TimeMin} мин";

            var confirm = MessageBox.Show(
                $"Маршрут: {from} → {to}\n" +
                $"Расстояние: {viewModel.Route.DistanceKm:0.0} км\n" +
                $"Стоимость: {viewModel.Route.Cost} руб.\n" +
                $"Время в пути: {viewModel.Route.TimeMin} мин\n\n" +
                "Подтвердить заказ?",
                "Подтверждение заказа",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes)
                return;

            try
            {
                var order = viewModel.CreateOrder(from, to);
                MessageBox.Show(
                    $"Заказ №{order.Id} успешно создан!\nСтатус: {order.Status}",
                    "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении заказа:\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RepeatOrder_Click(object sender, RoutedEventArgs e)
        {
            var lastOrder = viewModel.GetLastOrder();
            if (lastOrder == null)
            {
                MessageBox.Show("У вас ещё нет ни одной поездки для повтора.",
                    "Нет поездок", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            FromBox.Text = lastOrder.FromAddress;
            ToBox.Text = lastOrder.ToAddress;

            viewModel.Calculate(lastOrder.FromAddress, lastOrder.ToAddress);
            DistanceValue.Text = $"{viewModel.Route.DistanceKm:0.0} км";
            PriceValue.Text = $"{viewModel.Route.Cost} руб.";
            TimeValue.Text = $"{viewModel.Route.TimeMin} мин";
        }

        private void ResetForm()
        {
            FromBox.Text = string.Empty;
            ToBox.Text = string.Empty;
            DistanceValue.Text = "-- км";
            PriceValue.Text = "-- руб.";
            TimeValue.Text = "-- мин";
        }
    }
}