using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Menu
{
    public class ActionInMenu
    {

        public char NumberOfAction {  get; set; }
        public string Description { get; set; }
        public ActionInMenu(char numberOfAction, string description)
        {
            NumberOfAction = numberOfAction;
            Description = description;
        }
        public ActionInMenu() { }
    }
}
