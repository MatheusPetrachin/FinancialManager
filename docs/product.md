# Produto e regras de negócio

## Visão

O FinancialManager é um aplicativo pessoal de finanças para Windows. Além do fluxo tradicional de entradas e saídas, ele acompanha o orçamento de sobrevivência e o *runway* financeiro: quanto tempo o saldo disponível suporta o padrão planejado de gastos.

O primeiro cenário é uma transição de carreira, mas os mesmos dados continuarão úteis quando o usuário voltar ao modo financeiro normal.

## Personas e modos

- **Modo Transição:** destaca saldo disponível, orçamento essencial, autonomia e receitas temporárias.
- **Modo Normal:** mantém lançamentos e orçamento, com destaque posterior para salário, metas e investimentos.

Trocar de modo nunca apaga ou converte lançamentos existentes.

## Capacidades atuais

- Login Google restrito ao e-mail configurado localmente.
- Cadastro livre de receitas, despesas e investimentos por data.
- Lançamentos planejados, realizados e cancelados.
- Recorrência semanal, mensal e anual.
- Exclusão de uma ocorrência isolada ou de toda a recorrência.
- Categorias e formas de pagamento customizáveis.
- Dashboard mensal com fluxo de caixa, próximos lançamentos e saldo.
- SQLite local e backup manual.

## Incremento: planejamento financeiro

### Configuração

- Modo atual.
- Orçamento mensal de sobrevivência.
- Limite mensal opcional por categoria de despesa.

### Receita destinada a outro mês

Uma receita pode indicar um mês de destino.

Exemplo: seguro recebido em setembro e destinado a outubro.

- Continua no histórico de receitas de setembro.
- Não compõe os recursos utilizáveis de setembro.
- Compõe os recursos utilizáveis de outubro.
- O dashboard informa quanto foi separado para meses futuros e quanto veio de meses anteriores.

O destino é escolhido como competência `MM/AAAA`, sem dia. Ao ativar a opção, o aplicativo sugere o mês seguinte à data prevista.

Em receitas recorrentes, a competência avança junto com cada ocorrência. Exemplo: recebimentos de outubro, novembro e dezembro destinados, respectivamente, a novembro, dezembro e janeiro do ano seguinte.

O mês de destino é permitido somente para receitas e é armazenado internamente como o primeiro dia do mês.

### Métricas

- **Gasto realizado:** despesas com status Realizado no mês.
- **Comprometido:** todas as despesas planejadas ou realizadas no mês.
- **Recursos utilizáveis:** receitas do mês sem destino diferente, mais receitas de outros meses destinadas ao mês exibido.
- **Saldo disponível:** recursos utilizáveis menos despesas e investimentos planejados ou realizados na competência.
- **Orçamento restante:** orçamento mensal menos todas as despesas comprometidas na competência.
- **Autonomia:** saldo disponível positivo dividido pelo orçamento mensal. Se o orçamento for zero, a autonomia fica indisponível.

Investimentos não reduzem o limite das categorias de despesa, mas reduzem o saldo disponível.

## Fora do primeiro incremento

- Sincronização em nuvem ou servidor.
- Contas compartilhadas.
- Importação bancária automática.
- Rentabilidade histórica detalhada da reserva.
- Notificações do Windows.
- Metas e carteira de investimentos.
