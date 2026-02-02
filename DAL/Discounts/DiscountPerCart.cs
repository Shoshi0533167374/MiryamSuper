using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Discounts
{
    public class DiscountPerCart : DiscountBase
    {
        public int Present {  get; set; }
        public DiscountPerCart(ulong SKU, DateTime validity, int present):base(SKU, validity)
        {
            Present = present;
        }

        public override double CalculateDiscount(ShoppingCart shoppingCart)
        {
            if(Validity < DateTime.Now)
            {
                return 0;
            }
            return shoppingCart.Products.Sum(p => p.Key.Price*p.Value) * ((double)Present / 100);
        }
    }
}
