using System;

namespace BusinessObjects
{
    public class HospitalException : Exception
    {
        public HospitalException(string message) : base(message) { }
    }
}
