# Arquitetura

## Estrutura

```text
Desktop -> Application -> Domain
   |            ^
   +------> Infrastructure -> SQLite / Google OAuth / arquivos locais
```

- **Domain:** entidades, enums e regras locais sem dependências externas.
- **Application:** casos de uso, validações, cálculos e contratos de persistência.
- **Infrastructure:** Entity Framework Core, SQLite, OAuth e backup.
- **Desktop:** WPF, composição de dependências e adaptação dos dados para apresentação.
- **Tests:** testes de regras, serviços e migrations.

## Persistência

O arquivo SQLite fica em `%LOCALAPPDATA%\FinancialManager\Data\financial-manager.db`.

Entidades principais:

- `FinancialEntry`: lançamento financeiro e eventual mês de destino da receita.
- `Category`: classificação e limite mensal opcional.
- `PaymentMethod`: conta ou forma de pagamento.
- `FinancialPlan`: configuração única de modo e orçamento. A coluna histórica de reserva é mantida apenas por compatibilidade e não participa dos cálculos.

`FinancialPlan` usa uma linha única conhecida pela aplicação. Isso mantém configurações financeiras transacionais no banco, enquanto `appsettings.json` permanece reservado a configurações locais de autenticação.

## Fluxo de uma funcionalidade

1. A interface monta uma requisição simples.
2. Um serviço de Application valida e aplica a regra.
3. `IFinancialStore` descreve a persistência necessária.
4. Infrastructure usa um contexto EF curto por operação.
5. A tela atualiza os resumos após a gravação.

## Convenções

- Datas financeiras usam `DateOnly`.
- Meses de referência são representados pelo primeiro dia do mês.
- Dinheiro usa centavos inteiros; conversão textual acontece apenas na borda da UI.
- Consultas de planejamento devem considerar tanto a data do lançamento quanto o mês de destino.
- Regras calculáveis devem ter função pura testável, separada de acesso ao banco.
