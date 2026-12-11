using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject360.Structural.Adaptee
{
    public class LegacyPaymentProcessor
    {
        public void MakePaymentInCents(int cents) =>
            Console.WriteLine($"[Adapter - Legacy Gateway] Charged {cents} cents (${cents / 100.0m:F2}).");
    }
}
