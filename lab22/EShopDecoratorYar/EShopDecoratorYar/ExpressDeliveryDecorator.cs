using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopDecoratorYar
{
    public class ExpressDeliveryDecorator : DeliverySystem
    {
        private readonly DeliverySystem _inner;
        private readonly ExpressDeliverySystem _express = new();
        public ExpressDeliveryDecorator(DeliverySystem inner) => _inner = inner;
        public override string Name => $"Экспресс + {_inner.Name}";
        public override decimal GetCost(decimal orderSum) =>
            _inner.GetCost(orderSum) + _express.CalculateExpressCost(orderSum);
        public override string GetStatus() =>
            $"{_inner.GetStatus()} | {_express.TrackStatus()}";
    }
}
