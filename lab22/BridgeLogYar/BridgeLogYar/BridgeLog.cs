using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgeLogYar
{
    public abstract class BridgeLog
    {
        protected Imp t;
        public BridgeLog(Imp tg) { t = tg; }
        public abstract void Log(string text);
    }
}
