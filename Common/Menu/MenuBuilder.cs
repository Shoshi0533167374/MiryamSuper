using Common.IO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Menu
{
    public class MenuBuilder : IAction
    {
       
        public IDictionary<ActionInMenu, IAction> Actions {  get; set; }  
        public IWriter Writer { get; set; }
        public IReader Reader { get; set; }
        public MenuBuilder(IWriter writer, IReader reader)
        {
            Writer = writer;
            Actions = new Dictionary<ActionInMenu, IAction>();
            Reader = reader;
        }

        public virtual bool Run()
        {
            foreach (ActionInMenu action in Actions.Keys) 
            {
                Writer.Write(action.NumberOfAction+" "+action.Description);
            }
            char choise = Reader.ReadChar();
            Reader.ReadString();
            Writer.Clear();
            bool result = Actions.Single(a => a.Key.NumberOfAction==choise).Value.Run();
            return result;
        }
    }
}
