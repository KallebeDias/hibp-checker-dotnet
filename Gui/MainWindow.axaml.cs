using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Core;

namespace Gui;

public partial class MainWindow : Window
{
    private readonly VerificadorHibp _verificador = new();

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void BotaoVerificar_Click(object? sender, RoutedEventArgs e)
    {
        string senha = CaixaSenha.Text ?? "";

        if (string.IsNullOrEmpty(senha))
        {
            TextoResultado.Text = "Digite uma senha primeiro.";
            return;
        }

        BotaoVerificar.IsEnabled = false;
        TextoResultado.Text = "Consultando API do HIBP...";

        try
        {
            int vezesVazada = await _verificador.VerificarSenhaAsync(senha);

            TextoResultado.Text = vezesVazada > 0
                ? $"⚠️ ALERTA: essa senha já apareceu em {vezesVazada:N0} vazamento(s) de dados! Não use essa senha em nenhuma conta."
                : "✅ Boa notícia: essa senha não foi encontrada em vazamentos conhecidos.";
        }
        catch (Exception ex)
        {
            TextoResultado.Text = $"Erro ao consultar API: {ex.Message}";
        }
        finally
        {
            BotaoVerificar.IsEnabled = true;
        }
    }
}