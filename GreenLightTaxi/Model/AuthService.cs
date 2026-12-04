using System;
using System.Linq;
using GreenLightTaxi.Data;

namespace GreenLightTaxi.Model
{
    public class RegisterResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class AuthService
    {
        public bool Login(string login, string password)
        {
            using (var db = new TaxiDbEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.Login == login && u.Password == password);
                if (user == null) return false;

                CurrentUser.Id = user.Id;
                CurrentUser.Login = user.Login;
                CurrentUser.FirstName = user.FirstName;
                CurrentUser.LastName = user.LastName;
                CurrentUser.MiddleName = user.MiddleName;
                return true;
            }
        }

        public RegisterResult Register(string fioRaw, string phoneRaw, string login,
                                       string password, string passwordConfirm)
        {
            var fio = fioRaw.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
            if (fio.Count != 3)
                return new RegisterResult { Success = false, Message = "Введите Фамилию, Имя и Отчество через пробел!" };

            string phone = new string(phoneRaw.Where(char.IsDigit).ToArray());
            if (phone.Length == 11 && phone.StartsWith("7")) { }
            else if (phone.Length == 11 && phone.StartsWith("8")) phone = "7" + phone.Substring(1);
            else if (phone.Length == 10) phone = "7" + phone;
            else
                return new RegisterResult { Success = false, Message = "Неправильно введенный номер телефона!" };

            using (var db = new TaxiDbEntities())
            {
                if (db.Users.Any(u => u.Login == login))
                    return new RegisterResult { Success = false, Message = "Пользователь с таким логином уже существует!" };
                if (db.Users.Any(u => u.Phone == phone))
                    return new RegisterResult { Success = false, Message = "Пользователь с таким телефоном уже существует!" };
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                return new RegisterResult { Success = false, Message = "Пароль должен содержать минимум 8 символов!" };

            if (password != passwordConfirm)
                return new RegisterResult { Success = false, Message = "Пароли не совпадают" };

            using (var db = new TaxiDbEntities())
            {
                try
                {
                    var user = new User
                    {
                        LastName = fio[0],
                        FirstName = fio[1],
                        MiddleName = fio[2],
                        Phone = phone,
                        Login = login,
                        Password = password
                    };
                    db.Users.Add(user);
                    db.SaveChanges();
                    return new RegisterResult { Success = true, Message = "Пользователь успешно зарегистрирован!" };
                }
                catch
                {
                    return new RegisterResult { Success = false, Message = "Введите корректные данные!" };
                }
            }
        }
    }
}