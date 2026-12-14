# TranslationSummary

TranslationSummary é uma ferramenta interna do repositório responsável por descobrir mods e diretórios de tradução, validar os arquivos JSON e gerar o resumo de traduções no README da raiz. O projeto continua sendo executado pelo CI e também pode ser usado localmente.

## Descoberta

- Mods são descobertos por manifest.json, sem lista fixa de nomes.
- Cada diretório i18n é associado ao manifesto ancestral mais próximo.
- Diretórios i18n vazios e diretórios sem default.json também são identificados.
- Diretórios de mods aninhados são associados ao manifesto mais próximo, sem misturar suas traduções com as do mod pai.
- Idiomas são descobertos pelos arquivos JSON existentes. Constants.Languages fornece somente nomes amigáveis e links conhecidos; idiomas desconhecidos são exibidos pelo código.
- Caminhos arquivados, diretórios de teste e saídas de build configurados para exclusão não são percorridos.

## Uso

Execute a partir da raiz do repositório para validar e atualizar somente o bloco gerenciado do README:

~~~bash
dotnet run --project TranslationSummary/TranslationSummary.csproj --configuration Release
~~~

Valide sem modificar arquivos:

~~~bash
dotnet run --project TranslationSummary/TranslationSummary.csproj --configuration Release -- --check
~~~

Um diretório alternativo pode ser informado ao modo de validação:

~~~bash
dotnet run --project TranslationSummary/TranslationSummary.csproj --configuration Release -- --check ./path/to/repository
~~~

O modo padrão exige que README.md exista e contenha exatamente uma ocorrência de cada marcador, em linhas próprias e na ordem correta:

~~~markdown
<!-- TRANSLATIONS:START -->
<!-- TRANSLATIONS:END -->
~~~

Somente o conteúdo entre os marcadores é substituído. O atualizador preserva o conteúdo externo byte a byte, a codificação UTF-8, eventual BOM e o padrão de quebra de linha. A escrita usa um arquivo temporário no mesmo diretório e só ocorre quando o conteúdo realmente muda. Marcadores ausentes, duplicados, fora de ordem ou fora de uma linha própria causam erro sem modificar o README.

## Status do relatório

- Mod sem diretório i18n: sem suporte a traduções.
- Diretório sem default.json: referência ausente/inválida.
- default.json válido sem arquivos de idioma: sem traduções.
- Tradução completa: JSON válido, sem divergências e sem TODO.
- Tradução incompleta: chaves ausentes/adicionais, tokens divergentes ou TODO.
- Tradução inválida: JSON inválido, raiz incompatível ou propriedades duplicadas.

Os diagnósticos de erro e os avisos TODO são incluídos no mesmo bloco gerenciado. Um erro no default.json afeta o diretório de tradução; um erro em um arquivo de idioma afeta somente aquele idioma.

## Regras de validação

- default.json e todos os arquivos JSON de idioma devem usar JSON estrito, com raiz do tipo objeto. Comentários e trailing commas são rejeitados.
- Propriedades duplicadas são rejeitadas. A comparação de chaves é case-insensitive.
- Chaves ausentes são reportadas como MISSING_KEY.
- Chaves adicionais são reportadas como EXTRA_KEY; podem ser obsoletas, mas a ferramenta não presume obsolescência histórica sem uma referência anterior.
- Tokens são comparados nos valores textuais, incluindo {0}, {{Season}}, %s, %d e %%. A ordem pode mudar, mas os nomes e a quantidade de ocorrências devem ser preservados.
- Marcadores // TODO nos valores traduzidos geram TODO_MARKER. Eles não falham isoladamente a validação, mas impedem o status completo.
- Diagnósticos incluem o caminho relativo ao mod e, quando disponíveis, linha e coluna.
- Falhas de leitura/acesso são erros operacionais, diferentes de JSON inválido.

## Códigos de saída

| Código | Significado |
| ---: | --- |
| 0 | Validação concluída sem erros. Avisos TODO são permitidos. |
| 1 | Uma ou mais falhas de validação foram encontradas. No modo padrão, o relatório ainda é atualizado. |
| 2 | Uso inválido da CLI ou erro operacional/configuração que impediu a validação ou a atualização segura do README. |

--check nunca grava ou modifica arquivos. O modo padrão atualiza o relatório mesmo quando há erros de validação, mas retorna 1. Erros de marcadores ou de I/O impedem a escrita e retornam 2.

## CI

O workflow .github/workflows/tests.yml mantém a validação de traduções no job `validar-translation-summary`. Em PRs, ele detecta alterações em qualquer caminho `i18n/` e, quando existem, executa o modo padrão para validar os arquivos e gerar o README atualizado.

- A validação e a geração são feitas pela mesma execução do TranslationSummary, sem duplicar regras ou executar uma segunda validação independente.
- Em PRs originadas de branches do próprio repositório, o job faz commit somente de README.md quando o bloco gerenciado realmente muda e envia o commit para a própria branch da PR.
- Em PRs de forks, o job não tenta fazer push. O README gerado é disponibilizado como artefato.
- Se a validação encontrar erros, o relatório é atualizado/publicado quando possível e o job termina como falha. Erros operacionais ou marcadores inválidos interrompem a execução.
- Em PRs sem alterações em diretórios i18n e em pushes para main, o job executa `--check`, sem escrever arquivos.
- O commit usa a identidade github-actions[bot], não cria commits vazios e não altera conteúdo fora do bloco gerenciado.

A matriz Python fixa por mod foi removida: TranslationSummary é a fonte única da validação automatizada de traduções. O script Python legado e seus testes unitários permanecem disponíveis, mas não são executados como matriz por mod no CI. Os commits do bot usam GITHUB_TOKEN e não iniciam ciclos de workflow.

## Testes

A suíte consolidada cobre descoberta dinâmica, associação de diretórios aninhados, status, JSON, chaves, tokens, TODO, determinismo, códigos de saída, preservação do README, marcadores inválidos, BOM, quebras de linha e idempotência.
