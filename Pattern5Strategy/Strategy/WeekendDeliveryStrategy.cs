using Pattern5Strategy.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Pattern5Strategy.Strategy
{
    public class WeekendDeliveryStrategy : IFreightStrategy
    {
        private decimal WeekendDoplata = 1.2m;
        private readonly StandardGroundStrategy _baseStrategy = new StandardGroundStrategy();

        public decimal CalculateCost(ShipmentOrder order)
        {
            decimal baseCost = _baseStrategy.CalculateCost(order);


            if (DateTime.Now.DayOfWeek == DayOfWeek.Sunday)
            {
                baseCost *= WeekendDoplata;
            }

            return baseCost;
        }
    }
}
