using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Database
{
    public class Discounts
    {
        public LinkedList<DiscountBase> DiscountList {  get; set; }
        public Discounts()
        {
            DiscountList = new LinkedList<DiscountBase>();  
        }

    }
}
