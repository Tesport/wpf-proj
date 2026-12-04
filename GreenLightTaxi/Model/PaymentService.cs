using System.Collections.Generic;
using System.Linq;
using GreenLightTaxi.Data;

namespace GreenLightTaxi.Model
{
    public class CardData
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string MaskedNumber { get; set; }
    }

    public class PaymentService
    {
        public List<CardData> GetCards()
        {
            using (var db = new TaxiDbEntities())
            {
                return db.Cards
                    .Where(c => c.UserId == CurrentUser.Id)
                    .ToList()
                    .Select(c => new CardData
                    {
                        Id = c.Id,
                        Brand = DetectBrand(c.CardNumber),
                        MaskedNumber = MaskNumber(c.CardNumber)
                    })
                    .ToList();
            }
        }

        public void AddCard(string cardNumberDigits, string owner, string expire)
        {
            using (var db = new TaxiDbEntities())
            {
                db.Cards.Add(new Card
                {
                    UserId = CurrentUser.Id,
                    CardNumber = cardNumberDigits,
                    OwnerName = owner,
                    ExpireDate = expire
                });
                db.SaveChanges();
            }
        }

        public void DeleteCard(int id)
        {
            using (var db = new TaxiDbEntities())
            {
                var card = db.Cards.FirstOrDefault(c => c.Id == id);
                if (card != null)
                {
                    db.Cards.Remove(card);
                    db.SaveChanges();
                }
            }
        }

        public string DetectBrand(string number)
        {
            if (string.IsNullOrEmpty(number)) return "CARD";
            char first = number[0];
            if (first == '4') return "VISA";
            if (first == '5' || first == '2') return "MC";
            return "CARD";
        }

        public string MaskNumber(string number)
        {
            if (string.IsNullOrEmpty(number) || number.Length < 4)
                return "**** **** **** ****";
            string last4 = number.Substring(number.Length - 4);
            return "**** **** **** " + last4;
        }
    }
}