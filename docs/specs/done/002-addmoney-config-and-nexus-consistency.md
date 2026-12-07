# 002 - AddMoney: consistência entre configuração e Nexus

**Prioridade:** P2  
**Área:** AddMoney  
**Situação:** Concluída e validada.

## Contexto

O valor padrão de `GoldToAdd` é `100000`, enquanto a descrição publicada no Nexus precisava refletir corretamente a unidade e o comportamento do mod. O AddMoney trabalha com valores inteiros de ouro, pois a propriedade `GoldToAdd` utiliza o tipo `int`.

A configuração, o menu do Generic Mod Config Menu (GMCM) e a documentação devem comunicar essa unidade e impedir valores fora do intervalo suportado.

## Requisitos implementados

### Valor, unidade e documentação

- Manter o valor padrão em `100000` (100.000 ouros).
- Alinhar manifesto, README, changelog e descrição preparada para o Nexus.
- Explicar que o mod trabalha com ouro inteiro, sem casas decimais.

### Precisão e validação da configuração

- Valores decimais não negativos em `config.json` têm a parte fracionária descartada em direção a zero, sem arredondamento. Exemplo: `123.99` resulta em `123`.
- Valores inteiros no intervalo de `0` a `int.MaxValue` são preservados.
- Qualquer valor negativo, inteiro ou decimal, é normalizado para `0` antes da truncagem. Isso inclui valores entre `-1` e `0`, como `-0.99`.
- A normalização de valores negativos registra um aviso e persiste `GoldToAdd = 0`, preservando as demais configurações válidas.
- Valores numéricos acima de `int.MaxValue` são limitados a `int.MaxValue` (`2147483647`), preservam as demais configurações válidas, registram um aviso e persistem a configuração corrigida.
- Valores decimais não negativos normalizados são persistidos como inteiros no `config.json`.
- O valor `0` é permitido na configuração, mas não adiciona ouro.

### Menu do GMCM

- O campo de quantidade utiliza `AddTextOption`, permitindo digitar diretamente o valor em vez de usar o scroller horizontal de `AddNumberOption`.
- O texto é convertido com cultura invariável. Inteiros não negativos válidos dentro do intervalo de `int` são preservados.
- Entradas inválidas ou fora do formato inteiro aceito são convertidas para `0` e aplicadas à configuração.
- `GoldToAdd` permanece como `int`; o formato do `config.json` não muda.

### Limite da carteira

- A proteção independente do saldo impede que a carteira ultrapasse `int.MaxValue`.
- Quando o valor solicitado excede a capacidade restante da carteira, somente o valor que ainda cabe é adicionado.
- A mensagem localizada informa a quantidade efetivamente adicionada e explica que o valor total não pôde ser adicionado por causa do limite da carteira.

## Critérios de aceitação

- [x] Valor padrão documentado como 100.000 ouros inteiros.
- [x] Configurações inteiras válidas preservadas.
- [x] Decimais não negativos truncados em direção a zero, sem arredondamento.
- [x] Valores negativos, inteiros ou decimais, normalizados para `0`, com aviso e persistência da configuração corrigida.
- [x] Valores acima de `int.MaxValue` limitados a `int.MaxValue`, sem perder outras configurações válidas e com a configuração corrigida persistida.
- [x] GMCM permite entrada textual direta; inteiros não negativos válidos são aceitos e entradas inválidas são convertidas para `0`.
- [x] `GoldToAdd` permanece como `int`.
- [x] Proteção do saldo preservada.
- [x] Adição parcial quando a solicitação excede a capacidade restante, com mensagem localizada informando o valor efetivamente adicionado e a limitação da carteira.
- [x] README, manifesto, changelog e descrição para o Nexus alinhados.
- [x] Validação manual no Stardew Valley concluída.
- [x] Atualização e conferência da descrição externa do Nexus concluídas.

## Testes automatizados

- Inteiros nos limites mínimo (`0`) e máximo (`int.MaxValue`).
- Normalização de valores negativos inteiros e decimais para `0`, incluindo valores entre -1 e 0.
- Decimais não negativos truncados sem arredondamento.
- Valores acima de `int.MaxValue`, incluindo decimais e números fora da faixa de `decimal`, limitados a `int.MaxValue`.
- Preservação da tecla configurada quando o valor monetário é recuperado.
- Serialização do valor normalizado como inteiro.
- Regressão do cálculo e limite do saldo.
- Adição parcial: o resultado do processamento informa o valor realmente adicionado quando a solicitação excede a capacidade restante da carteira.

## Implementação

- `ModConfig` mantém o token JSON original de `GoldToAdd` durante a desserialização, permitindo conversão explícita.
- `ConfigUtils.Normalize` converte valores negativos para `0`, trunca decimais não negativos e limita o campo monetário a `int.MaxValue` quando o valor excede esse limite.
- `ModEntry` registra avisos e persiste as correções aplicadas à configuração monetária.
- `OnGameLaunched` registra a opção textual do GMCM; entradas que não podem ser interpretadas como inteiros não negativos são convertidas para `0`.
- A classe redundante `MoneyMath` foi removida; o cálculo do saldo continua centralizado em `MoneyAdditionCalculator`.
- A mensagem de adição parcial informa o valor real creditado e a limitação da carteira, com traduções em todos os idiomas suportados.

## Validação

A suíte automatizada consolidada foi aprovada com 284 testes, cobertura de linhas de 99,55% e cobertura de branches de 99,74%. Os validadores de tradução, estrutura dos projetos, JSONs, manifestos, ferramenta TranslationSummary e versão do projeto AddMoney também foram aprovados.

A validação manual no jogo e a conferência da descrição externa do Nexus foram concluídas. A implementação está registrada na PR 33.
