using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Database
{
    public class Inventories
    {
        public IDictionary<Product, Inventory> InvetoryPerProduct {  get; set; }
        public Inventories()
        {
            InvetoryPerProduct = new Dictionary<Product, Inventory>();
        }

    }
}
