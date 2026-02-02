using Common.Menu;
using DAL;
using DAL.Database;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.CartActions
{
    public class RemoveProductFromCart : IAction
    {
        public ShoppingCart ShoppingCart { get; set; }
        public Product Product { get; set; }
        public Inventories Inventory { get; set; }
        public RemoveProductFromCart(ShoppingCart shoppingCart, Product product, Inventories inventory)
        {
            ShoppingCart = shoppingCart;
            Product = product;
            Inventory = inventory;
        }

        public bool Run()
        {
            if (!ShoppingCart.Products.ContainsKey(Product))
            {
                return false;
            }
            if (ShoppingCart.Products[Product] == 1)
            {
                ShoppingCart.Products.Remove(Product);  
            }
            else
            {
                ShoppingCart.Products[Product]--;
            }
            Inventory.InvetoryPerProduct[Product].Available++;
            Inventory.InvetoryPerProduct[Product].Committed--;
            return true;
        }
    }
}
