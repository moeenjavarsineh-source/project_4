using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project1
{
    internal class Products
    {
        private string Name;
        private int Price;
        private int Inventory;
        public Products( string name,int price, int inventory) 
        {
            Name = name;
            Price = price;
            Inventory = inventory;
        }
        public void ShowProducts()
        {
            Console.WriteLine($"name:{Name},price{Price},inventory:{Inventory}");
        }
    }
}
