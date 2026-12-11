using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject360.Structural.Target_Interface
{
    public interface IPaymentProcessor
    {
        void Pay(decimal amount);
    }
}
