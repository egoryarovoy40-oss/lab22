using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace StorageComposite
{
    public class ProductData
    {
        public string name { get; set; }
        public double price { get; set; }
    }
    public static class CatalogFlyweight
    {
        private static List<Product> pool;
        public static List<Product> All
        {
            get
            {
                if (pool == null) Load();
                return pool;
            }
        }

        private static void Load()
        {
            string json = File.ReadAllText("storage.json");
            var data = JsonConvert.DeserializeObject<List<ProductData>>(json);
            pool = new List<Product>();
            foreach (var d in data)
                pool.Add(new Product { Name = d.name, Price = d.price });
        }
    }
}
