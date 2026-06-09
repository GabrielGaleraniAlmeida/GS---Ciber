namespace PyrosVision.Console.Exceptions;

/// <summary>
/// Exceção lançada quando uma leitura de sensor é inválida ou corrompida.
/// Sistemas críticos espaciais devem tratar erros de sensores de forma específica.
/// </summary>
public class SensorException : Exception
{
    public string DeviceId { get; }
    public DateTime TimestampErro { get; }

    public SensorException(string deviceId, string message)
        : base($"[Sensor {deviceId}] {message}")
    {
        DeviceId = deviceId;
        TimestampErro = DateTime.UtcNow;
    }

    public SensorException(string deviceId, string message, Exception innerException)
        : base($"[Sensor {deviceId}] {message}", innerException)
    {
        DeviceId = deviceId;
        TimestampErro = DateTime.UtcNow;
    }
}
