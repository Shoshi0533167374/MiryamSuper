using Common.IO;
using Common.Menu;
using DAL.Database;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.OrdersAction
{
    public class BestClient : IAction
    {
        public Orders Orders { get; set; }
        public IWriter Writer { get; set; }
        public IReader Reader { get; set; }
        public BestClient(Orders orders, IWriter writer, IReader reader)
        {
            Orders = orders;
            Writer = writer;
            Reader = reader;
        }
        public bool Run()
        {
            var ordersPerClient = Orders.OrderList.GroupBy(o => o.Client);
            var bestClient = ordersPerClient.Max(o=>o.Sum(order=>order.PricePaid));
            Writer.Write(bestClient.ToString());
            Reader.ReadChar();
            Writer.Clear();
            return true;

        }
    }
}
