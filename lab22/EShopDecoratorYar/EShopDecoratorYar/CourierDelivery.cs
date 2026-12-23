using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopDecoratorYar
{
    public class CourierDelivery : DeliverySystem
    {
        public override string Name => "Курьерская доставка";
        public override decimal GetCost(decimal orderSum) => 300m;
        public override string GetStatus() => "Курьер назначен";
    }
}
