using BLL.ClientAction;
using Common.IO;
using Common.Menu;
using DAL.Database;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.CartActions
{
    public class PrintProducts : MenuBuilder
    {
        public Inventories Inventories { get; set; }
        public ShoppingCart ShoppingCart { get; set; }
        
        public PrintProducts(Inventories inventories, ShoppingCart shoppingCart, IWriter writer, IReader reader):base(writer, reader)
        {
            Inventories = inventories;
            ShoppingCart = shoppingCart;

        }
        public override bool Run()
        {
            char index = '1';
            foreach (Product product in Inventories.InvetoryPerProduct.Keys)
            {
                Actions.Add(
                    new ActionInMenu(index, product.ToString() + (Inventories.InvetoryPerProduct[product].Available == 0 ? "Not availabale!!" : "")),
                    new AddProductToCart(ShoppingCart,product,Inventories));
                index++;
            }
            Actions.Add(new ActionInMenu(index++, "go back!!"), new BackAction());
            Actions.Add(new ActionInMenu(index, "Exit!!"), new ExitAction());
            bool result = base.Run();
            Actions.Clear();
            return result;
        }
    }
}
