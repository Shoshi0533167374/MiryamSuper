using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Database
{
    public class Manufacturers
    {
        public LinkedList<Manufacturer> ManufacturerList {  get; set; }
        public Manufacturers()
        {
            ManufacturerList = new LinkedList<Manufacturer>();  
        }

    }
}
