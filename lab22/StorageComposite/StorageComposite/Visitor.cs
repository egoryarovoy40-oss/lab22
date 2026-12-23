using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageComposite
{
    public abstract class Visitor
    {
        public abstract void VisitProduct(Product product);
        public abstract void VisitBox(Box box);
    }
}
