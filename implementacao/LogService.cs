using PyrosVision.Console.Interfaces;

namespace PyrosVision.Console.Services;

/// <summary>
/// Serviço de logging com audit trail para o sistema Pyros Vision.
/// Integra requisito de Cibersegurança: monitoramento e coleta de logs.
/// 
/// CONTROLE DE SEGURANÇA: Logging com timestamps ISO 8601,
/// hashing de integridade e registro de ações do sistema.
/// </summary>
public class LogService
{
    private readonly string _caminhoLog;
    private readonly ICriptografia _criptografia;
    private readonly List<string> _logsEmMemoria;

    public LogService(ICriptografia criptografia)
    {
        _criptografia = criptografia;
        _logsEmMemoria = new List<string>();

        string logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        Directory.CreateDirectory(logDir);
        _caminhoLog = Path.Combine(logDir, "audit_log.txt");
    }

    /// <summary>
    /// Registra uma entrada de log com timestamp UTC e hash de integridade.
    /// </summary>
    public void Registrar(string categoria, string mensagem, string? usuario = null)
    {
        string timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
        string user = usuario ?? "SISTEMA";
        string logEntry = $"[{timestamp}] [{categoria}] [{user}] {mensagem}";

        // Gera hash para integridade do log
        string hash = _criptografia.GerarHash(logEntry);
        string logComHash = $"{logEntry} | HASH: {hash[..16]}";

        _logsEmMemoria.Add(logComHash);

        try
        {
            File.AppendAllText(_caminhoLog, logComHash + Environment.NewLine);
        }
        catch (IOException)
        {
            // Falha silenciosa no log — não deve interromper operação
        }
    }

    /// <summary>
    /// Registra acesso ao sistema (autenticação).
    /// </summary>
    public void RegistrarAcesso(string usuario, bool sucesso)
    {
        string status = sucesso ? "SUCESSO" : "FALHA";
        Registrar("ACESSO", $"Tentativa de login: {status}", usuario);
    }

    /// <summary>
    /// Registra operação de detecção.
    /// </summary>
    public void RegistrarDeteccao(string detector, int focosDetectados)
    {
        Registrar("DETECÇÃO", $"Detector '{detector}' encontrou {focosDetectados} foco(s)");
    }

    /// <summary>
    /// Registra despacho de drone.
    /// </summary>
    public void RegistrarDespacho(string drone, string alvo)
    {
        Registrar("DESPACHO", $"Drone {drone} despachado para: {alvo}");
    }

    /// <summary>
    /// Registra operação de criptografia.
    /// </summary>
    public void RegistrarCriptografia(string operacao)
    {
        Registrar("SEGURANÇA", $"Operação de criptografia: {operacao}");
    }

    /// <summary>
    /// Exibe os últimos logs no console.
    /// </summary>
    public void ExibirLogs(int quantidade = 20)
    {
        System.Console.WriteLine();
        System.Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        System.Console.WriteLine("║              📋  AUDIT LOG — PYROS VISION                   ║");
        System.Console.WriteLine("║              Módulo de Monitoramento de Logs                 ║");
        System.Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");

        var logs = _logsEmMemoria.TakeLast(quantidade).ToList();

        if (logs.Count == 0)
        {
            System.Console.WriteLine("║  (nenhum log registrado)                                   ║");
        }
        else
        {
            foreach (var log in logs)
            {
                // Colore baseado na categoria
                if (log.Contains("[ACESSO]"))
                    System.Console.ForegroundColor = ConsoleColor.Cyan;
                else if (log.Contains("[SEGURANÇA]"))
                    System.Console.ForegroundColor = ConsoleColor.Magenta;
                else if (log.Contains("[DETECÇÃO]"))
                    System.Console.ForegroundColor = ConsoleColor.Yellow;
                else if (log.Contains("[DESPACHO]"))
                    System.Console.ForegroundColor = ConsoleColor.Green;
                else
                    System.Console.ForegroundColor = ConsoleColor.Gray;

                // Trunca se muito longo
                string logFormatado = log.Length > 58 ? log[..55] + "..." : log;
                System.Console.WriteLine($"║  {logFormatado,-58}║");
            }
        }

        System.Console.ResetColor();
        System.Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
        System.Console.WriteLine($"║  Total de registros: {_logsEmMemoria.Count,-37}║");
        System.Console.WriteLine($"║  Arquivo: audit_log.txt                                    ║");
        System.Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
    }

    /// <summary>
    /// Retorna o total de logs registrados.
    /// </summary>
    public int TotalLogs => _logsEmMemoria.Count;
}
