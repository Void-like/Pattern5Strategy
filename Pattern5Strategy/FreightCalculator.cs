using Pattern5Strategy.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern5Strategy
{
    public class FreightCalculator
    {
        private IFreightStrategy _strategy;

        public void SetStrategy(IFreightStrategy strategy)
        {
            _strategy = strategy;
            throw new ArgumentNullException(nameof(strategy));
        }

        public decimal? GetTotalCost(ShipmentOrder order)
        {
            if (_strategy == null)
                throw new InvalidOperationException("Стратегия не установлена");

            return _strategy.CalculateCost(order);
        }

        public Dictionary<string, string> CompareStrategies(ShipmentOrder order, List<IFreightStrategy> strategies)
        {
            var results = new Dictionary<string, string>();

            foreach (var strategy in strategies)
            {
                decimal? cost = strategy.CalculateCost(order);
                string strategyName = strategy.GetType().Name.Replace("Strategy", "");

                if (cost.Value >= 0)
                {
                    results[strategyName] = $"{cost.Value} RUB";
                }
                else
                {
                    results[strategyName] = "Недоступно для этого типа груза";
                }
            }

            return results;
        }
    }
}
