# 013 - TranslationSummary: validação e relatórios

**Prioridade:** P2  
**Área:** TranslationSummary  
**Situação:** Implementação em andamento na PR [#37](https://github.com/StephHoel/ModsStardewValley/pull/37)

## Contexto

A ferramenta de console compara `default.json` com os arquivos de tradução e gera a tabela de status no README da raiz do repositório. A implementação anterior ignorava silenciosamente arquivos JSON inválidos, não identificava chaves adicionais nem divergências de tokens e sempre escrevia o README, o que impedia seu uso seguro como etapa de validação no CI.

## Requisitos funcionais

### 1. Sintaxe e estrutura dos arquivos JSON

- Descobrir diretórios `i18n` que contenham arquivos JSON mesmo quando `default.json` estiver ausente.
- Validar `default.json` e todos os arquivos JSON de idioma encontrados nesses diretórios.
- Exigir sintaxe JSON estrita (sem comentários ou trailing commas) e que a raiz de cada arquivo seja um objeto JSON.
- Rejeitar propriedades duplicadas. A comparação de nomes de chave deve ser case-insensitive, em consistência com o status atual das traduções.
- Informar o caminho relativo ao mod, o idioma quando aplicável, a linha e a coluna disponibilizadas pelo parser.
- Não ignorar arquivos inválidos silenciosamente.
- Tratar falhas de leitura/acesso como erros operacionais, diferentes de JSON inválido.

### 2. Comparação de chaves

- Relatar cada chave presente em `default.json` e ausente na tradução (`MISSING_KEY`).
- Relatar cada chave presente na tradução e ausente em `default.json` (`EXTRA_KEY`).
- Chaves adicionais podem ser obsoletas, mas a ferramenta não consegue afirmar obsolescência histórica sem uma versão anterior de referência. Portanto, devem ser reportadas como adicionais e identificadas como potencialmente obsoletas.
- Comparar chaves sem diferenciar maiúsculas e minúsculas, preservando o comportamento já existente.

### 3. Marcadores e tokens de formatação

Comparar os tokens presentes nos valores textuais de cada chave compartilhada entre `default.json` e a tradução.

Padrões reconhecidos:
- Placeholders numerados, como `{0}` e `{1}`.
- Tokens nomeados do jogo, como `{{Season}}`.
- Tokens de formatação printf, como `%s`, `%d` e `%%`.

A comparação deve preservar a quantidade de ocorrências de cada token, mas não exigir que eles apareçam na mesma ordem do texto original. Uma tradução pode reorganizar a frase sem perder os argumentos de formatação.

Marcadores `// TODO` em valores textuais devem ser reportados como avisos (`TODO_MARKER`). Avisos não causam falha no modo `--check`.

### 4. Status e determinismo

- Preencher os status de cada mod uma única vez por execução.
- Limpar o estado calculado antes de um novo preenchimento, evitando acumulação de entradas e avisos em chamadas repetidas.
- Uma tradução com JSON inválido, chaves ausentes/adicionais, divergência de tokens ou marcador TODO não pode ser classificada como completa.
- Ordenar mods, diretórios, arquivos, idiomas, chaves e diagnósticos com comparações independentes da cultura do sistema.
- Execuções repetidas sobre os mesmos arquivos devem produzir os mesmos diagnósticos e o mesmo relatório.

### 5. Interface de linha de comando

Manter o comportamento padrão de geração do README e adicionar:

`TranslationSummary --check [diretório]`

- Sem diretório, validar a raiz do repositório.
- Com diretório, validar a raiz informada.
- O modo `--check` não pode criar, sobrescrever ou modificar o README nem qualquer outro arquivo.
- A geração normal do relatório deve incluir os diagnósticos de validação.

Códigos de saída:
- `0`: validação concluída sem erros. Avisos TODO são permitidos.
- `1`: uma ou mais falhas de validação foram encontradas.
- `2`: uso inválido da CLI ou erro operacional que impediu a validação.

### 6. Integração com CI

- Executar `TranslationSummary --check` no workflow de testes.
- Propagar os códigos de saída para o GitHub Actions.
- Manter a validação Python independente por mod como verificação complementar de paridade de chaves.

## Critérios de aceitação

- [ ] Testes cobrem JSON válido, JSON inválido, raiz não objeto e propriedades duplicadas.
- [ ] Testes cobrem chaves ausentes e adicionais.
- [ ] Testes cobrem tokens iguais, tokens divergentes e preservação da quantidade de ocorrências.
- [ ] Testes cobrem marcadores TODO como avisos que não falham a validação.
- [ ] Testes cobrem diagnóstico com caminho, linha e coluna quando disponíveis.
- [ ] Testes cobrem chamadas repetidas do preenchimento de status sem duplicação.
- [ ] Execuções repetidas produzem resultados determinísticos.
- [ ] `--check` não modifica o README.
- [ ] Testes cobrem os códigos de saída `0`, `1` e `2`.
- [ ] O CI executa o modo `--check` e falha quando a validação retorna `1` ou `2`.
- [ ] O modo padrão continua gerando o README de tradução.

## Validação de chaves independente por mod

O workflow `.github/workflows/tests.yml` já executa uma validação Python independente para:

- AddMoney: compara todos os arquivos `AddMoney/i18n/*.json` com `AddMoney/i18n/default.json`.
- AutoWater: compara todos os arquivos `AutoWater/i18n/*.json` com `AutoWater/i18n/default.json`.
- ConfigureMachineSpeed: compara todos os arquivos `ConfigureMachineSpeed/i18n/*.json` com `ConfigureMachineSpeed/i18n/default.json`.

Cada job falha quando encontra JSON inválido, arquivo de referência ausente, chaves ausentes ou chaves extras. Essa verificação permanece como proteção independente e não substitui a análise de tokens, os diagnósticos detalhados ou os códigos de saída do TranslationSummary.

## Implementação na PR #37

A implementação está sendo retomada sobre a `main` atual. A PR foi fechada anteriormente sem diferenças restantes em relação à base; a branch foi mantida e está sendo usada para os novos commits desta implementação.

## Validação

A conclusão da spec depende da aprovação dos testes automatizados e do CI. Não há validação manual dentro do jogo prevista para esta ferramenta.
