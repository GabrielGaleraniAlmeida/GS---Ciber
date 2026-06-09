namespace PyrosVision.Console.Exceptions;

/// <summary>
/// Exceção lançada quando um foco de incêndio detectado está fora da área de cobertura (Estado de SP).
/// </summary>
public class FocoForaDeAreaException : Exception
{
    public DateTime TimestampErro { get; }

    public FocoForaDeAreaException(string message)
        : base(message)
    {
        TimestampErro = DateTime.UtcNow;
    }

    public FocoForaDeAreaException(string message, Exception innerException)
        : base(message, innerException)
    {
        TimestampErro = DateTime.UtcNow;
    }
}
