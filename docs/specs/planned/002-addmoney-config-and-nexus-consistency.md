# 002 - AddMoney: consistência entre configuração e Nexus

**Prioridade:** P2  
**Área:** AddMoney  
**Situação:** Implementação concluída na PR 33; validação manual e atualização externa do Nexus pendentes.

## Contexto

O valor padrão observado no código para `GoldToAdd` é `100000`, enquanto a descrição publicada no Nexus foi relatada como “100.00 Gold”. O AddMoney trabalha com valores inteiros de ouro, pois a propriedade `GoldToAdd` utiliza o tipo `int`. Valores negativos não são mantidos: no `config.json`, são normalizados para `0`; no GMCM, o intervalo começa em `0` e o setter também aplica essa proteção.

A configuração e o menu do Generic Mod Config Menu (GMCM) devem comunicar essa unidade e impedir valores fora do intervalo suportado.

## Requisitos implementados

### Valor, unidade e documentação

- Manter o valor padrão em `100000` (100.000 ouros).
- Alinhar o manifesto, README, changelog e descrição preparada para o Nexus.
- Explicar que o mod trabalha com ouro inteiro, sem casas decimais.

### Precisão e validação da configuração

- Valores decimais não negativos em `config.json` têm a parte fracionária descartada em direção a zero, sem arredondamento. Exemplo: `123.99` resulta em `123`.
- Valores inteiros no intervalo de `0` a `int.MaxValue` são preservados.
- Qualquer valor negativo, inteiro ou decimal, deve ser normalizado para `0` antes da truncagem. Isso inclui valores entre `-1` e `0`, como `-0.99`.
- A normalização de valores negativos registra um aviso e persiste `GoldToAdd = 0`, preservando as demais configurações válidas.
- Valores numéricos acima de `int.MaxValue` são limitados a `int.MaxValue` (`2147483647`), preservam as demais configurações válidas, registram um aviso e persistem a configuração corrigida.
- Valores decimais não negativos normalizados também são persistidos como inteiros no `config.json`.
- O valor `0` é permitido na configuração, mas não adiciona ouro.

### Limite do GMCM

- O campo utiliza o intervalo de `0` a `int.MaxValue`.
- O campo não permite valores negativos: declara `0` como mínimo e o setter também normaliza qualquer valor negativo recebido para `0`.
- `int.MaxValue` é o limite máximo permitido pelo GMCM.
- A proteção independente do saldo continua impedindo que a carteira ultrapasse `int.MaxValue`.
- Quando o valor solicitado exceder a capacidade restante da carteira, adicionar somente o valor que ainda cabe, sem descartar a adição parcial.
- Nesse caso, a mensagem exibida deve informar a quantidade efetivamente adicionada e explicar que o valor total não pôde ser adicionado por causa do limite da carteira.

## Critérios de aceitação

- [x] Valor padrão documentado como 100.000 ouros inteiros.
- [x] Configurações inteiras válidas preservadas.
- [x] Decimal positivo convertido sem arredondamento.
- [x] Valores decimais não negativos truncados em direção a zero, sem arredondamento.
- [x] Valores negativos, inteiros ou decimais, normalizados para `0` no `config.json`, com aviso e persistência da configuração corrigida.
- [x] Valores acima de `int.MaxValue` limitados a `int.MaxValue`, sem perder outras configurações válidas e com a configuração corrigida persistida.
- [x] Valores decimais não negativos normalizados persistidos como inteiros.
- [x] GMCM declara `0` como limite mínimo, `int.MaxValue` como limite máximo e protege o setter contra valores negativos.
- [x] Proteção do saldo preservada.
- [x] Adição parcial quando a solicitação excede a capacidade restante, com mensagem localizada informando o valor efetivamente adicionado e a limitação da carteira.
- [x] README, manifesto, changelog e descrição para o Nexus alinhados.
- [ ] Validação manual no Stardew Valley.
- [ ] Descrição externa do Nexus atualizada e conferida.

## Testes automatizados adicionados

- Inteiros nos limites mínimo (`0`) e máximo (`int.MaxValue`).
- Normalização de valores negativos inteiros e decimais para `0`, incluindo valores entre -1 e 0.
- Decimais não negativos truncados sem arredondamento.
- Valores acima de `int.MaxValue`, incluindo decimais e números fora da faixa de `decimal`, limitados a `int.MaxValue`.
- Preservação da tecla configurada quando o valor monetário é recuperado.
- Serialização do valor normalizado como inteiro.
- Os testes existentes de cálculo e limite do saldo permanecem como regressão.
- Adição parcial: o resultado do processamento informa o valor realmente adicionado quando a solicitação excede a capacidade restante da carteira.

## Implementação

- `ModConfig` mantém o token JSON original de `GoldToAdd` durante a desserialização, permitindo conversão explícita.
- `ConfigUtils.Normalize` converte valores negativos para `0`, trunca decimais não negativos e limita o campo monetário a `int.MaxValue` quando o valor excede esse limite.
- `ModEntry` registra avisos e persiste as correções aplicadas à configuração monetária.
- `OnGameLaunched` define explicitamente os limites do GMCM.
- A classe redundante `MoneyMath` foi removida; o cálculo do saldo continua centralizado em `MoneyAdditionCalculator`.

## Validação manual pendente

- Abrir o GMCM e confirmar que `0` é o mínimo, `int.MaxValue` é aceito e valores negativos não podem ser configurados.
- Testar `123.99`, um valor negativo inteiro, um decimal negativo (inclusive `-0.99`, que deve resultar em `0`) e valores inteiros e decimais acima de `int.MaxValue` no `config.json`, confirmando que resultam em `int.MaxValue`.
- Confirmar a preservação da tecla personalizada e o aviso no log após recuperação.
- Revalidar adição normal, zero, negativos e saldo próximo ao limite, confirmando que a mensagem informa o valor realmente adicionado quando houver adição parcial.
- Atualizar e conferir manualmente a descrição externa do Nexus Mods. A descrição versionada em `AddMoney/DESCRIPTION.md` é o texto preparado para essa publicação.
