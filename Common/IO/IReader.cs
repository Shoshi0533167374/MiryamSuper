using System;
using System.Collections.Generic;
using System.Text;

namespace Common.IO
{
    public interface IReader
    {
        public char ReadChar();
        public string ReadString();
    }
}
