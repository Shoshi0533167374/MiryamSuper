using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public abstract class DiscountBase
    {
        
        public ulong SKU { get; set; }
        public DateTime Validity { get; set; }
        protected DiscountBase(ulong sKU, DateTime validity)
        {
            SKU = sKU;
            Validity = validity;
        }

        public abstract double CalculateDiscount(ShoppingCart shoppingCart);
      
    }
}
