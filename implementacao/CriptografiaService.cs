using System.Security.Cryptography;
using System.Text;
using PyrosVision.Console.Interfaces;

namespace PyrosVision.Console.Services;

/// <summary>
/// Implementação de ICriptografia usando AES-256-CBC.
/// Integra requisito de Cibersegurança: criptografia de dados sensíveis.
/// 
/// CONTROLE DE SEGURANÇA: Criptografia AES-256 para proteção de dados
/// de sensores IoT e logs de alertas do sistema Pyros Vision.
/// </summary>
public class CriptografiaService : ICriptografia
{
    // Chave AES-256 (32 bytes) — Em produção, usar Azure Key Vault ou similar
    private readonly byte[] _chave;
    private readonly byte[] _iv;

    public CriptografiaService()
    {
        // Gera chave determinística para demonstração
        // Em produção: usar gerenciamento seguro de chaves (HSM/Key Vault)
        _chave = SHA256.HashData(Encoding.UTF8.GetBytes("PyrosVision-SecureKey-2026-GS-FIAP"));
        _iv = MD5.HashData(Encoding.UTF8.GetBytes("PyrosVision-IV-GS"));
    }

    /// <summary>
    /// Criptografa texto usando AES-256-CBC.
    /// </summary>
    public string Criptografar(string textoPlano)
    {
        if (string.IsNullOrEmpty(textoPlano))
            return string.Empty;

        using var aes = Aes.Create();
        aes.Key = _chave;
        aes.IV = _iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var encryptor = aes.CreateEncryptor();
        byte[] textoBytes = Encoding.UTF8.GetBytes(textoPlano);
        byte[] criptografado = encryptor.TransformFinalBlock(textoBytes, 0, textoBytes.Length);

        return Convert.ToBase64String(criptografado);
    }

    /// <summary>
    /// Descriptografa texto criptografado em Base64 usando AES-256-CBC.
    /// </summary>
    public string Descriptografar(string textoCriptografado)
    {
        if (string.IsNullOrEmpty(textoCriptografado))
            return string.Empty;

        using var aes = Aes.Create();
        aes.Key = _chave;
        aes.IV = _iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var decryptor = aes.CreateDecryptor();
        byte[] criptografadoBytes = Convert.FromBase64String(textoCriptografado);
        byte[] descriptografado = decryptor.TransformFinalBlock(criptografadoBytes, 0, criptografadoBytes.Length);

        return Encoding.UTF8.GetString(descriptografado);
    }

    /// <summary>
    /// Gera hash SHA-256 para verificação de integridade de dados.
    /// </summary>
    public string GerarHash(string dados)
    {
        byte[] hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(dados));
        return Convert.ToHexStringLower(hashBytes);
    }

    /// <summary>
    /// Demonstra a criptografia para evidência de cibersegurança.
    /// </summary>
    public void DemonstrarCriptografia()
    {
        System.Console.WriteLine();
        System.Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        System.Console.WriteLine("║        🔐  DEMONSTRAÇÃO DE CRIPTOGRAFIA AES-256            ║");
        System.Console.WriteLine("║        Módulo de Cibersegurança — Pyros Vision              ║");
        System.Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");

        // Dado sensível simulado de um sensor IoT
        string dadoSensivel = "{\"device_id\":\"ESP32-001\",\"temperatura\":42.5,\"fumaca\":3200,\"nivel\":\"PERIGO\",\"timestamp\":\"" +
                              DateTime.UtcNow.ToString("O") + "\"}";

        System.Console.WriteLine("║                                                            ║");
        System.Console.WriteLine("║  📋 DADO ORIGINAL (texto plano):                           ║");
        System.Console.ForegroundColor = ConsoleColor.Green;
        System.Console.WriteLine($"║  {dadoSensivel[..Math.Min(56, dadoSensivel.Length)]}  ║");
        if (dadoSensivel.Length > 56)
            System.Console.WriteLine($"║  {dadoSensivel[56..Math.Min(112, dadoSensivel.Length)],-56}  ║");
        System.Console.ResetColor();

        // Criptografar
        string criptografado = Criptografar(dadoSensivel);
        System.Console.WriteLine("║                                                            ║");
        System.Console.WriteLine("║  🔒 DADO CRIPTOGRAFADO (AES-256-CBC + Base64):             ║");
        System.Console.ForegroundColor = ConsoleColor.Red;
        // Divide em linhas de 56 chars
        for (int i = 0; i < criptografado.Length; i += 56)
        {
            string parte = criptografado[i..Math.Min(i + 56, criptografado.Length)];
            System.Console.WriteLine($"║  {parte,-56}  ║");
        }
        System.Console.ResetColor();

        // Descriptografar
        string descriptografado = Descriptografar(criptografado);
        System.Console.WriteLine("║                                                            ║");
        System.Console.WriteLine("║  🔓 DADO DESCRIPTOGRAFADO:                                 ║");
        System.Console.ForegroundColor = ConsoleColor.Green;
        System.Console.WriteLine($"║  {descriptografado[..Math.Min(56, descriptografado.Length)]}  ║");
        if (descriptografado.Length > 56)
            System.Console.WriteLine($"║  {descriptografado[56..Math.Min(112, descriptografado.Length)],-56}  ║");
        System.Console.ResetColor();

        // Hash de integridade
        string hash = GerarHash(dadoSensivel);
        System.Console.WriteLine("║                                                            ║");
        System.Console.WriteLine("║  #️⃣ HASH SHA-256 (integridade):                             ║");
        System.Console.ForegroundColor = ConsoleColor.Cyan;
        System.Console.WriteLine($"║  {hash[..56]}  ║");
        System.Console.WriteLine($"║  {hash[56..],-56}  ║");
        System.Console.ResetColor();

        // Verificação
        bool integro = hash == GerarHash(descriptografado);
        System.Console.WriteLine("║                                                            ║");
        System.Console.ForegroundColor = integro ? ConsoleColor.Green : ConsoleColor.Red;
        System.Console.WriteLine($"║  ✅ Integridade verificada: {integro,-31} ║");
        System.Console.ResetColor();
        System.Console.WriteLine("║                                                            ║");
        System.Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
    }
}
