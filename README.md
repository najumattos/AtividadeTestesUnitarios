# Relatório de Testes Unitários - xUnit

## Parte 1 - Entendendo o xUnit

* **O que é um teste unitário?**
    É um tipo de teste automatizado focado em validar a menor unidade isolada de código de um sistema (geralmente um método específico), garantindo que ela funcione exatamente como o esperado sob condições controladas, sem dependências externas (como bancos de dados ou APIs).

* **Qual a finalidade do atributo [Fact]?**
    O atributo `[Fact]` é utilizado pelo xUnit para identificar um método de teste invariável, ou seja, um teste que não recebe parâmetros e valida um cenário estático que sempre deve ter o mesmo comportamento.

* **O que acontece quando um teste falha?**
    A execução do teste é interrompida no ponto exato onde a asserção (`Assert`) falhou. A ferramenta de execução (Test Runner) sinaliza o teste com a cor vermelha e exibe um relatório detalhando a diferença entre o resultado esperado (*Expected*) e o resultado que o método realmente retornou (*Actual*), além do Stack Trace indicando a linha exata da falha.

---

## Parte 2 - Explicação dos Testes

### Exercício 01 - Situação do Aluno (`SistemaEscolarTests`)

Todos os cenários foram executados com sucesso (Passaram). O método avalia se a média é maior ou igual a 7.0.

1.  **Entrada: 8.5**
    * **Resultado esperado:** "Aprovado"
    * **Justificativa:** 8.5 é maior que 7.0, satisfazendo a condição de aprovação. O teste passou.
2.  **Entrada: 7.0**
    * **Resultado esperado:** "Aprovado"
    * **Justificativa:** 7.0 é o limite exato da regra (maior ou igual a 7.0). O teste passou.
3.  **Entrada: 6.9**
    * **Resultado esperado:** "Reprovado"
    * **Justificativa:** 6.9 é menor que 7.0, caindo estritamente na regra de reprovação. O teste passou.
4.  **Entrada: 0.0**
    * **Resultado esperado:** "Reprovado"
    * **Justificativa:** 0.0 é menor que 7.0, representando o limite inferior da nota. O teste passou.

### Exercício 02 - Sistema de Desconto (`SistemaVendasTests`)

Todos os cenários foram executados com sucesso (Passaram). O método aplica 10% de desconto para compras a partir de R$ 100,00.

1.  **Entrada: R$ 150,00**
    * **Resultado esperado:** R$ 15,00
    * **Justificativa:** R$ 150,00 é maior que R$ 100,00. O cálculo de 10% resulta em R$ 15,00. O teste passou.
2.  **Entrada: R$ 100,00**
    * **Resultado esperado:** R$ 10,00
    * **Justificativa:** R$ 100,00 atinge o valor mínimo exato para ativação do desconto de 10%. O teste passou.
3.  **Entrada: R$ 99,99**
    * **Resultado esperado:** R$ 0,00
    * **Justificativa:** R$ 99,99 está abaixo do limite de R$ 100,00, portanto, nenhum desconto deve ser aplicado. O teste passou.
4.  **Entrada: R$ 250,00**
    * **Resultado esperado:** R$ 25,00
    * **Justificativa:** R$ 250,00 é superior a R$ 100,00. O cálculo de 10% resulta em R$ 25,00. O teste passou.

---

## Parte 3 - Reflexão

* **Qual foi a maior dificuldade encontrada durante a atividade?**
    A adequação da tipagem correta para o cenário de valores monetários. Inicialmente, a escolha do tipo de dado pode gerar dúvidas, mas para sistemas financeiros e de vendas, o uso do tipo `decimal` no C# é indispensável para evitar problemas de arredondamento inerentes ao tipo `double` ou `float`.

* **Como os testes unitários podem ajudar um desenvolvedor no dia a dia?**
    Eles servem como uma rede de segurança. Ao alterar ou refatorar o código interno de um método, o desenvolvedor pode rodar os testes imediatamente para garantir que nenhuma lógica de negócio antiga foi quebrada de forma inadvertida (evitando regressões de bugs).

* **Você acredita que os testes aumentam a qualidade do software? Justifique.**
    Sim. Eles forçam o desenvolvedor a escrever códigos mais modulares, coesos e menos acoplados, uma vez que códigos mal estruturados são inerentemente difíceis de testar. Além disso, garantem que o comportamento do software permaneça correto ao longo do tempo, reduzindo o custo de manutenção e o volume de bugs em produção.