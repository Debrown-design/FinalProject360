using FinalProject360.Behavioral.Strategy_Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject360.Behavioral.Concrete_Strategies
{
    public class ExpressShippingStrategy : IShippingStrategy
    {
        public decimal CalculateCost(decimal orderWeightKg, decimal orderSubtotal) =>
            15.00m + (orderWeightKg * 2.50m);
      }
}
