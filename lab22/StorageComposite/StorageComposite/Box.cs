using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageComposite
{
    public class Box : Component
    {
        public List<Component> Children { get; } = new List<Component>();
        public void Add(Component c) => Children.Add(c);
        public override double GetPrice()
        {
            double sum = 0;
            foreach (var c in Children) sum += c.GetPrice();
            return sum;
        }
        public override void Print(int indent, List<string> output)
        {
            output.Add(new string(' ', indent * 2) + $"[Коробка] {Name}");
            foreach (var c in Children) c.Print(indent + 1, output);
        }
        public override void Accept(Visitor visitor)
        {
            foreach (var c in Children) c.Accept(visitor);   
            visitor.VisitBox(this);                          
        }
    }
}
