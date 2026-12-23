using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgeLogYar
{
    using System.IO;

    namespace BridgeLogYar
    {
        public class tx : Imp
        {
            public void Write(string message) => File.AppendAllText("log.txt", message + "\n");
        }
    }
}
