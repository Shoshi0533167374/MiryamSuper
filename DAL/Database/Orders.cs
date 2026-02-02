using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Database
{
    public class Orders
    {
        public LinkedList<Order> OrderList {  get; set; }
        public Orders()
        {
            OrderList = new LinkedList<Order>();
        }
    }
}
