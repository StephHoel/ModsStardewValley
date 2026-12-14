# 020 - TranslationSummary: atualizar diagnósticos de tradução no README

**Prioridade:** P2  
**Área:** TranslationSummary / README / CI  
**Situação:** Planejada  
**Relacionada:** [Spec 013 - TranslationSummary: validação e atualização automática do README via CI](../done/013-translation-summary-validation.md)

## Contexto

A Spec 013 introduziu a geração automática do bloco de diagnósticos de validação de traduções no README da raiz. Entretanto, quando uma execução registra um erro, como uma chave ausente em um arquivo de idioma, o diagnóstico pode permanecer no README mesmo depois que a tradução é corrigida.

Por exemplo:

```text
## Translation validation

- Error: i18n/pt.json: [MISSING_KEY] Key 'PlayerUnavailable'. The translation is missing a key from default.json.
```

Se a chave `PlayerUnavailable` for adicionada posteriormente, o bloco antigo não deve continuar no README. Além de apresentar informação desatualizada, isso pode levar o leitor a interpretar a tradução como `partly translated` mesmo quando o problema já foi resolvido.

A Spec 020 complementa a Spec 013: o conteúdo gerenciado deve representar os resultados da validação atual, e não preservar diagnósticos históricos.

## Objetivo

Garantir que todos os diagnósticos de tradução exibidos no README sejam revalidados em cada execução relevante do TranslationSummary e que informações resolvidas sejam removidas automaticamente.

## Requisitos funcionais

### 1. Revalidação dos diagnósticos

- A cada execução do TranslationSummary que atualize ou valide o resumo de traduções, validar novamente todos os arquivos de idioma descobertos, conforme as regras existentes.
- Não tratar os diagnósticos já presentes no README como fonte de verdade.
- Gerar a lista de erros e avisos exclusivamente a partir dos resultados da validação dos arquivos atuais.
- Um erro anteriormente registrado que não seja mais encontrado deve desaparecer do README na próxima atualização.
- Diagnósticos que ainda existam devem continuar sendo apresentados, mesmo que tenham sido registrados em execução anterior.
- A atualização deve contemplar todos os idiomas e mods descobertos, não apenas os arquivos alterados no commit atual.

### 2. Remoção do bloco quando não houver erros

- Se a validação atual não produzir diagnósticos que devam ser exibidos, remover integralmente do README o cabeçalho `## Translation validation` e seu conteúdo gerado.
- A remoção não deve apagar nem modificar a seção `## Translating the mods`, a tabela de status ou qualquer outro conteúdo fora do bloco de diagnósticos.
- Se ainda houver diagnósticos, manter o bloco e substituir seu conteúdo pela lista atualizada.
- Não deixar cabeçalho vazio, linhas de erro obsoletas ou separadores residuais após a remoção.
- O exemplo de chave ausente deve deixar de aparecer assim que a chave for adicionada e a validação confirmar que não há mais esse problema.

### 3. Status das traduções

- O status de cada idioma deve continuar sendo calculado a partir dos arquivos atuais e das regras da Spec 013.
- A correção de uma chave ausente deve permitir que o idioma deixe de ser classificado como `partly translated` quando não houver outros erros, avisos ou divergências que impeçam o status completo.
- A remoção do diagnóstico do README e o cálculo do status devem usar a mesma execução e os mesmos resultados de validação.
- Não marcar uma tradução como completa se outros problemas ainda forem identificados.

### 4. Integração com README e CI

