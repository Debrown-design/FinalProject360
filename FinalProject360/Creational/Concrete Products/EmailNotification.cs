using FinalProject360.Creational.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject360.Creational
{
    public class EmailNotification : INotification
    {
       public void Send(string message) => 
            Console.WriteLine($"[Factory Method - Email] {message}");
    }
}
