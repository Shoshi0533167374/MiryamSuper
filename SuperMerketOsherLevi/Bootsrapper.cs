using BLL.CartActions;
using BLL.CashRegister;
using BLL.ClientAction;
using BLL.OrdersAction;
using Common.IO;
using Common.Menu;
using DAL.Database;
using DAL.Discounts;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarketOsherLevi
{
    public class Bootsrapper
    {
        public Clients Clients { get; set; }
        public Manufacturers Manufacturers {  get; set; }
        public Inventories Invetories {  get; set; }
        public Orders Orders { get; set; }
        public IWriter Writer { get; set; }
        public IReader Reader { get; set; }
        public Client CurrentClient { get; set; }
        public ShoppingCart ShoppingCart { get; set; }
        public Discounts Discounts { get; set; }

        public Bootsrapper() { }
        public void Run()
        {
            UpdateDB();
            bool result = EnterClient();
            UpdateCart();
            BuildMenu(result);
        }
        public bool EnterClient()
        {
            ClientMenu clientMenu = new ClientMenu(Clients,CurrentClient, Writer, Reader);
            return clientMenu.Run();
        }
        public void UpdateCart()
        {
            ShoppingCart = new ShoppingCart(CurrentClient);
        }
        public void BuildMenu(bool result)
        {

            MenuBuilder menuBuilder = new MenuBuilder(Writer,Reader);
            menuBuilder.Actions.Add(new ActionInMenu('1', "The products list"), new PrintProducts(Invetories,ShoppingCart,Writer,Reader));
            menuBuilder.Actions.Add(new ActionInMenu('2', "your cart"), new PrintCart(Invetories, ShoppingCart, Writer, Reader));
            menuBuilder.Actions.Add(new ActionInMenu('3', "Edit shopping account"), new CreateAccount(ShoppingCart,Discounts,Invetories,Writer,Reader,Orders));
            menuBuilder.Actions.Add(new ActionInMenu('4',"Actions on orders"),new OrderMenu(Orders,Writer,Reader));
            menuBuilder.Actions.Add(new ActionInMenu('5', "Exit!"), new ExitAction());
            while (result)
            {
                result = menuBuilder.Run();
            }

        }
        public void UpdateDB()
        {
            Clients = new Clients();
            Manufacturers = new Manufacturers();
            Invetories = new Inventories();
            Orders = new Orders();
            Writer = new ConsoleWriter();
            Reader = new ConsoleReader();
            Discounts = new Discounts();
            CurrentClient = new Client();

            Clients.ClientList.AddLast(new Client("123456", "Nachman", "0534185564"));
            Clients.ClientList.AddLast(new Client("456789", "Menashe", "0527564485"));
            Clients.ClientList.AddLast(new Client("789123", "Yerucham", "055468972"));

            Manufacturers.ManufacturerList.AddLast(new Manufacturer(1,"Osem"));
            Manufacturers.ManufacturerList.AddLast(new Manufacturer(2,"Tara"));
            Manufacturers.ManufacturerList.AddLast(new Manufacturer(3,"Berman"));
            Manufacturers.ManufacturerList.AddLast(new Manufacturer(4,"Ilit"));

            Invetories.InvetoryPerProduct.Add(new Product("Bamba", 123, 2.5, Manufacturers.ManufacturerList.ElementAt(0)),new Inventory(12,0,12));
            Invetories.InvetoryPerProduct.Add(new Product("Bisli", 456, 2.9, Manufacturers.ManufacturerList.ElementAt(0)),new Inventory(22,0,22));
            Invetories.InvetoryPerProduct.Add(new Product("Milk", 789, 7, Manufacturers.ManufacturerList.ElementAt(1)),new Inventory(2,0,2));
            Invetories.InvetoryPerProduct.Add(new Product("Cheese", 987,10.9, Manufacturers.ManufacturerList.ElementAt(1)),new Inventory(28,0,28));
            Invetories.InvetoryPerProduct.Add(new Product("Bread", 654,8, Manufacturers.ManufacturerList.ElementAt(2)),new Inventory(15,0,15));
            Invetories.InvetoryPerProduct.Add(new Product("Chocolate", 321,12, Manufacturers.ManufacturerList.ElementAt(3)),new Inventory(8,0,8));
            Invetories.InvetoryPerProduct.Add(new Product("Mastik", 111, 1.2, Manufacturers.ManufacturerList.ElementAt(3)),new Inventory(30,0,30));
      
            Discounts.DiscountList.AddLast(new DiscountPerProduct(456,DateTime.Now.AddMonths(1),Invetories.InvetoryPerProduct.Keys.Single(p=>p.SKU==123),2.3));
            Discounts.DiscountList.AddLast(new DiscountPerCart(123,DateTime.Now.AddMonths(1),20));
        }
       
    }
}
