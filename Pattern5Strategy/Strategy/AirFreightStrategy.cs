using Pattern5Strategy.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern5Strategy.Strategy
{
   
        public class AirFreightStrategy : IFreightStrategy
        {
        private decimal BaseStavka = 8.5m;

        public decimal CalculateCost(ShipmentOrder order)
            {
                double volumetricWeight = order.Volume * 167;
                double chargeableWeight = Math.Max(order.Weight, volumetricWeight);
                decimal total = BaseStavka * (decimal)chargeableWeight * (order.Distance / 100);

                return total;
            }
        }
}

