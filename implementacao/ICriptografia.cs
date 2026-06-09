namespace PyrosVision.Console.Interfaces;

/// <summary>
/// Interface para serviços de criptografia de dados sensíveis.
/// Utilizada para integração com requisitos de Cibersegurança.
/// </summary>
public interface ICriptografia
{
    /// <summary>
    /// Criptografa uma string de texto plano.
    /// </summary>
    /// <param name="textoPlano">Texto a ser criptografado.</param>
    /// <returns>Texto criptografado em Base64.</returns>
    string Criptografar(string textoPlano);

    /// <summary>
    /// Descriptografa uma string criptografada.
    /// </summary>
    /// <param name="textoCriptografado">Texto criptografado em Base64.</param>
    /// <returns>Texto plano original.</returns>
    string Descriptografar(string textoCriptografado);

    /// <summary>
    /// Gera um hash seguro para verificação de integridade.
    /// </summary>
    /// <param name="dados">Dados para gerar hash.</param>
    /// <returns>Hash SHA-256 em hexadecimal.</returns>
    string GerarHash(string dados);
}
