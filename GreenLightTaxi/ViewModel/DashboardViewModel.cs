using GreenLightTaxi.Data;
using GreenLightTaxi.Model;

namespace GreenLightTaxi.ViewModel
{
    public class DashboardViewModel
    {
        private readonly ProfileService profileService = new ProfileService();

        public User GetCurrentUser()
        {
            return profileService.GetCurrentUser();
        }

        public string GetShortName(User user)
        {
            string name = user.LastName;
            if (!string.IsNullOrWhiteSpace(user.FirstName))
                name += " " + user.FirstName[0] + ".";
            if (!string.IsNullOrWhiteSpace(user.MiddleName))
                name += user.MiddleName[0] + ".";
            return name;
        }
    }
}