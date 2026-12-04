# 013 - TranslationSummary: validação e relatórios

**Prioridade original:** P2  
**Área:** TranslationSummary  
**Situação:** Cancelada

## Justificativa

A validação de paridade das chaves de tradução no CI já foi incluída no escopo da Spec 014. Manter esta especificação separada duplicaria o planejamento e a implementação da mesma validação. Por isso, a Spec 013 foi cancelada e seu trabalho pertinente permanece centralizado na Spec 014.

O cancelamento não significa que todos os requisitos originalmente listados para a ferramenta TranslationSummary foram implementados. A Spec 014 cobre a validação de paridade de chaves e testes de regressão do resumo de traduções; análise de marcadores/tokens, relatórios detalhados e códigos de saída específicos não fazem parte do escopo assumido nesta implementação.

## Escopo absorvido pela Spec 014

- Comparar cada arquivo de tradução com o respectivo `i18n/default.json`.
- Rejeitar JSON inválido, chaves duplicadas, chaves ausentes e chaves adicionais.
- Executar validação independente por mod no CI.
- Cobrir os cenários válidos e inválidos do validador com testes automatizados.
