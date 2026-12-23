using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageComposite.Calculators
{
    public class TaxCalculator : Visitor
    {
        public double Total { get; private set; }
        private const double TaxRate = 0.23;
        public override void VisitProduct(Product product) => Total += product.Price * TaxRate;
        public override void VisitBox(Box box) { }
    }
}
