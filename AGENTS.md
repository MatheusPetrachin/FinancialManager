# FinancialManager — guia para agentes de IA

## Objetivo

Aplicativo desktop Windows, local e offline-first, para registrar finanças pessoais e responder duas perguntas:

1. Estou terminando o mês positivo ou negativo?
2. Por quantos meses o saldo disponível sustenta o orçamento atual?

## Decisões duradouras

- Plataforma: WPF em .NET 10, somente Windows.
- Arquitetura: monólito modular com projetos Domain, Application, Infrastructure e Desktop.
- Persistência: SQLite local via Entity Framework Core; migrations são obrigatórias para mudanças de schema.
- Identidade: login Google abre o navegador oficial e autoriza apenas o e-mail configurado localmente.
- Privacidade: banco, credenciais OAuth, configurações pessoais, backups e artefatos nunca entram no Git.
- Lançamentos são livres por data; dias 1 e 15 não são regras fixas.
- Valores monetários são armazenados como `long` em centavos.
- Interface e mensagens são em português do Brasil.

## Contexto sob demanda

- Produto e regras: `docs/product.md`
- Arquitetura: `docs/architecture.md`
- Sequência de desenvolvimento: `docs/roadmap.md`
- Trabalho com IA e economia de tokens: `docs/ai-workflow.md`
- Prompts reutilizáveis: `prompts/`

Leia somente os documentos relacionados à tarefa atual. Não carregue todo o repositório sem necessidade.

## Critérios de conclusão

- Mudanças de regra de negócio possuem testes.
- Mudanças de schema possuem migration e teste de criação do banco.
- A interface acompanha o tema claro/escuro do Windows e mantém acessibilidade básica.
- `dotnet test FinancialManager.slnx -c Release` deve passar.
- Credenciais e dados locais devem continuar ignorados pelo Git.

## Comandos úteis

```powershell
dotnet build FinancialManager.slnx -c Debug
dotnet test FinancialManager.slnx -c Release
.\scripts\publish.ps1
```
