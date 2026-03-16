using Pattern5Strategy.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern5Strategy.Strategy
{
    public class StandardGroundStrategy : IFreightStrategy
    {
        private decimal StavkaforKm = 2.5m;
        private decimal WeightRatePerKg = 0.1m;
        private double KgSkidka = 100;
        private decimal Skidka = 0.95m;

        public decimal CalculateCost(ShipmentOrder order)
        {

            decimal total = StavkaforKm * order.Distance + (decimal)order.Weight * WeightRatePerKg * order.Distance;
            if (order.Weight > KgSkidka)
            {
                total = total * Skidka;
            }

            return total;
        }
    }
}
