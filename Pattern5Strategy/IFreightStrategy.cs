using Pattern5Strategy.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern5Strategy
{
    public interface IFreightStrategy
    {
        decimal CalculateCost(ShipmentOrder order);

    }
}
