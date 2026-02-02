using DAL.Models;
using DAL.Notifications;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Notifications
{
    public class AfterPurches
    {
        public Notification Notification { get; set; }
        public AfterPurches(Order order,INotificationTarget target)
        {
            Notification = new Notification(target,"The purchase completed successfully!!",order.Products);
        }
        

    }
}
