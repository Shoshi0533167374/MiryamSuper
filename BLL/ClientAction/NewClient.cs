using Common.IO;
using Common.Menu;
using DAL.Database;
using DAL.Models;

namespace BLL.ClientAction
{
    public class NewClient : IAction
    {
        public Client CurrentClient { get; set; }
        public Clients Clients { get; set; }
        public IWriter Writer { get; set; }
        public IReader Reader { get; set; }
        public NewClient( Client currentClient,Clients clients, IReader reader, IWriter writer)
        {
            CurrentClient = currentClient;
            Clients = clients;
            Reader = reader;
            Writer = writer;
        }
        public bool Run()
        {
            Writer.Write("Enter your Id, name, phone:");
            CurrentClient = new Client(Reader.ReadString(), Reader.ReadString(), Reader.ReadString());
            Clients.ClientList.AddLast(CurrentClient);
            UpdateInventory updateClient = new UpdateInventory(CurrentClient,Clients.ClientList.Last(),Writer);
            updateClient.Run();
            return true;
        }
    }
}
