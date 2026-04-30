using System;

namespace THE_CORE
{
    public class CriticalSystemException : Exception
    {
        public CriticalSystemException(string message) : base(message) { }
    }
}
