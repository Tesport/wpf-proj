using System;
using System.Linq;
using System.Threading.Tasks;
using GreenLightTaxi.Data;

namespace GreenLightTaxi.Model
{
    public class DriverInfo
    {
        public string DriverName { get; set; }
        public string CarInfo { get; set; }
        public string Eta { get; set; }
        public string Rating { get; set; }
    }

    public class TrackingService
    {
        public Order GetActiveOrder()
        {
            using (var db = new TaxiDbEntities())
                return db.Orders.FirstOrDefault(o => o.UserId == CurrentUser.Id && o.Status == "Создан");
        }

        public DriverInfo GetDriverInfo(int orderId)
        {
            using (var db = new TaxiDbEntities())
            {
                var tracking = db.Trackings.FirstOrDefault(t => t.OrderId == orderId);
                if (tracking == null) return null;

                var driver = db.Drivers.FirstOrDefault(d => d.Id == tracking.DriverId);
                if (driver == null) return null;

                return new DriverInfo
                {
                    DriverName = $"{driver.LastName} {driver.FirstName}",
                    CarInfo = $"{driver.CarModel}   {driver.CarNumber}",
                    Eta = $"{tracking.EtaMinutes} мин",
                    Rating = driver.Rating.ToString("0.0")
                };
            }
        }

        public async Task AssignDriverAfterDelay(int orderId)
        {
            await Task.Delay(30000);

            using (var db = new TaxiDbEntities())
            {
                var order = db.Orders.FirstOrDefault(o => o.Id == orderId);
                if (order != null && order.Status == "Создан")
                {
                    bool alreadyAssigned = db.Trackings.Any(t => t.OrderId == orderId);
                    if (!alreadyAssigned)
                    {
                        var freeDrivers = db.Drivers.Where(d => d.IsAvailable).ToList();
                        if (freeDrivers.Count > 0)
                        {
                            var rnd = new Random();
                            var driver = freeDrivers[rnd.Next(freeDrivers.Count)];

                            db.Trackings.Add(new Tracking
                            {
                                OrderId = orderId,
                                DriverId = driver.Id,
                                EtaMinutes = rnd.Next(2, 10)
                            });
                            db.SaveChanges();
                        }
                    }
                }
            }
        }

        public bool LeaveReview(int orderId, int rating, string comment)
        {
            using (var db = new TaxiDbEntities())
            {
                var order = db.Orders.FirstOrDefault(o => o.Id == orderId);
                if (order == null) return false;

                db.Reviews.Add(new Review
                {
                    OrderId = orderId,
                    TripRate = rating,
                    DriverRate = rating,
                    Comment = comment
                });
                order.Status = "Выполнен";
                db.SaveChanges();
                return true;
            }
        }

        public bool RequiresPenalty(DateTime createDate)
        {
            return (DateTime.Now - createDate).TotalMinutes >= 5;
        }

        public void CancelOrder(int orderId, bool withPenalty)
        {
            using (var db = new TaxiDbEntities())
            {
                var order = db.Orders.FirstOrDefault(o => o.Id == orderId);
                if (order == null) return;

                if (withPenalty)
                    db.Penalties.Add(new Penalty { OrderId = orderId, Amount = 50 });

                order.Status = "Отменен";
                db.SaveChanges();
            }
        }
    }
}