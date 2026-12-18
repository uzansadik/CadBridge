namespace CadBridge.Catia.Exceptions;

/// <summary>
/// Represents an error that occurs while connecting
/// to or starting a CATIA application.
/// </summary>
public sealed class CatiaConnectionException : Exception
{
    /// <summary>
    /// Initializes a new connection exception.
    /// </summary>
    /// <param name="message">The error message.</param>
    public CatiaConnectionException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new connection exception
    /// with an underlying exception.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">
    /// The underlying exception.
    /// </param>
    public CatiaConnectionException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }
}