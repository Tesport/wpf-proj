using System;
using System.Linq;
using GreenLightTaxi.Data;

namespace GreenLightTaxi.Model
{
    public class RouteInfo
    {
        public double DistanceKm { get; set; }
        public int Cost { get; set; }
        public int TimeMin { get; set; }
    }

    public class OrderService
    {
        public bool HasActiveOrder()
        {
            using (var db = new TaxiDbEntities())
                return db.Orders.Any(o => o.UserId == CurrentUser.Id && o.Status == "Создан");
        }

        public Order GetLastOrder()
        {
            using (var db = new TaxiDbEntities())
                return db.Orders
                    .Where(o => o.UserId == CurrentUser.Id)
                    .OrderByDescending(o => o.CreateDate)
                    .FirstOrDefault();
        }

        public bool IsAddressValid(string address)
        {
            return !string.IsNullOrWhiteSpace(address) && address.Length >= 5;
        }

        public RouteInfo CalculateRoute(string from, string to)
        {
            var rnd = new Random(from.Length + to.Length);
            double distanceKm = Math.Round(rnd.Next(20, 150) / 10.0, 1);

            const int baseFare = 100;
            const int perKm = 25;
            int cost = baseFare + (int)(distanceKm * perKm);

            int timeMin = (int)Math.Ceiling(distanceKm * 3);

            return new RouteInfo { DistanceKm = distanceKm, Cost = cost, TimeMin = timeMin };
        }

        public Order CreateOrder(string from, string to, int cost)
        {
            using (var db = new TaxiDbEntities())
            {
                var order = new Order
                {
                    UserId = CurrentUser.Id,
                    FromAddress = from,
                    ToAddress = to,
                    Cost = cost,
                    Status = "Создан",
                    CreateDate = DateTime.Now
                };
                db.Orders.Add(order);
                db.SaveChanges();
                return order;
            }
        }
    }
}