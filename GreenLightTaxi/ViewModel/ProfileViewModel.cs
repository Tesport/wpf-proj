using GreenLightTaxi.Data;
using GreenLightTaxi.Model;

namespace GreenLightTaxi.ViewModel
{
    public class ProfileViewModel
    {
        private readonly ProfileService profileService = new ProfileService();

        public User GetCurrentUser() => profileService.GetCurrentUser();
        public int GetCompletedTripsCount() => profileService.GetCompletedTripsCount();
        public string TripWord(int n) => profileService.TripWord(n);

        public void UpdateFio(string last, string first, string middle)
            => profileService.UpdateFio(last, first, middle);
        public void UpdatePhone(string phone) => profileService.UpdatePhone(phone);
        public bool IsLoginTaken(string login) => profileService.IsLoginTaken(login);
        public void UpdateLogin(string login) => profileService.UpdateLogin(login);
        public void UpdatePassword(string password) => profileService.UpdatePassword(password);
    }
}