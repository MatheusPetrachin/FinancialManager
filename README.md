# FinancialManager

Aplicação desktop Windows para gerenciamento financeiro pessoal. Os lançamentos são livres por data; dias de recebimento ou pagamento não são fixados pelo sistema.

## Tecnologias

- WPF e .NET 10
- Tema Fluent nativo do Windows, acompanhando claro/escuro e a cor de destaque do sistema
- Entity Framework Core
- SQLite local
- OAuth 2.0 do Google para aplicativo desktop

## Estrutura

- `src/FinancialManager.Domain`: entidades e regras centrais.
- `src/FinancialManager.Application`: casos de uso e cálculos.
- `src/FinancialManager.Infrastructure`: SQLite, autenticação e backup.
- `src/FinancialManager.Desktop`: interface WPF.
- `tests/FinancialManager.Tests`: testes automatizados.

## Executar

1. Copie `src/FinancialManager.Desktop/local.settings.example.json` para `local.settings.json`.
2. Informe o e-mail autorizado.
3. Crie no Google Cloud um **OAuth client ID → Desktop app** e baixe a credencial na pasta `Downloads`.
4. Execute `dotnet run --project src/FinancialManager.Desktop`.

Na primeira inicialização, o aplicativo reconhece a credencial Desktop em `Downloads`, valida seu formato e faz uma cópia privada para `%LOCALAPPDATA%\FinancialManager\Config\google-oauth-client.json`. Depois disso, a tela apresenta somente **Entrar com Google**. O caminho estável fica registrado em `%LOCALAPPDATA%\FinancialManager\appsettings.json`.

O banco é criado em `%LOCALAPPDATA%\FinancialManager\Data\financial-manager.db`. O arquivo pode ser aberto pelo DBeaver com o driver SQLite. Evite editar o banco pelo DBeaver enquanto o aplicativo estiver gravando dados.

## Segurança

Credenciais, banco, backups e configurações locais são ignorados pelo Git. O fluxo Google usa o navegador padrão e credenciais OAuth do tipo **Desktop app**. A senha da conta nunca é recebida pelo FinancialManager.

## Testes e publicação

```powershell
dotnet test FinancialManager.slnx -c Release
.\scripts\publish.ps1
```

O executável autossuficiente será gerado em `artifacts\FinancialManager\FinancialManager.exe`.
