using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapterYar
{
    public interface Road { }
    public abstract class Transport
    {
        public abstract void Go(Road road);
    }
}
