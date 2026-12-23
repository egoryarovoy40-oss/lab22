using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopDecoratorYar
{
    public abstract class DeliverySystem
    {
        public abstract string Name { get; }          
        public abstract decimal GetCost(decimal orderSum);   
        public abstract string GetStatus();                  
    }
}
