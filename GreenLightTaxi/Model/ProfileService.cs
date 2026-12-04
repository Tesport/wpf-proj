using System.Linq;
using GreenLightTaxi.Data;

namespace GreenLightTaxi.Model
{
    public class ProfileService
    {
        public User GetCurrentUser()
        {
            using (var db = new TaxiDbEntities())
                return db.Users.FirstOrDefault(u => u.Id == CurrentUser.Id);
        }

        public int GetCompletedTripsCount()
        {
            using (var db = new TaxiDbEntities())
                return db.Orders.Count(o => o.UserId == CurrentUser.Id && o.Status == "Выполнен");
        }

        public string TripWord(int n)
        {
            int n100 = n % 100;
            if (n100 >= 11 && n100 <= 14) return "поездок";
            switch (n % 10)
            {
                case 1: return "поездка";
                case 2:
                case 3:
                case 4: return "поездки";
                default: return "поездок";
            }
        }

        public void UpdateFio(string last, string first, string middle)
        {
            using (var db = new TaxiDbEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.Id == CurrentUser.Id);
                if (user == null) return;
                user.LastName = last;
                user.FirstName = first;
                user.MiddleName = middle;
                db.SaveChanges();

                CurrentUser.LastName = user.LastName;
                CurrentUser.FirstName = user.FirstName;
                CurrentUser.MiddleName = user.MiddleName;
            }
        }

        public void UpdatePhone(string phone)
        {
            using (var db = new TaxiDbEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.Id == CurrentUser.Id);
                if (user == null) return;
                user.Phone = phone;
                db.SaveChanges();
            }
        }

        public bool IsLoginTaken(string login)
        {
            using (var db = new TaxiDbEntities())
                return db.Users.Any(u => u.Login == login && u.Id != CurrentUser.Id);
        }

        public void UpdateLogin(string login)
        {
            using (var db = new TaxiDbEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.Id == CurrentUser.Id);
                if (user == null) return;
                user.Login = login;
                db.SaveChanges();
                CurrentUser.Login = login;
            }
        }

        public void UpdatePassword(string password)
        {
            using (var db = new TaxiDbEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.Id == CurrentUser.Id);
                if (user == null) return;
                user.Password = password;
                db.SaveChanges();
            }
        }
    }
}