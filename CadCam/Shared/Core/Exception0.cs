using System;

internal class Exception0 : Exception
{
    internal Exception0()
        : base("Please contact customer service.")
    {
    }

    public Exception0(string message) : base(message)
    {
    }

    public Exception0(string message, Exception innerException) : base(message, innerException)
    {
    }
}
