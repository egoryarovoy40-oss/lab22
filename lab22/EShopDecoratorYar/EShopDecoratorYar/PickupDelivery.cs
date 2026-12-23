using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopDecoratorYar
{
    public class PickupDelivery : DeliverySystem
    {
        public override string Name => "Самовывоз";
        public override decimal GetCost(decimal orderSum) => 0m;
        public override string GetStatus() => "Готов к выдаче в пункте самовывоза";
    }
}
