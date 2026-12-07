namespace BookStore.Auth
{
    public sealed class DatabaseUnavailableException : Exception
    {
        public DatabaseUnavailableException(string message, Exception? inner = null)
            : base(message, inner) { }
    }
}
