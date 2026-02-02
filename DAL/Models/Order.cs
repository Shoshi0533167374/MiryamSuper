using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class Order : ShoppingCart 
    {
        public LinkedList<DiscountBase> Discounts {  get; set; } = new LinkedList<DiscountBase>();
        public double PriceWithoutDiscount { get; set; }
        public double PricePaid { get; set; }
        public Order(ShoppingCart shoppingCart, LinkedList<DiscountBase> discounts, double priceWithoutDiscount, double pricePaid):base(shoppingCart)
        {
            Discounts = discounts;
            PriceWithoutDiscount = priceWithoutDiscount;
            PricePaid = pricePaid;
        }

        public Order()
        {
        }

        public override string? ToString()
        {
            return $"client: {Client.Name} price:{PricePaid}";
        }
    }
}
