using System;

namespace THE_CORE.Exceptions
{
    public class CriticalSystemException : Exception
    {
        public CriticalSystemException(string message) : base(message) { }
    }
}
