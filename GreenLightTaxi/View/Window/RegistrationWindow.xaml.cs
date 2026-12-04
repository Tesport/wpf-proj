using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GreenLightTaxi.ViewModel;

namespace GreenLightTaxi
{
    public partial class RegistrationWindow : Window
    {
        private readonly RegistrationViewModel viewModel = new RegistrationViewModel();

        public RegistrationWindow()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            var result = viewModel.Register(
                FioBox.Text,
                PhoneBox.Text,
                LoginBox.Text,
                PasswordBox.Password,
                PasswordConfirmBox.Password);

            MessageBox.Show(result.Message);
        }

        private void Login_Click(object sender, MouseButtonEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}