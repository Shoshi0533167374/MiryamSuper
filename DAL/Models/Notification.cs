using DAL.Notifications;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace DAL.Models
{
    public class Notification
    {
        
        public INotificationTarget Target { get; set; }
        public string Content { get; set; }
        public IDictionary<Product,int> Products { get; set; } 
        public Notification(INotificationTarget target, string content, IDictionary<Product,int> products)
        {
            Target = target;
            Content = content;
            Products = products;
        }

        public Notification()
        {

        }
    }
}
