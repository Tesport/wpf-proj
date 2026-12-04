using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GreenLightTaxi.ViewModel;

namespace GreenLightTaxi
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel viewModel = new LoginViewModel();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text;
            string password = PasswordBox.Password;

            if (viewModel.Login(login, password))
            {
                new DashboardWindow().Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка входа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Register_Click(object sender, MouseButtonEventArgs e)
        {
            var reg = new RegistrationWindow();
            reg.Show();
            this.Close();
        }
    }
}