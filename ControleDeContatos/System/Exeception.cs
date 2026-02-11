
namespace System
{
    [Serializable]
    internal class Exeception : Exception
    {
        public Exeception()
        {
        }

        public Exeception(string? message) : base(message)
        {
        }

        public Exeception(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}