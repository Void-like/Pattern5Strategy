using Pattern5Strategy.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern5Strategy.Strategy
{
    public class ColdChainStrategy : IFreightStrategy
    {
        private decimal CoolingForKm = 1;
        private decimal BaseForKm = 3;
        private decimal SwitchHladagent = 1000;

        public decimal CalculateCost(ShipmentOrder order)
        {
            decimal total = BaseForKm * order.Distance + CoolingForKm * order.Distance;

      
            if (order.Distance > 1000)
            {
                total += SwitchHladagent;
            }

            return total;
        }
    }
}
