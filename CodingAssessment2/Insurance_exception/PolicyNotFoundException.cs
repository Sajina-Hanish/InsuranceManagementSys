namespace Insurance_exception
{
    public class PolicyNotFoundException : Exception
    {
        public PolicyNotFoundException() { }

        public PolicyNotFoundException(string message) : base(message) { }

        public PolicyNotFoundException(string message, Exception inner) : base(message, inner) { }
    }
}
