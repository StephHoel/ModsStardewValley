# Especificações concluídas

Esta pasta reúne especificações cujo escopo foi encerrado. Quando houver validações não realizadas, elas devem permanecer explicitamente registradas na própria spec.

| Spec | Mod / área | Prioridade | Foco | Situação |
| --- | --- | ---: | --- | --- |
| [001](001-addmoney-safety-and-feedback.md) | AddMoney | P1 | Validação do saldo e feedback | Concluída e validada manualmente no jogo |
| [002](002-addmoney-config-and-nexus-consistency.md) | AddMoney | P2 | Normalização da configuração, entrada numérica no GMCM, limite da carteira e alinhamento com o Nexus | Concluída, testes automatizados e validação manual aprovados |
| [003](003-autowater-toggle-keybind.md) | AutoWater | P1 | Comportamento da tecla de alternância | Concluída e validada manualmente no jogo |
| [004](004-autowater-gmcm-reset-state.md) | AutoWater | P1 | Estado após redefinição no GMCM | Concluída e validada manualmente no jogo |
| [005](005-autowater-location-coverage.md) | AutoWater | P1 | Cobertura de interiores e localidades personalizadas | Concluída e validada manualmente no jogo |
| [006](006-autowater-compatibility-metadata.md) | AutoWater | P2 | Auditoria de compatibilidade e alinhamento da documentação | Concluída, auditoria técnica e documentação revisadas |
| [008](008-machinespeed-runtime-indexing.md) | Configure Machine Speed | P2 | Ciclo de vida do GMCM e configuração ativa em memória | Concluída, validada e aprovada pelo usuário |
| [009](009-machinespeed-state-and-patch-isolation.md) | Configure Machine Speed | P1 | Isolamento de estado dos patches Harmony | Concluída e validada manualmente no jogo |
| [010](010-machinespeed-processing-rules.md) | Configure Machine Speed | P1 | Regras e exceções de processamento | Concluída e validada manualmente no jogo |
| [011](011-utils-location-api-compatibility.md) | Utils | P1 | Migração para API pública de localidades, deduplicação por referência e integração dos consumidores | Concluída, CI aprovado e validada no jogo |
| [013](013-translation-summary-validation.md) | TranslationSummary | P2 | Validação de traduções, geração segura do resumo e automação no CI | Concluída, CI aprovado e fluxos principais validados pelo usuário |
| [015](015-documentation-and-nexus-alignment.md) | Todos os mods | P2 | Consistência da documentação | Concluída, revisões técnica e manual aprovadas (PR #38) |
| [014](014-quality-automation-and-regression-tests.md) | Todos os mods | P1 | Suíte automatizada, cobertura e regressão dos três mods | Concluída, CI aprovado, builds locais e testes no jogo aprovados |
| [017](017-addmoney-text-input-guard.md) | AddMoney | P1 | Não acionar atalho durante digitação ou menus | Concluída, testes automatizados e validação manual aprovados (PR #48) |
