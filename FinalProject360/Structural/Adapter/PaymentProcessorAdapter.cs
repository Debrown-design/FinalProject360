using FinalProject360.Structural.Adaptee;
using FinalProject360.Structural.Target_Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject360.Structural.Adapter
{
    public class PaymentProcessorAdapter : IPaymentProcessor
    {
        private readonly LegacyPaymentProcessor _legacyProcessor;

        public PaymentProcessorAdapter(LegacyPaymentProcessor legacyPayment)
        {
            _legacyProcessor = legacyPayment;
        }

        public void Pay(decimal amount) 
        { 
            int cents = (int)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
            _legacyProcessor.MakePaymentInCents(cents);
        }
    }
}
