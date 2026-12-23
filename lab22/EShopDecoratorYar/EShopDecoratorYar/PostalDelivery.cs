using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopDecoratorYar
{
    public class PostalDelivery : DeliverySystem
    {
        public override string Name => "Почтовая доставка";
        public override decimal GetCost(decimal orderSum) => 150m;
        public override string GetStatus() => "Посылка на почте";
    }
}
