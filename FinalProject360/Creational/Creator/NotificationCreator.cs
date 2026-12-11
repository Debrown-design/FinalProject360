using FinalProject360.Creational.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject360.Creational.Creator
{
    public abstract class NotificationCreator
    {
        public abstract INotification CreateNotification();

        public void Notify(string message)
        {
            INotification notification = CreateNotification();
            notification.Send(message);
        }
    }
}
