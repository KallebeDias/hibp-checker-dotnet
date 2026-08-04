# 🛡️ HIBP Checker — Verificador de Senha Vazada

Aplicação em C#/.NET que verifica se uma senha já apareceu em vazamentos de dados conhecidos, usando a API pública do [Have I Been Pwned (HIBP)](https://haveibeenpwned.com/).

Disponível em duas interfaces: **linha de comando (CLI)** e **interface gráfica multiplataforma (GUI)**, compartilhando a mesma lógica de verificação.

## 🔒 Como funciona

A senha nunca é enviada em texto puro nem em hash completo para a API. A aplicação usa o esquema **k-Anonymity**, recomendado pelo próprio HIBP:

1. Calcula o hash SHA-1 da senha localmente
2. Envia apenas os **5 primeiros caracteres** do hash para a API
3. A API retorna uma lista de hashes que compartilham esse prefixo (geralmente ~500 a ~2000 resultados)
4. A comparação do restante do hash é feita **localmente**, no dispositivo do usuário

Isso garante que nem o servidor do HIBP saiba qual senha exata foi consultada.

## 🏗️ Arquitetura

O projeto é organizado como uma solution com 3 projetos:
hibp-checker-dotnet/
├── Core/ → Lógica compartilhada (hash SHA-1, consulta à API HIBP)
├── Cli/ → Interface via linha de comando
└── Gui/ → Interface gráfica (Avalonia UI, multiplataforma)

- **Core**: biblioteca de classes (.NET) com a lógica de negócio, sem dependência de interface
- **Cli**: console app que consome o Core
- **Gui**: aplicação desktop com [Avalonia UI](https://avaloniaui.net/), rodando em **Windows, Linux e macOS**

## 🚀 Como rodar

Pré-requisito: [.NET SDK 10](https://dotnet.microsoft.com/download) instalado.

**Via linha de comando:**
```bash
dotnet run --project Cli
```

**Via interface gráfica:**
```bash
dotnet run --project Gui
```

## 🛠️ Tecnologias

- C# / .NET 10
- Avalonia UI (interface gráfica multiplataforma)
- API pública Have I Been Pwned (HIBP)
- SHA-1 (System.Security.Cryptography)

## 📌 Aviso

Este projeto tem fins educacionais e de portfólio, demonstrando boas práticas de segurança (k-Anonymity, arquitetura em camadas). Não armazena, loga ou transmite senhas em texto puro em nenhum momento.

Kallebe Dias...