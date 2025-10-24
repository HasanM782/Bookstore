using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassTaskForCode
{
    internal class Book : Product
    {
        public string Genre;
        public Book(string name, double price, string genre) : base(name, price)//burada base ile Product classina muraciet edirik
        {
            Genre = genre;//burada genre fieldini initialize edirik 
        }
        public string DetailBook()
        {
            return $"{Detail()}, Genre: {Genre}";
        }
    }
}
