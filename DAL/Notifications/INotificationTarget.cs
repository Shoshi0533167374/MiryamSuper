using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Notifications
{
    public interface INotificationTarget
    {
        public void Notificate(string content);
    }
}
