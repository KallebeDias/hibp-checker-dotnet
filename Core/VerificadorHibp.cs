using System.Security.Cryptography;
using System.Text;

namespace Core;

public class VerificadorHibp
{
    private readonly HttpClient _client = new();

    public async Task<int> VerificarSenhaAsync(string senha)
    {
        string hash = CalcularSHA1(senha);
        string prefixo = hash[..5];
        string sufixo = hash[5..];

        string resposta = await _client.GetStringAsync($"https://api.pwnedpasswords.com/range/{prefixo}");

        string[] linhas = resposta.Split('\n');

        foreach (string linha in linhas)
        {
            string[] partes = linha.Trim().Split(':');
            if (partes.Length != 2) continue;

            string sufixoApi = partes[0];
            if (sufixoApi.Equals(sufixo, StringComparison.OrdinalIgnoreCase))
            {
                return int.Parse(partes[1]);
            }
        }

        return 0;
    }

    private static string CalcularSHA1(string texto)
    {
        using SHA1 sha1 = SHA1.Create();
        byte[] bytes = Encoding.UTF8.GetBytes(texto);
        byte[] hashBytes = sha1.ComputeHash(bytes);
        return Convert.ToHexString(hashBytes);
    }
}