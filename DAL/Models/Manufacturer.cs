using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public  class Manufacturer
    {
      
        public int ID {  get; set; }
        public string Name { get; set; } = string.Empty;
        public Manufacturer(int iD, string name)
        {
           ID = iD;
           Name = name;
        }

        public Manufacturer()
        {
        }
    }
}
