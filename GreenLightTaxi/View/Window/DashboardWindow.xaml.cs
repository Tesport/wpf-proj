using System.Windows;
using System.Windows.Controls;
using GreenLightTaxi.ViewModel;

namespace GreenLightTaxi
{
    public partial class DashboardWindow : Window
    {
        private readonly DashboardViewModel viewModel = new DashboardViewModel();

        public DashboardWindow()
        {
            InitializeComponent();
            LoadUserInfo();
            MainFrame.Navigate(new OrderPage());
        }

        private void NavOrder_Checked(object s, RoutedEventArgs e) => MainFrame?.Navigate(new OrderPage());
        private void NavTrack_Checked(object s, RoutedEventArgs e) => MainFrame?.Navigate(new TrackPage());
        private void NavHistory_Checked(object s, RoutedEventArgs e) => MainFrame?.Navigate(new HistoryPage());
        private void NavPayment_Checked(object s, RoutedEventArgs e) => MainFrame?.Navigate(new PaymentPage());
        private void NavProfile_Checked(object s, RoutedEventArgs e) => MainFrame?.Navigate(new ProfilePage());

        private void LoadUserInfo()
        {
            var user = viewModel.GetCurrentUser();
            if (user == null) return;

            UserName.Text = viewModel.GetShortName(user);
            UserPhone.Text = user.Phone;
        }
    }
}