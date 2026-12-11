using FinalProject360.Behavioral.Strategy_Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject360.Behavioral.Concrete_Strategies
{
    public class PickupShippingStrategy : IShippingStrategy
    {
        public decimal CalculateCost(decimal orderWeightKg, decimal orderSubtotal) => 0.00m;
    }
}
