using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Notifications
{
    public class ConsoleNotification : INotificationTarget
    {
        public void Notificate(string content)
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.WriteLine(content);
            Console.BackgroundColor = ConsoleColor.Black;
        }
    }
}
