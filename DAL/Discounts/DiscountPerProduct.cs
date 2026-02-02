using DAL.Database;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Discounts
{
    public class DiscountPerProduct : DiscountBase
    {
        public Product Product { get; set; }
        public double NewPrice { get; set; }
        public DiscountPerProduct(ulong SKU, DateTime validity, Product product, double newPrice): base(SKU, validity)
        {
            Product = product;
            NewPrice = newPrice;
        }

        public override double CalculateDiscount(ShoppingCart shoppingCart)
        {
            if (Validity < DateTime.Now)
            {
                return 0;
            }
            if (shoppingCart.Products.ContainsKey(Product))
            {
                return (Product.Price - NewPrice) * shoppingCart.Products[Product];
            }
            return 0;
        }
    }
}
