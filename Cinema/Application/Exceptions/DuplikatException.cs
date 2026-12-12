using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Exceptions
{
    public class DuplikatException : Exception
    {
        public DuplikatException(string poruka, Exception? unutrasnja = null) : base(poruka, unutrasnja)
        {
        }
    }
}
