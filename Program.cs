using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Products product = new Products("Book",1000,10);
            product.ShowProducts();
        }
    }
}
