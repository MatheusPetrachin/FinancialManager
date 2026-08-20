# ADR 0001 — WPF como plataforma inicial

- Status: aceito
- Data: 2026-08-20

## Contexto

O plano exploratório sugeria .NET MAUI com Android como plataforma inicial. Antes da implementação, o uso foi restringido ao computador pessoal com hospedagem e dados locais, e o projeto WPF já havia alcançado login, lançamentos, dashboard e SQLite.

## Decisão

Manter WPF em .NET 10 como plataforma do FinancialManager.

## Consequências

- Integração visual mais coerente com Windows e distribuição local simples.
- Reutilização integral do código e do banco existentes.
- Não há suporte para Android neste roadmap.
- Domain e Application permanecem independentes da UI, preservando a opção de outro cliente no futuro sem prometer compatibilidade agora.
