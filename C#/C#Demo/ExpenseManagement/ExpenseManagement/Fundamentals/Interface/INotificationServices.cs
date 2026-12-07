using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data;
using MySql.Data.MySqlClient;

namespace ExpenseManagement.Fundamentals.Interface
{
    internal interface INotificationService
    {
        public void display()
        {
            Console.WriteLine("Hello World");
        }
        void NotificationStatus();
    }

    public class EmailNotification : INotificationService
    {
        public void NotificationStatus() // here we need to make method in public
        {
            
            Console.WriteLine("Notification send through Email...");
        }
    }

    public class MessengerNotification : INotificationService
    {
        public void NotificationStatus()
        {
            Console.WriteLine("Notification send through Messenger/SMS...");
        }
    }

    public class WhatsAppNotification : INotificationService
    {
        public void NotificationStatus()
        {
            Console.WriteLine("Notification send through WhatsApp...");
        }
    }

    internal class INotificationServices
    {
        public void Run()
        {
            INotificationService service = new WhatsAppNotification();
            service.display();
        }
    }
}

