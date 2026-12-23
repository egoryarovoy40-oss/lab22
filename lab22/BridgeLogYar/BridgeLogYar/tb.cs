using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgeLogYar
{
    public class tb : Imp
    {
        private TextBox b;
        public tb(TextBox bx) { b = bx; }
        public void Write(string message) => b.AppendText(message + "\r\n");
    }
}
