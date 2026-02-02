using Common.IO;
using Common.Menu;
using DAL.Database;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.OrdersAction
{
    public class PrintOrders : IAction
    {
        public Orders Orders { get; set; }
        public IWriter Writer { get; set; }
        public IReader Reader { get; set; }
        public PrintOrders(Orders orders, IWriter writer, IReader reader)
        {
            Orders = orders;
            Writer = writer;
            Reader = reader;
        }
        public bool Run()
        {
           foreach(Order order in Orders.OrderList)
            {
                Writer.Write(order.ToString());
            }
            Reader.ReadChar();
            Writer.Clear();
            return true;

        }
    }
}