- A geração do README deve refletir os diagnósticos atuais tanto quando houver alterações em arquivos `i18n/` quanto em execuções de validação sem essas alterações.
- O fluxo de CI não deve depender exclusivamente da detecção de mudanças em `i18n/` para atualizar diagnósticos que possam ter ficado obsoletos.
- Quando a validação atual não encontrar diagnósticos e o README contiver um bloco antigo, a automação deve removê-lo e persistir a alteração conforme as permissões e regras de commit já existentes.
- Preservar integralmente o conteúdo fora dos blocos gerenciados, incluindo o bloco `TRANSLATIONS:START` / `TRANSLATIONS:END` e as demais seções do README.
- Manter a atualização idempotente: execuções consecutivas com os mesmos arquivos devem produzir o mesmo README e não criar commits vazios.
- Preservar o comportamento seguro para PRs de forks e as proteções existentes contra escrita indevida.
- Não criar workflows paralelos nem duplicar as regras de validação já centralizadas no TranslationSummary.

### 5. Compatibilidade com a Spec 013

- Manter as regras de descoberta, validação de JSON, comparação de chaves, tokens, marcadores TODO, status, ordenação e códigos de saída definidas na Spec 013.
- Manter o modo `--check` sem escrita para uso local e cenários em que a validação deve apenas verificar o estado.
- Garantir que o modo de geração possa remover o bloco de diagnósticos quando não houver mais itens a exibir.
- Atualizar a documentação da ferramenta e do workflow para explicar que os diagnósticos são recalculados e podem ser removidos automaticamente.
- Não reimplementar funcionalidades já concluídas na Spec 013; esta spec trata da atualização/remoção de diagnósticos obsoletos e da integração necessária para que isso ocorra.

## Fora de escopo

- Alterar critérios de validação ou classificação definidos na Spec 013.
- Alterar o formato ou a estrutura dos arquivos de tradução.
- Corrigir traduções ou adicionar chaves aos arquivos de idioma automaticamente.
- Manter histórico de erros resolvidos no README.
- Alterar os demais conteúdos ou tabelas do README que não sejam gerenciados pelo TranslationSummary.
- Criar um workflow independente para validação de traduções.

## Testes automatizados

- Gerar o README com um diagnóstico de chave ausente e confirmar que ele é exibido.
- Corrigir a chave ausente e executar novamente a geração; confirmar que o diagnóstico e o cabeçalho `Translation validation` são removidos quando não houver outros diagnósticos.
- Manter uma chave ausente e confirmar que o diagnóstico continua presente após nova execução.
- Corrigir um diagnóstico e manter outro; confirmar que somente o resolvido é removido.
- Validar múltiplos idiomas e mods para confirmar que todos os diagnósticos são recalculados em conjunto.
- Confirmar que a tabela de status reflete o estado atual e que uma tradução sem outros problemas deixa de ser `partly translated`.
- Confirmar que avisos e outros erros ainda impedem o status completo conforme as regras existentes.
- Confirmar que a remoção do bloco não altera o conteúdo da seção `Translating the mods`, da tabela ou de qualquer conteúdo fora dos marcadores gerenciados.
- Confirmar idempotência, preservação de codificação e quebras de linha, e ausência de commits vazios.
- Confirmar que `--check` continua sem modificar arquivos.
- Testar o fluxo de CI em PR com alteração em `i18n/` e em execução sem alteração em `i18n/`, incluindo a remoção de um bloco anteriormente gerado.
- Preservar os testes e critérios de aceitação já concluídos na Spec 013.

## Critérios de aceitação

- [ ] Todos os diagnósticos são recalculados a partir dos arquivos atuais em cada execução relevante.
- [ ] Diagnósticos resolvidos são removidos do README na próxima geração.
- [ ] O bloco `Translation validation` é removido por completo quando não há diagnósticos a exibir.
- [ ] Diagnósticos ainda válidos permanecem no bloco.
- [ ] A resolução de um problema atualiza corretamente o status da tradução, sem ignorar outros problemas.
- [ ] A geração preserva integralmente o restante do README e continua idempotente.
- [ ] O CI atualiza o README também quando precisa remover diagnósticos obsoletos, sem depender apenas de alterações em `i18n/`.
- [ ] O modo `--check` permanece sem escrita.
- [ ] Testes automatizados, suíte consolidada e validação do workflow passam.
- [ ] Documentação da ferramenta e do workflow atualizada.
