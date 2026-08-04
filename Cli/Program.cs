using Core;

Console.Write("Digite a senha para verificar: ");
string? senha = Console.ReadLine();

if (string.IsNullOrEmpty(senha))
{
    Console.WriteLine("Senha não pode ser vazia.");
    return;
}

var verificador = new VerificadorHibp();

Console.WriteLine();
Console.WriteLine("Consultando API do HIBP...");

int vezesVazada = await verificador.VerificarSenhaAsync(senha);

Console.WriteLine();
if (vezesVazada > 0)
{
    Console.WriteLine($"⚠️  ALERTA: essa senha já apareceu em {vezesVazada:N0} vazamento(s) de dados!");
    Console.WriteLine("Recomendação: não use essa senha em nenhuma conta.");
}
else
{
    Console.WriteLine("✅ Boa notícia: essa senha não foi encontrada em vazamentos conhecidos.");
    Console.WriteLine("Lembrete: isso não garante que ela seja forte, só que não apareceu em breaches públicos.");
}