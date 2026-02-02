using System;
using System.Collections.Generic;
using System.Text;

namespace Common.IO
{
    public class ConsoleReader : IReader
    {
        public char ReadChar()
        {
            char[] c = Console.ReadLine().ToCharArray();
            return c.Length>0?c[0]:'1';
        }

        public string ReadString()
        {
            return Console.ReadLine();
        }
    }
}
