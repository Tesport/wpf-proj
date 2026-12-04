using GreenLightTaxi.Model;

namespace GreenLightTaxi.ViewModel
{
    public class RegistrationViewModel
    {
        private readonly AuthService authService = new AuthService();

        public RegisterResult Register(string fio, string phone, string login,
                                       string password, string passwordConfirm)
        {
            return authService.Register(fio, phone, login, password, passwordConfirm);
        }
    }
}