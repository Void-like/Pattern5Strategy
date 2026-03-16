using Pattern5Strategy.Strategy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern5Strategy
{
    public class StrategyFactory
    {
        private readonly Dictionary<string, Func<IFreightStrategy>> _strategies;

        public StrategyFactory()
        {
            _strategies = new Dictionary<string, Func<IFreightStrategy>>(StringComparer.OrdinalIgnoreCase)
            {
                ["STD"] = () => new StandardGroundStrategy(),
                ["AIR"] = () => new AirFreightStrategy(),
                ["HAZ"] = () => new HazardousCargoStrategy(),
                ["COLD"] = () => new ColdChainStrategy()
            };
        }

        public IFreightStrategy GetStrategy(string tariffCode)
        {
            if (string.IsNullOrWhiteSpace(tariffCode))
            {
                throw new ArgumentException("Код тарифа не может быть пустым");
            }
            if (_strategies.TryGetValue(tariffCode, out var strategyFactory))
            {
                return strategyFactory();
            }
            else
            {
                throw new ArgumentException($"Неизвестный код тарифа: {tariffCode}");
            }
        }

        public List<IFreightStrategy> GetAllStrategies()
        {
            var strategies = new List<IFreightStrategy>();
            foreach (var factory in _strategies.Values)
            {
                strategies.Add(factory());
            }
            return strategies;
        }

        public void RegisterStrategy(string code, Func<IFreightStrategy> factory)
        {
            _strategies[code] = factory;
        }
    }
}
