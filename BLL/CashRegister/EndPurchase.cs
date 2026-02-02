using BLL.Notifications;
using DAL.Database;
using DAL.Models;
using DAL.Notifications;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.CashRegister
{
    public class EndPurchase
    {
      
        public Inventories Inventories { get; set; }
        public ShoppingCart ShoppingCart { get; set; }
        public Orders Orders { get; set; } 
        public EndPurchase(Inventories inventories, ShoppingCart shoppingCart, Orders orders)
        {
            Inventories = inventories;
            ShoppingCart = shoppingCart;
            Orders = orders;
        }

        public void UpdateInventory()
        {
            foreach (Product product in ShoppingCart.Products.Keys)
            {
                Inventories.InvetoryPerProduct[product].Committed -= ShoppingCart.Products[product];
                Inventories.InvetoryPerProduct[product].HandOn -= ShoppingCart.Products[product];
                if (Inventories.InvetoryPerProduct[product].HandOn == 0)
                {
                    OutOfInventory outOfInventory = new OutOfInventory(new ConsoleNotification(), product);
                }
            }
            ShoppingCart.Products.Clear();
        }
        public void Notificate()
        {
            AfterPurches afterPurches = new AfterPurches(Orders.OrderList.Last(), new ConsoleNotification());
            afterPurches.Notification.Target.Notificate(afterPurches.Notification.Content);
        }

    }
}
