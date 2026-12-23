using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProxyDemoYar
{
    public class HeavyImage : Image
    {
        public HeavyImage()
        {
            Thread.Sleep(2000);
        }
        public string Load() => "Картинка загружена с диска (тяжёлый объект)";
    }
}
