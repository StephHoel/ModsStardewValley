# 013 - TranslationSummary: validação e atualização automática do README via CI

**Prioridade:** P2  
**Área:** TranslationSummary  
**Situação:** Implementação ajustada na PR [#37](https://github.com/StephHoel/ModsStardewValley/pull/37); validação do novo fluxo de CI pendente

## Contexto

A ferramenta de console compara os arquivos de tradução de cada mod e gera a tabela de status no README da raiz do repositório. A implementação anterior ignorava silenciosamente arquivos JSON inválidos, não identificava chaves adicionais nem divergências de tokens e sempre escrevia o README, o que impedia seu uso seguro como etapa automatizada.

O objetivo desta spec é tornar a verificação e a atualização do resumo de traduções uma responsabilidade do CI. Não deve ser necessário executar o TranslationSummary manualmente para manter o README atualizado. O CI deve descobrir os mods e seus idiomas diretamente da estrutura do repositório, validar os arquivos e atualizar somente a seção de traduções do README, preservando integralmente as demais informações existentes.

## Requisitos funcionais

### 1. Sintaxe e estrutura dos arquivos JSON

- Descobrir diretórios `i18n` que contenham arquivos JSON mesmo quando `default.json` estiver ausente.
- Descobrir dinamicamente os mods a partir da estrutura do repositório. Não manter uma lista fixa de nomes de mods no código ou no workflow.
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

Marcadores `// TODO` em valores textuais devem ser reportados como avisos (`TODO_MARKER`). Avisos não causam falha na validação do CI, mas impedem que a tradução seja classificada como completa.

### 4. Status e determinismo

- Preencher os status de cada mod uma única vez por execução.
- Limpar o estado calculado antes de um novo preenchimento, evitando acumulação de entradas e avisos em chamadas repetidas.
- Uma tradução com JSON inválido, chaves ausentes/adicionais, divergência de tokens ou marcador TODO não pode ser classificada como completa.
- Distinguir explicitamente, no relatório, pelo menos os seguintes cenários:
  - mod sem diretório `i18n`: sem suporte a traduções;
  - diretório `i18n` sem `default.json`: configuração de tradução inválida/incompleta;
  - `default.json` sem arquivos de idioma: referência disponível, mas sem traduções;
  - idioma com todos os requisitos atendidos: completo;
  - idioma com avisos ou divergências: incompleto;
  - arquivo JSON inválido ou falha operacional: inválido/erro, com diagnóstico.
- Ordenar mods, diretórios, arquivos, idiomas, chaves e diagnósticos com comparações independentes da cultura do sistema.
- Execuções repetidas sobre os mesmos arquivos devem produzir os mesmos diagnósticos e o mesmo relatório.

### 5. Geração segura da seção de traduções do README

- A geração deve atualizar exclusivamente o bloco delimitado pelos marcadores `<!-- TRANSLATIONS:START -->` e `<!-- TRANSLATIONS:END -->` no `README.md` da raiz.
- O conteúdo gerado deve refletir a descoberta dinâmica de mods, idiomas e seus status, incluindo os cenários descritos nesta spec.
- Todo conteúdo fora dos marcadores deve permanecer byte a byte inalterado, incluindo seções, tabelas, comentários, links e informações que não sejam relacionadas ao resumo de traduções.
- A ferramenta não pode substituir nem reconstruir o README inteiro.
- Exigir exatamente uma ocorrência de cada marcador e que o marcador de início venha antes do marcador de fim. Se os marcadores estiverem ausentes, duplicados ou fora de ordem, interromper a operação com erro claro e não modificar nenhum arquivo.
- Preservar o conteúdo existente fora do bloco, a codificação UTF-8 e o padrão de quebra de linha do arquivo.
- A geração deve ser idempotente: se os dados não mudarem, uma nova execução não deve produzir alterações no README.
- O modo de validação sem escrita deve continuar disponível para testes automatizados e uso local, sem alterar arquivos.

### 6. Integração com CI

- O GitHub Actions deve executar a ferramenta TranslationSummary como fonte única das regras de validação e geração. Não duplicar a descoberta de mods, a comparação de chaves ou a lógica de status em scripts Python ou em matrizes fixas no YAML.
- O workflow deve descobrir e validar automaticamente todos os mods que possuam estrutura de tradução, sem lista hardcoded de mods.
- O job de validação de traduções já existente deve detectar alterações em qualquer arquivo dentro de qualquer diretório `i18n/` e, nesses PRs, executar o modo de geração do TranslationSummary.
- A validação e a geração devem ocorrer na mesma execução da ferramenta, sem duplicar a lógica ou manter um workflow independente para a mesma finalidade.
- Em PRs sem alterações em `i18n/` e em pushes para `main`, o job deve manter a validação sem escrita (`--check`).
- Quando a execução estiver em uma branch do próprio repositório e houver permissão de escrita, o workflow deve criar um commit somente se o README tiver sido alterado, enviando a atualização para a branch da PR.
- O commit automatizado deve usar identidade explícita de bot e mensagem convencional apropriada. A automação não deve criar commits vazios nem sobrescrever alterações fora do bloco gerenciado.
- A automação não deve criar ciclos de execução. O desenho do workflow deve considerar que commits feitos com `GITHUB_TOKEN` normalmente não disparam novas execuções de workflow.
- Em PRs originadas de forks, o workflow não deve tentar contornar as restrições de permissão nem expor credenciais. Deve disponibilizar o README gerado como artefato e informar que a atualização automática da branch não foi possível.
- Falhas de validação, erros operacionais ou problemas com os marcadores devem falhar o job e apresentar diagnóstico suficiente para correção.
- O workflow deve continuar executando a suíte automatizada .NET e os demais testes já existentes.

### 7. Interface de linha de comando

Manter os modos de geração e validação acessíveis para desenvolvimento e testes locais:

- Modo padrão: gerar/atualizar o bloco de traduções no README.
- `TranslationSummary --check [diretório]`: validar sem escrever em arquivos.
- Sem diretório, validar a raiz do repositório.
- Com diretório, validar a raiz informada.
- O modo `--check` não pode criar, sobrescrever ou modificar o README nem qualquer outro arquivo.
- A geração normal do relatório deve incluir os diagnósticos de validação.

Códigos de saída:
- `0`: validação concluída sem erros. Avisos TODO são permitidos.
- `1`: uma ou mais falhas de validação foram encontradas.
- `2`: uso inválido da CLI ou erro operacional que impediu a validação ou a atualização segura do README.

## Critérios de aceitação

- [x] Testes cobrem JSON válido, JSON inválido, raiz não objeto e propriedades duplicadas.
- [x] Testes cobrem descoberta dinâmica de mods e diretórios `i18n`, inclusive vazios e sem `default.json`.
- [x] Testes cobrem chaves ausentes e adicionais.
- [x] Testes cobrem tokens iguais, tokens divergentes e preservação da quantidade de ocorrências.
- [x] Testes cobrem marcadores TODO como avisos que impedem status completo, mas não falham isoladamente o código de saída da validação.
- [x] Testes cobrem diagnóstico com caminho, linha e coluna quando disponíveis.
- [x] Testes cobrem chamadas repetidas do preenchimento de status sem duplicação.
- [x] Execuções repetidas produzem resultados determinísticos.
- [x] Testes cobrem os cenários de status descritos na seção 4.
- [x] Testes cobrem a substituição somente do bloco entre os marcadores.
- [x] Testes comprovam que todo o conteúdo do README fora dos marcadores permanece inalterado.
- [x] Testes cobrem marcadores ausentes, duplicados e fora de ordem, garantindo que nenhum arquivo seja modificado nesses casos.
- [x] Testes comprovam idempotência e preservação da codificação/quebras de linha.
- [x] `--check` não modifica arquivos.
- [x] Testes cobrem os códigos de saída `0`, `1` e `2`.
- [x] O CI descobre mods e idiomas dinamicamente e executa a ferramenta como fonte única das regras de tradução.
- [ ] O job de validação existente detecta mudanças em qualquer diretório `i18n/` e, nesses PRs, valida e gera o resumo na mesma execução do TranslationSummary.
- [ ] O CI atualiza a branch da PR própria somente quando o README muda e possui permissão de escrita.
- [ ] Para PRs de forks, o CI disponibiliza o README gerado como artefato sem tentar realizar push.
- [ ] O CI falha quando há erro de validação, erro operacional ou configuração inválida dos marcadores.
- [ ] PRs sem mudanças em `i18n/` e pushes para `main` continuam usando `--check`, sem escrita.
- [ ] A suíte .NET e os demais jobs existentes continuam sendo executados após a integração.
- [x] O README mantém todas as informações existentes fora do bloco gerenciado.
- [x] A geração local continua disponível, mas não é necessária para manter o README atualizado no fluxo normal do projeto.

## Escopo de validação Python anterior

A matriz fixa por mod que executava scripts/validate-translations.py foi removida de .github/workflows/tests.yml. A suíte de testes unitários Python foi preservada, assim como o script para uso local. A descoberta e validação automatizadas de todos os mods são responsabilidade exclusiva do TranslationSummary.

## Implementação na PR #37

A implementação foi organizada em commits funcionais na branch spec/013-translation-summary-validation:

1. Descoberta dinâmica de mods, diretórios i18n e idiomas.
2. Consolidação do cálculo de status no TranslationValidator.
3. Atualizador seguro do bloco do README, com preservação do conteúdo externo.
4. Geração dinâmica do relatório e integração com a CLI.
5. Integração da geração ao job de validação existente em `.github/workflows/tests.yml`, detecção dinâmica de alterações em `i18n/`, atualização da branch da PR própria e artefato seguro para forks. O workflow dedicado foi removido.
6. Documentação da ferramenta, dos workflows e dos critérios de validação.

O TranslationSummary.csproj permanece como núcleo da solução. O job de validação existente executa a ferramenta: em PRs com mudanças em `i18n/`, gera o relatório e publica a atualização permitida; nos demais cenários, usa `--check`.

## Validação

A suíte .NET, os limites de cobertura de 99% em linhas e branches, o TranslationSummary --check e a validação estrutural do repositório passaram após a implementação do gerador. Os testes automatizados também cobrem a substituição delimitada, a preservação byte a byte do conteúdo externo, os marcadores inválidos, a codificação, as quebras de linha e a idempotência.

**Pendente antes de encerrar a spec:** executar o CI após a integração para confirmar que uma alteração em arquivo dentro de `i18n/` dispara a geração, que a branch da PR própria recebe somente o commit de README.md quando necessário, que PRs de forks recebem o artefato sem tentativa de push e que erros de validação mantêm o job falho. Também é necessário confirmar que PRs sem mudanças em `i18n/` usam `--check` e que a suíte geral continua sendo executada. Não há validação manual dentro do jogo prevista para esta ferramenta.
