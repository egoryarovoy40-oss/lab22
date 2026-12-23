using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageComposite
{
    public abstract class Component
    {
        public string Name { get; set; }
        public abstract double GetPrice();
        public abstract void Print(int indent, List<string> output);
        public abstract void Accept(Visitor visitor);
    }
}
