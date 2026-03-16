using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern5Strategy.Models
{
    public class ShipmentOrder
    {
        public double Weight { get; set; }      
        public double Volume { get; set; }      
        public int Distance { get; set; }        
        public CargoType Type { get; set; }     
        public bool IsUrgent { get; set; }         
    }
}
