using Common.Menu;
using DAL;
using DAL.Database;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.CartActions
{
    public class RemoveAllProducts : IAction
    {
        public ShoppingCart ShoppingCart { get; set; }
        public Inventories Inventory { get; set; }
        public RemoveAllProducts(ShoppingCart shoppingCart, Inventories inventory)
        {
            ShoppingCart = shoppingCart;
            Inventory = inventory;
        }

        public bool Run()
        {
            foreach (Product product in ShoppingCart.Products.Keys)
            {
                Inventory.InvetoryPerProduct[product].Available += ShoppingCart.Products[product];
                Inventory.InvetoryPerProduct[product].Committed -= ShoppingCart.Products[product];
                ShoppingCart.Products.Remove(product);
            }
            return true;
        }
    }
}
