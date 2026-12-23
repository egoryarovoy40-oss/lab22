using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageComposite
{
    public static class OrderFactory
    {
        private static Random rnd = new Random();
        public static Component CreateOrder()
        {
            var root = new Box { Name = "Заказ" };
            int maxLevel = rnd.Next(3, 7);          
            Fill(root, 1, maxLevel);
            return root;
        }
        private static void Fill(Box box, int level, int maxLevel)
        {
            int count = rnd.Next(1, 6);            
            for (int i = 0; i < count; i++)
            {
                if (level < maxLevel && rnd.Next(2) == 0)
                {
                    var child = new Box { Name = $"Коробка L{level}" };
                    Fill(child, level + 1, maxLevel);
                    box.Add(child);
                }
                else
                {
                    var product = CatalogFlyweight.All[rnd.Next(CatalogFlyweight.All.Count)];
                    box.Add(product);                
                }
            }
        }
    }
}
