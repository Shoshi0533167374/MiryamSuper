using System;
using System.Collections.Generic;
using System.Text;

namespace Common.IO
{
    public class ConsoleWriter : IWriter
    {
        public void Clear()
        {
            Console.Clear();
        }

        public void Write(string content)
        {
            Console.WriteLine(content);
        }
    }
}
