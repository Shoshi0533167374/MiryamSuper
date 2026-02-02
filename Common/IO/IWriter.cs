using System;
using System.Collections.Generic;
using System.Text;

namespace Common.IO
{
    public interface IWriter
    {
        public void Write(string content);
        public void Clear();
    }
}
