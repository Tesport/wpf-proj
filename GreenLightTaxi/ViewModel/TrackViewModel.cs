using System;
using System.Threading.Tasks;
using GreenLightTaxi.Data;
using GreenLightTaxi.Model;

namespace GreenLightTaxi.ViewModel
{
    public class TrackViewModel
    {
        private readonly TrackingService trackingService = new TrackingService();

        public Order GetActiveOrder() => trackingService.GetActiveOrder();
        public DriverInfo GetDriverInfo(int orderId) => trackingService.GetDriverInfo(orderId);
        public Task AssignDriverAfterDelay(int orderId) => trackingService.AssignDriverAfterDelay(orderId);
        public bool LeaveReview(int orderId, int rating, string comment)
            => trackingService.LeaveReview(orderId, rating, comment);
        public bool RequiresPenalty(DateTime createDate) => trackingService.RequiresPenalty(createDate);
        public void CancelOrder(int orderId, bool withPenalty) => trackingService.CancelOrder(orderId, withPenalty);
    }
}