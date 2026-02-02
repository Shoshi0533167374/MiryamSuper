using Common.IO;
using Common.Menu;
using DAL.Database;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.ClientAction
{
    public class ClientMenu : MenuBuilder
    {
        public Clients Clients { get; set; }
        public Client CurrentClient { get; set; }
        public ClientMenu(Clients clients, Client currentClient, IWriter writer, IReader reader):base(writer, reader) 
        {
            Clients = clients;
            CurrentClient = currentClient;
        }
        public bool Run()
        {
            char index = '1';
            foreach (Client client in Clients.ClientList)
            {
                Actions.Add(new ActionInMenu(index, client.Name), new UpdateInventory(CurrentClient,client, Writer));
                index++;
            }
            Actions.Add(new ActionInMenu(index++,"new client"),new NewClient(CurrentClient,Clients, Reader,Writer));
            Actions.Add(new ActionInMenu(index,"Exit"),new ExitAction());
            return base.Run();
        }

    }
}
