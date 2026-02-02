using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class Product
    {
        public string Name { get; set; } = string.Empty;
        public ulong SKU { get; set; }
        public double Price { get; set; }
        public Manufacturer Manufacturer { get; set; }
        public Product(string name, ulong sKU, double price, Manufacturer manufacturer)
        {
            Name = name;
            SKU = sKU;
            Price = price;
            Manufacturer = manufacturer;
        }

        public Product()
        {
        }

        public override string? ToString()
        {
            return Name+"   "+Price+"₪   by "+Manufacturer.Name;
        }//0548510016 - Metrix In Haifa
    }
}
