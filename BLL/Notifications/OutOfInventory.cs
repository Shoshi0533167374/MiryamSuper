using DAL.Models;
using DAL.Notifications;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Notifications
{
    public class OutOfInventory
    {
        public Notification Notification { get; set; }
        public OutOfInventory(INotificationTarget target,Product product)
        {

            IDictionary<Product, int> products = new Dictionary<Product, int>();
            if (product != null)
            {
                products.Add(product, 0);
            }
            Notification = new Notification(target, $"{product} out of inventory!",products );
        }
    }
}
