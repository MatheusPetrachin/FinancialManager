# Desenvolvimento com IA e economia de tokens

## Hierarquia de contexto

Use esta ordem e pare quando a IA já tiver contexto suficiente:

1. `AGENTS.md` para decisões estáveis.
2. Um documento de domínio em `docs/`.
3. Somente os arquivos de código afetados.
4. Logs ou imagens apenas quando houver erro visual ou de execução.

Evite anexar toda a conversa, todo o repositório ou logs de build bem-sucedidos.

## Prompt econômico

Um prompt eficiente contém quatro blocos curtos:

```text
Objetivo: qual resultado deve existir.
Contexto: documentos e arquivos relevantes.
Restrições: o que não pode mudar.
Aceite: como provar que terminou.
```

“Faça melhor” costuma gastar mais tokens que critérios objetivos como “o saldo negativo deve aparecer em vermelho e o teste X deve passar”.

## Tamanho das tarefas

Prefira fatias verticais pequenas:

- uma regra;
- persistência dessa regra;
- uma superfície de UI;
- testes correspondentes.

Isso reduz contexto, facilita revisão e evita que uma correção invalide uma grande geração anterior.

## Ao iniciar uma nova conversa

Use um prompt de retomada:

```text
Trabalhe em C:\Projects\FinancialManager.
Leia AGENTS.md e docs/roadmap.md.
Implemente apenas o próximo item não concluído do Incremento 1.
Preserve dados locais e não publique no GitHub sem minha autorização.
Valide com os testes relacionados e explique uma decisão técnica ao final.
```

## Ao depurar

Forneça o erro completo uma vez, o comando que o gerou e o comportamento esperado. Depois, envie somente a diferença do novo erro. Repetir logs extensos em cada mensagem aumenta custo sem melhorar o diagnóstico.

## Ao revisar

Peça revisão por risco específico: “procure perda de dados nas migrations” ou “revise acessibilidade do diálogo”. Revisões genéricas exigem que a IA reavalie tudo e consomem mais contexto.
