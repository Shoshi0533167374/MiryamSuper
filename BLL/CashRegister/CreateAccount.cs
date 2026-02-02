using BLL.ClientAction;
using BLL.Notifications;
using Common.IO;
using Common.Menu;
using DAL.Database;
using DAL.Models;
using DAL.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;

namespace BLL.CashRegister
{
    public class CreateAccount : IAction
    {
        public EventHandler<string> InEndPurchase; 
        public ShoppingCart ShoppingCart { get; set; }
        public Discounts Discounts { get; set; }
        public Inventories Inventories { get; set; }
        public IWriter Writer { get; set; }
        public IReader Reader { get; set; }
        public Orders Orders { get; set; }
        public CreateAccount(ShoppingCart shoppingCart, Discounts discounts, Inventories inventories, IWriter writer, IReader reader, Orders orders)
        {
            ShoppingCart = shoppingCart;
            Discounts = discounts;
            Inventories = inventories;
            Writer = writer;
            Reader = reader;
            Orders = orders;
            EndPurchase endPurchase = new EndPurchase(Inventories,ShoppingCart,Orders);
            InEndPurchase += (sender, args) => endPurchase.UpdateInventory();
            InEndPurchase += (sender, args) => endPurchase.Notificate();
        }

        public bool Run()
        {
            double sum = TotalSum();
            double sumDiscount = TotalDiscounts();
            Writer.Write("Price without discounts:" + sum);
            Writer.Write("Final price with discounts:" + (sum - sumDiscount));
            Orders.OrderList.AddLast(new Order(ShoppingCart, Discounts.DiscountList, sum,sum- sumDiscount));
            InEndPurchase.Invoke(this,"s");
            Reader.ReadChar();
            Writer.Clear();
            return true;
        }
        private double TotalSum()
        {
            return ShoppingCart.Products.Sum(p => p.Value*p.Key.Price);
        }
        private double TotalDiscounts()
        {
            return Discounts.DiscountList.Sum(d => d.CalculateDiscount(ShoppingCart));
        }
    }
}
