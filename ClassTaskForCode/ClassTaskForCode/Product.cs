using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassTaskForCode
{
    internal class Product
    {
        public string Name;
        public double Price;//double menasi onluk ededleri saxlamaq ucundur
        public int Count;
        public Product(string name, double price)
        {
            Name = name;
            Price = price;
           
        }
        public string Detail()
        {
            return $"Name: {Name}, Price: {Price}, Count: {Count}";
        }
        public double Discount(int percent)
        {
            return Price - (Price * percent / 100);
        }
    }
}
