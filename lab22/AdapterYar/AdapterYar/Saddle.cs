using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapterYar
{
    public class Saddle : Transport
    {
        private Mule m = new Mule();
        public override void Go(Road road) => m.Eat();
    }
}
