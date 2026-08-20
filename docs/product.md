# Produto e regras de negócio

## Visão

O FinancialManager é um aplicativo pessoal de finanças para Windows. Além do fluxo tradicional de entradas e saídas, ele acompanha o orçamento de sobrevivência e o *runway* financeiro: quanto tempo a reserva suporta o padrão planejado de gastos.

O primeiro cenário é uma transição de carreira, mas os mesmos dados continuarão úteis quando o usuário voltar ao modo financeiro normal.

## Personas e modos

- **Modo Transição:** destaca reserva, orçamento essencial, autonomia e receitas temporárias.
- **Modo Normal:** mantém lançamentos, orçamento e reserva, com destaque posterior para salário, metas e investimentos.

Trocar de modo nunca apaga ou converte lançamentos existentes.

## Capacidades atuais

- Login Google restrito ao e-mail configurado localmente.
- Cadastro livre de receitas, despesas e investimentos por data.
- Lançamentos planejados, realizados e cancelados.
- Recorrência semanal, mensal e anual.
- Categorias e formas de pagamento customizáveis.
- Dashboard mensal com fluxo de caixa, próximos lançamentos e saldo.
- SQLite local e backup manual.

## Incremento: planejamento financeiro

### Configuração

- Modo atual.
- Orçamento mensal de sobrevivência.
- Valor atual da reserva financeira.
- Limite mensal opcional por categoria de despesa.

### Receita destinada a outro mês

Uma receita pode indicar um mês de destino.

Exemplo: seguro recebido em setembro e destinado a outubro.

- Continua no histórico de receitas de setembro.
- Não compõe os recursos utilizáveis de setembro.
- Compõe os recursos utilizáveis de outubro.
- O dashboard informa quanto foi separado para meses futuros e quanto veio de meses anteriores.

O mês de destino é permitido somente para receitas e é normalizado para o primeiro dia do mês.

### Métricas

- **Gasto realizado:** despesas com status Realizado no mês.
- **Comprometido:** todas as despesas planejadas ou realizadas no mês.
- **Recursos utilizáveis:** receitas do mês sem destino diferente, mais receitas de outros meses destinadas ao mês exibido.
- **Disponível projetado:** recursos utilizáveis menos despesas e investimentos planejados ou realizados no mês.
- **Saldo do orçamento:** orçamento mensal menos o gasto realizado.
- **Autonomia:** reserva atual dividida pelo orçamento mensal. Se o orçamento for zero, a autonomia fica indisponível.

Investimentos não reduzem o limite das categorias de despesa, mas reduzem o disponível projetado.

## Fora do primeiro incremento

- Sincronização em nuvem ou servidor.
- Contas compartilhadas.
- Importação bancária automática.
- Rentabilidade histórica detalhada da reserva.
- Notificações do Windows.
- Metas e carteira de investimentos.
