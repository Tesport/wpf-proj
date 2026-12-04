using GreenLightTaxi.Data;
using GreenLightTaxi.Model;

namespace GreenLightTaxi.ViewModel
{
    public class OrderViewModel
    {
        private readonly OrderService orderService = new OrderService();

        public RouteInfo Route { get; private set; }

        public bool HasActiveOrder() => orderService.HasActiveOrder();
        public bool IsPaymentSelected() => !string.IsNullOrEmpty(CurrentUser.SelectedPayment);
        public bool IsAddressValid(string address) => orderService.IsAddressValid(address);

        public void Calculate(string from, string to)
        {
            Route = orderService.CalculateRoute(from, to);
        }

        public Order CreateOrder(string from, string to)
        {
            return orderService.CreateOrder(from, to, Route.Cost);
        }

        public Order GetLastOrder() => orderService.GetLastOrder();
    }
}