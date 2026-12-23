using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgeLogYar
{
    public class Logs
    {
        public class OLog : BridgeLog
        {
            public OLog(Imp tg) : base(tg) { }
            public override void Log(string text) => t.Write($"Заказ: {text}");
        }
        public class DLog : BridgeLog
        {
            public DLog(Imp tg) : base(tg) { }
            public override void Log(string text) => t.Write($"Доставка: {text}");
        }
        public class PLog : BridgeLog
        {
            public PLog(Imp tg) : base(tg) { }
            public override void Log(string text) => t.Write($"Оплата: {text}");
        }
    }
}
