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
    public class PrintCart : MenuBuilder
    {
        public Inventories Inventories { get; set; }
        public ShoppingCart ShoppingCart { get; set; }
        
        public PrintCart(Inventories inventories, ShoppingCart shoppingCart, IWriter writer, IReader reader):base(writer, reader)
        {
            Inventories = inventories;
            ShoppingCart = shoppingCart;

        }
        public override bool Run()
        {
            char index = '1';
            foreach (Product product in ShoppingCart.Products.Keys)
            {
                Actions.Add(
                    new ActionInMenu(index, product.ToString()+" * " + ShoppingCart.Products[product]),
                    new RemoveProductFromCart(ShoppingCart,product,Inventories));
                index++;
            }
            Actions.Add(new ActionInMenu(index++, "clean cart"), new RemoveAllProducts(ShoppingCart,Inventories));
            Actions.Add(new ActionInMenu(index++, "go back!!"), new BackAction());
            Actions.Add(new ActionInMenu(index, "Exit!!"), new ExitAction());
            bool result = base.Run();
            Actions.Clear();
            return result;
        }
    }
}
