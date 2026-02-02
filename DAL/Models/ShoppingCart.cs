using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public  class ShoppingCart
    {
        
        public IDictionary<Product, int> Products { get; set; } = new Dictionary<Product, int>();
        public Client Client { get; set; } 
        public ShoppingCart()
        {
        }
        public ShoppingCart(ShoppingCart shoppingCart)
        {
            Products = shoppingCart.Products;
            Client = shoppingCart.Client;
        }
        public ShoppingCart(Client client)
        {
            Products = new Dictionary<Product, int>();
            Client = client;
        }

    }
}
