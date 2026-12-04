using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenLightTaxi.Model
{
    public static class CurrentUser
    {
        public static int Id { get; set; }
        public static string Login { get; set; }
        public static string LastName { get; set; }
        public static string FirstName { get; set; }
        public static string MiddleName { get; set; }
        public static string SelectedPayment { get; set; }

        public static void Clear()
        {
            Id = 0;
            Login = null;
            LastName = null;
            FirstName = null;
            MiddleName = null;
            SelectedPayment = null;
        }
    }
}
