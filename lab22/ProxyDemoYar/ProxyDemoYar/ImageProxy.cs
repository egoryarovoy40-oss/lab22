using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProxyDemoYar
{
    public class ImageProxy : Image
    {
        private HeavyImage? r;
        public string Load()
        {
            r ??= new HeavyImage();
            return r.Load();
        }
    }
}
