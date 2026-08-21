# Roadmap

## Base concluída

- [x] Solução WPF em .NET 10.
- [x] SQLite local com migrations.
- [x] Login Google por navegador.
- [x] CRUD de lançamentos livres por data.
- [x] Categorias e formas de pagamento.
- [x] Dashboard mensal e gráfico de fluxo de caixa.
- [x] Backup local.
- [x] Testes iniciais e publicação local.

## Incremento 1 — autonomia financeira

- [x] Persistir modo e orçamento mensal.
- [x] Adicionar limite mensal às categorias de despesa.
- [x] Permitir destinar receitas a outro mês.
- [x] Calcular gasto realizado, comprometido e saldo disponível.
- [x] Calcular meses de autonomia.
- [x] Exibir métricas no dashboard.
- [x] Criar área de planejamento para editar valores e limites.
- [x] Cobrir regras e migration com testes.

## Refinamento 1.1 — simplicidade e recorrências

- [x] Permitir excluir uma ocorrência ou a recorrência inteira.
- [x] Escolher destino de receita por competência `MM/AAAA`.
- [x] Avançar a competência junto com receitas recorrentes.
- [x] Simplificar o dashboard para três indicadores principais.
- [x] Calcular autonomia usando o saldo disponível.

## Incremento 2 — visão e mobilidade dos dados

- [ ] Gráfico de evolução do gasto por categoria.
- [ ] Exportação CSV.
- [ ] Restauração guiada de backup.
- [ ] Filtros salvos.

## Incremento 3 — rotina

- [ ] Contas recorrentes com edição de série.
- [ ] Lembretes locais do Windows.
- [ ] Fechamento mensal e comparação planejado x realizado.

## Incremento 4 — modo normal

- [ ] Salário e fontes recorrentes de renda.
- [ ] Metas financeiras.
- [ ] Evolução da reserva e investimentos.
- [ ] Indicadores adequados ao modo normal.

## Regra de priorização

Cada incremento deve entregar uma pergunta respondida pelo usuário, não apenas novas tabelas ou telas. Uma tarefa só é marcada como concluída depois de teste automatizado e verificação visual proporcional ao risco.
