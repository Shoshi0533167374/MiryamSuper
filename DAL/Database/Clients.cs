using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Database
{
    public class Clients
    {
        public LinkedList<Client> ClientList {  get; set; }
        public Clients()
        {
            ClientList = new LinkedList<Client>();
        }

    }
}
