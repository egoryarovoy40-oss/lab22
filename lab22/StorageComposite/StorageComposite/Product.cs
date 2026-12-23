using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageComposite
{
    public class Product : Component
    {
        public double Price { get; set; }
        public override double GetPrice() => Price;
        public override void Print(int indent, List<string> output)
        {
            output.Add(new string(' ', indent * 2) + $"[Продукт] {Name} — {Price}");
        }
        public override void Accept(Visitor visitor) => visitor.VisitProduct(this);
    }
}
