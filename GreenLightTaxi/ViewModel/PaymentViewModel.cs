using System.Collections.Generic;
using GreenLightTaxi.Model;

namespace GreenLightTaxi.ViewModel
{
    public class PaymentViewModel
    {
        private readonly PaymentService paymentService = new PaymentService();

        public List<CardData> GetCards() => paymentService.GetCards();
        public void AddCard(string digits, string owner, string expire)
            => paymentService.AddCard(digits, owner, expire);
        public void DeleteCard(int id) => paymentService.DeleteCard(id);

        public bool IsCardSelected(int id) => CurrentUser.SelectedPayment == $"card:{id}";
        public bool IsCashSelected() => CurrentUser.SelectedPayment == "cash";
        public void SelectCard(int id) => CurrentUser.SelectedPayment = $"card:{id}";
        public void SelectCash() => CurrentUser.SelectedPayment = "cash";

        public void ClearSelectionIfCard(int id)
        {
            if (CurrentUser.SelectedPayment == $"card:{id}")
                CurrentUser.SelectedPayment = null;
        }
    }
}