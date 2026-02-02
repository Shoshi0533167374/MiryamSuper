using Common.Menu;
using DAL.Database;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.CartActions
{
    public class AddProductToCart : IAction
    {
        public ShoppingCart ShoppingCart { get; set; }
        public Product Product { get; set; }
        public Inventories Inventory { get; set; }
        public AddProductToCart(ShoppingCart shoppingCart, Product product, Inventories inventory)
        {
            ShoppingCart = shoppingCart;
            Product = product;
            Inventory = inventory;
        }

        public bool Run()
        {

            if (Inventory.InvetoryPerProduct[Product].Available < 1)
            {
                return false;
            }
            if (ShoppingCart.Products.ContainsKey(Product))
            {
                ShoppingCart.Products[Product]++;
            }
            else
            {
                ShoppingCart.Products.Add(Product,1);
            }
            Inventory.InvetoryPerProduct[Product].Available--;
            Inventory.InvetoryPerProduct[Product].Committed++;
  
            return true;
        }
    }
}
