using GreenLightTaxi.Model;
using GreenLightTaxi.ViewModel;
using Microsoft.VisualBasic;
using System.Windows;
using System.Windows.Controls;

namespace GreenLightTaxi
{
    public partial class ProfilePage : Page
    {
        private readonly ProfileViewModel viewModel = new ProfileViewModel();

        public ProfilePage()
        {
            InitializeComponent();
            LoadProfile();
        }

        private void LoadProfile()
        {
            var user = viewModel.GetCurrentUser();
            if (user == null)
            {
                MessageBox.Show("Не удалось загрузить данные пользователя.");
                return;
            }

            string fio = $"{user.LastName} {user.FirstName} {user.MiddleName}".Trim();

            string shortName = user.LastName + " " + user.FirstName;
            if (!string.IsNullOrWhiteSpace(user.MiddleName))
                shortName += " " + user.MiddleName[0] + ".";

            HeaderName.Text = shortName;
            HeaderPhone.Text = user.Phone;

            int trips = viewModel.GetCompletedTripsCount();
            HeaderTrips.Text = $"{trips} {viewModel.TripWord(trips)}";

            FioValue.Text = fio;
            PhoneValue.Text = user.Phone;
            LoginValue.Text = user.Login;
            PasswordValue.Text = user.Password;
        }

        private void EditFio_Click(object sender, RoutedEventArgs e)
        {
            var user = viewModel.GetCurrentUser();
            if (user == null) return;

            string last = Interaction.InputBox("Фамилия:", "Изменение ФИО", user.LastName);
            if (string.IsNullOrWhiteSpace(last)) return;

            string first = Interaction.InputBox("Имя:", "Изменение ФИО", user.FirstName);
            if (string.IsNullOrWhiteSpace(first)) return;

            string middle = Interaction.InputBox("Отчество:", "Изменение ФИО", user.MiddleName ?? "");

            viewModel.UpdateFio(last.Trim(), first.Trim(), middle.Trim());
            LoadProfile();
        }

        private void EditPhone_Click(object sender, RoutedEventArgs e)
        {
            var user = viewModel.GetCurrentUser();
            if (user == null) return;

            string phone = Interaction.InputBox("Новый номер телефона:", "Изменение телефона", user.Phone);
            if (string.IsNullOrWhiteSpace(phone)) return;

            viewModel.UpdatePhone(phone.Trim());
            LoadProfile();
        }

        private void EditLogin_Click(object sender, RoutedEventArgs e)
        {
            var user = viewModel.GetCurrentUser();
            if (user == null) return;

            string login = Interaction.InputBox("Новый логин:", "Изменение логина", user.Login);
            if (string.IsNullOrWhiteSpace(login)) return;
            login = login.Trim();

            if (viewModel.IsLoginTaken(login))
            {
                MessageBox.Show("Этот логин уже занят.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            viewModel.UpdateLogin(login);
            LoadProfile();
        }

        private void EditPassword_Click(object sender, RoutedEventArgs e)
        {
            var user = viewModel.GetCurrentUser();
            if (user == null) return;

            string pass = Interaction.InputBox("Новый пароль:", "Изменение пароля", user.Password);
            if (string.IsNullOrWhiteSpace(pass)) return;

            if (pass.Length < 8)
            {
                MessageBox.Show("Пароль должен быть не короче 8 символов.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            viewModel.UpdatePassword(pass);
            LoadProfile();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var confirm = MessageBox.Show("Выйти из аккаунта?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            CurrentUser.Clear();

            new LoginWindow().Show();
            Window.GetWindow(this)?.Close();
        }
    }
}