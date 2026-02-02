using BLL.ClientAction;
using Common.IO;
using Common.Menu;
using DAL.Database;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.OrdersAction
{
    public class OrderMenu : MenuBuilder
    {
        public Orders Orders { get; set; }
        public OrderMenu(Orders orders, IWriter writer, IReader reader) : base(writer, reader)
        {
            Orders = orders;
        }
        public override bool Run()
        {
            Actions.Add(new ActionInMenu('1',"print all orders"),new PrintOrders(Orders,Writer,Reader));
            Actions.Add(new ActionInMenu('2',"to the best client"),new BestClient(Orders,Writer,Reader));
            Actions.Add(new ActionInMenu('3', "go back"), new BackAction());
            Actions.Add(new ActionInMenu('4', "Exit"), new ExitAction());
            bool result = base.Run();
            Actions.Clear();
            return result;
        }
    }
}
