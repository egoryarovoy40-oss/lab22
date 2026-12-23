using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageComposite.Calculators
{
    public class DeliveryCostCalculator : Visitor
    {
        public double Total { get; private set; }
        private const double DeliveryRate = 0.05;   
        private const double BoxPack = 50;     
        public override void VisitProduct(Product product) => Total += product.Price * DeliveryRate;
        public override void VisitBox(Box box) => Total += BoxPack;                
    }
}
