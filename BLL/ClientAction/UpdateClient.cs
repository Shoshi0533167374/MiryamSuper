using Common.IO;
using Common.Menu;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.ClientAction
{
    public class UpdateInventory : IAction
    {
        public Client CurrentClient { get; set; }
        public Client Client { get; set; }
        public IWriter Writer { get; set; }
        public UpdateInventory(Client currentClient,Client client, IWriter writer) 
        {

            CurrentClient = currentClient;
            Client = client;
            Writer = writer;
        }
        public bool Run()
        {
            CurrentClient = Client;
            Writer.Write("Hello "+CurrentClient.Name);
            return true;
        }
    }
}
