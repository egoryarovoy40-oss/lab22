using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopDecoratorYar
{
    public class ExpressDeliverySystem : DeliverySystem
    {
        public override string Name => "Экспресс-доставка";
        public override decimal GetCost(decimal orderSum) => 700m;
        public override string GetStatus() => TrackStatus();
        public string TrackStatus()
        {
            return "Экспресс: заказ в пути";
        }
        public decimal CalculateExpressCost(decimal orderSum)
        {
            return 700m + orderSum * 0.10m;
        }
    }
}
