using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GreenLightTaxi.ViewModel;

namespace GreenLightTaxi
{
    public partial class HistoryPage : Page
    {
        private readonly HistoryViewModel viewModel = new HistoryViewModel();

        public HistoryPage()
        {
            InitializeComponent();
            LoadHistory();
        }

        private void LoadHistory()
        {
            var trips = viewModel.GetHistory();

            var items = trips.Select(t => new TripView
            {
                Route = t.Route,
                Info = t.Info,
                RightText = t.RightText,
                RightColor = t.IsCancelled
                    ? new SolidColorBrush(Color.FromRgb(0xE7, 0x4C, 0x3C))
                    : new SolidColorBrush(Color.FromRgb(0x00, 0x00, 0x00))
            }).ToList();

            TripsList.ItemsSource = items;

            EmptyText.Visibility = items.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private class TripView
        {
            public string Route { get; set; }
            public string Info { get; set; }
            public string RightText { get; set; }
            public Brush RightColor { get; set; }
        }
    }
}