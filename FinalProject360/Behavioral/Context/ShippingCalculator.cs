using FinalProject360.Behavioral.Strategy_Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject360.Behavioral.Context
{
    public class ShippingCalculator
    {
        private IShippingStrategy _strategy;

        public ShippingCalculator(IShippingStrategy strategy) 
        {
            _strategy = strategy;
        }

        public void SetStrategy(IShippingStrategy strategy) 
        {
            _strategy = strategy;
        }

        public decimal GetShippingTotal(decimal orderWeightKg, decimal orderSubtotal) =>
            _strategy.CalculateCost(orderWeightKg, orderSubtotal);
    }
}
