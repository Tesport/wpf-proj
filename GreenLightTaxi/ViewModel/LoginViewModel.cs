using GreenLightTaxi.Model;

namespace GreenLightTaxi.ViewModel
{
    public class LoginViewModel
    {
        private readonly AuthService authService = new AuthService();

        public bool Login(string login, string password)
        {
            return authService.Login(login, password);
        }
    }
}