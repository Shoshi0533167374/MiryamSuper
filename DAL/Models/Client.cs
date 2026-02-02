using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public  class Client
    {
        public string ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone {  get; set; }  
        public Client(string iD, string name, string phone)
        {
            ID = iD;
            Name = name;
            Phone = phone;
        }

        public Client()
        {
        }
    }
}
