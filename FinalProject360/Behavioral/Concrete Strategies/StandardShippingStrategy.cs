using FinalProject360.Behavioral.Strategy_Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject360.Behavioral.Concrete_Strategies
{
    public class StandardShippingStrategy : IShippingStrategy
    {
        public decimal CalculateCost(decimal orderWeightKg, decimal orderSubtotal) =>
            5.00m + (orderWeightKg * 1.25m);
    }
}
