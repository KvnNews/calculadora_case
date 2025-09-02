# Projeto Calculadora - Case para Engenharia de Software JR

## Descrição

Este projeto implementa uma calculadora simples que processa uma fila de operações matemáticas (adição, subtração, multiplicação e divisão). O objetivo do case foi identificar e corrigir erros no código inicial e implementar funcionalidades adicionais conforme solicitado.

---

## Problemas Identificados e Corrigidos

### 1. Processamento infinito do primeiro item da fila
No código original, o primeiro item da fila era processado infinitamente, impedindo que as outras operações fossem calculadas.

**Correção:**  
Foi implementado o processamento correto da fila, usando `Dequeue()` para remover cada operação após o cálculo, permitindo que a fila avance para as próximas operações.

---

### 2. Implementação da funcionalidade de divisão
A funcionalidade de divisão estava ausente no código original.

**Correção:**  
Foi adicionada uma função `divisao` que realiza a divisão, com tratamento para divisão por zero, exibindo mensagem de erro nesse caso.

---

### 3. Problema no cálculo da penúltima operação
A operação `2147483647 + 2` resultava em um valor negativo devido ao estouro (overflow) de valores inteiros.

**Correção:**  
- Alterei os tipos das variáveis `valorA`, `valorB` e `resultado` para `decimal` para suportar valores maiores.
- Nos literais numéricos grandes, adicionei o sufixo `m` para garantir que fossem tratados como `decimal`, evitando o overflow.

---

### 4. Impressão da lista de operações após cada cálculo
Adicionei uma funcionalidade para imprimir toda a lista de operações restantes na fila após o cálculo de cada operação, conforme solicitado.

---

### 5. Uso de pilha para armazenar os resultados
Criei uma pilha (`Stack<decimal>`) para armazenar o resultado de cada cálculo efetuado e, ao final, imprimi a pilha com todos os resultados na ordem correta.

---

## Como executar

1. Clone ou baixe o repositório.
2. Abra o projeto em um IDE C# (Visual Studio, Visual Studio Code).
3. Compile e execute.
4. A saída esperada será:

