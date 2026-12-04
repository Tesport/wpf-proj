using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GreenLightTaxi.Data;

namespace GreenLightTaxi.Model
{
    public class TripData
    {
        public string Route { get; set; }
        public string Info { get; set; }
        public string RightText { get; set; }
        public bool IsCancelled { get; set; }
    }

    public class HistoryService
    {
        public List<TripData> GetHistory()
        {
            using (var db = new TaxiDbEntities())
            {
                var orders = db.Orders
                    .Where(o => o.UserId == CurrentUser.Id &&
                                (o.Status == "Выполнен" || o.Status == "Отменен"))
                    .OrderByDescending(o => o.CreateDate)
                    .ToList();

                return orders.Select(o => new TripData
                {
                    Route = $"{o.FromAddress} ---> {o.ToAddress}",
                    Info = o.CreateDate.ToString("d MMMM yyyy | HH:mm", new CultureInfo("ru-RU")),
                    RightText = o.Status == "Отменен" ? "Отменена" : $"{o.Cost:0} руб.",
                    IsCancelled = o.Status == "Отменен"
                }).ToList();
            }
        }
    }
}