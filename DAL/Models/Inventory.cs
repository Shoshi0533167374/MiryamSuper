using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public  class Inventory
    {
        public int Available { get; set; }
        public int Committed { get; set; }
        public int HandOn { get; set; }
        public Inventory(int available, int committed, int handOn)
        {
            Available = available;
            Committed = committed;
            HandOn = handOn;
        }
        public Inventory() { }

    }
}
