using Pattern5Strategy.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern5Strategy.Strategy
{
    public class HazardousCargoStrategy : IFreightStrategy
    {
        private decimal Straxovka = 500.0m;
        private decimal StraxCof = 1.5m;
        private readonly StandardGroundStrategy _baseStrategy = new StandardGroundStrategy();

        public decimal CalculateCost(ShipmentOrder order)
        {
            
            decimal total = _baseStrategy.CalculateCost(order) * StraxCof + Straxovka;

            return total;
        }
    }
}
