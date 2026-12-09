<!-- markdownlint-disable-file MD024 -->
# Changelog

Todas as alterações relevantes do Configure Machine Speed estão registradas neste arquivo.

## 2.1.9

### Desempenho

- Mantém uma única instância ativa da configuração em memória e a reutiliza nos eventos do jogo e nos patches Harmony, evitando reler o arquivo JSON a cada operação.
- Sincroniza as alterações, a restauração dos valores padrão, a normalização e o salvamento do GMCM com a configuração ativa em memória.

### Correções

- Registra as opções do Generic Mod Config Menu após a inicialização do jogo, em vez de registrá-las a cada renderização de um menu ativo.
- Registra novamente as opções do GMCM no próximo ciclo de atualização após a troca de idioma do jogo, garantindo que os nomes e a ordenação das máquinas usem o idioma atual.
- Melhora a confiabilidade da configuração de máquinas ao usar IDs qualificados como referência principal e migrar com segurança configurações antigas baseadas em nomes.
- Corrige a progressão do envelhecimento dos Casks pelas qualidades prata e ouro, interrompendo-a somente ao atingir irídio.
- Corrige Casks com itens de qualidade irídio que não eram marcados como prontos para coleta.
- Isola o estado de interação de cada Cask, impedindo que a coleta de um deles afete outro.
- Aplica imediatamente os tempos configurados após a coleta de produtos em Minhocários, Minhocários de Luxo, Máquinas de Isca e Máquinas de Isca de Luxo.
- Inicializa o temporizador do Picador de Madeira com a duração configurada imediatamente após inserir um item, inclusive quando o jogo não inicializa o temporizador.
- Evita que máquinas excluídas sejam afetadas pela inicialização forçada de temporizadores.
- Evita estouro de inteiro ao normalizar valores extremos de tempo de processamento.

### Alterações

- Normaliza entradas duplicadas de máquinas e aplica as exclusões explicitamente antes de configurar os tempos.
- Ignora e informa com segurança nomes antigos que não podem ser resolvidos, em vez de aplicar configurações ambíguas.
- Mantém o envelhecimento dos Casks separado do fluxo normal de configuração dos temporizadores.
- Inicializa os temporizadores no momento correto do ciclo de vida: após inserir um item ou coletar o produto, conforme a máquina.
- Mantém elegíveis à configuração de tempo as máquinas que dependem de atualizações especiais diárias, como Minhocários e Máquinas de Isca.
- Torna o registro dos patches Harmony sincronizado e idempotente, com recuperação em caso de falha durante a aplicação parcial dos patches.

### Testes

- Adiciona testes de regressão para progressão do envelhecimento dos Casks, estado de pronto para coleta e independência entre interações.
- Cobre classificação de máquinas, inicialização dos tempos configurados, prioridade das exclusões, IDs qualificados, migração de nomes antigos e normalização dos tempos de processamento.
- Valida os limites mínimo e máximo dos tempos, o arredondamento para múltiplos de 10 minutos e valores inteiros extremos.
- Amplia a cobertura de regressão para Minhocários, Minhocários de Luxo, Máquinas de Isca, Máquinas de Isca de Luxo e Picador de Madeira.
- Cobre chamadas intercaladas de Casks, independência do estado entre máquinas e as combinações possíveis dos estados de pronto para coleta e presença de produto.

### Compatibilidade

- Alterações feitas diretamente no arquivo de configuração durante a sessão serão carregadas na próxima inicialização do jogo. Não há monitoramento em tempo real do arquivo externo.

### Nexus Mods (English)

- Improved performance by keeping the active configuration in memory instead of repeatedly reading the JSON file during gameplay.
- Synced Generic Mod Config Menu changes, reset, normalization, and saves with the active in-memory configuration.
- Fixed Generic Mod Config Menu registration and ensured machine names and sorting refresh correctly when the game language changes.
- Fixed Cask aging progression through Silver and Gold quality, stopping only at Iridium.
- Fixed Casks containing Iridium-quality items that were not marked as ready for harvest.
- Fixed Cask interaction state so collecting one Cask no longer affects another.
- Fixed Worm Bin and Deluxe Worm Bin timers to apply configured processing times immediately after collecting output.
- Fixed Bait Maker and Deluxe Bait Maker timers when a new processing cycle starts after collection.
- Fixed Wood Chipper timer initialization after inserting an item, including when the game does not initialize the timer.
- Improved machine configuration reliability by using qualified machine IDs and safely migrating legacy name-based settings.
- Improved exclusion handling so excluded machines cannot be affected by forced timer initialization.
- Improved processing-time normalization with a 10-minute minimum, 10-minute increments, configured upper bounds, and overflow protection.
- Improved Harmony patch registration reliability and recovery from partial patch failures.

## 2.1.6

### Correções

- Marca barris de envelhecimento (Casks) que já contêm um item de qualidade irídio como prontos para coleta, mesmo quando o estado de envelhecimento anterior está desatualizado.
- Garante que os Casks avancem pelas qualidades prata e ouro e parem somente ao atingir irídio.
- Mantém o estado de interação de cada Cask independente, impedindo que a coleta de um deles interfira em outro.
- Aplica imediatamente os tempos configurados após a coleta de produtos em Minhocários, Minhocários de Luxo, Máquinas de Isca e Máquinas de Isca de Luxo.
- Inicializa o temporizador do Picador de Madeira com a duração configurada imediatamente após inserir um item, inclusive quando o jogo não inicializa o temporizador.
- Evita estouro de inteiro ao normalizar valores extremos de tempo de processamento.

### Alterações

- Usa os IDs qualificados das máquinas como referência principal da configuração e mantém a correspondência pelo nome antigo somente para migração.
- Normaliza entradas duplicadas de máquinas e aplica as exclusões explicitamente antes de configurar os tempos.
- Ignora e informa com segurança nomes antigos que não podem ser resolvidos, em vez de aplicar configurações ambíguas.
- Mantém o envelhecimento dos Casks separado do fluxo normal de configuração dos temporizadores.
- Inicializa os temporizadores no momento correto do ciclo de vida: após inserir um item ou coletar o produto, conforme a máquina.
- Mantém excluídas as máquinas que dependem de atualizações especiais diárias, permitindo que Minhocários e Máquinas de Isca recebam os tempos configurados.
- Torna o registro dos patches Harmony idempotente e melhora a recuperação em caso de falha durante a aplicação parcial dos patches.

### Testes

- Adiciona testes de regressão para progressão do envelhecimento dos Casks, estado de pronto para coleta e independência entre interações.
- Cobre classificação de máquinas, inicialização dos tempos configurados, prioridade das exclusões, IDs qualificados, migração de nomes antigos e normalização dos tempos de processamento.
- Valida os limites mínimo e máximo dos tempos, o arredondamento para múltiplos de 10 minutos e valores inteiros extremos.

### Nexus Mods (English)

- Fixed Cask aging progression through Silver and Gold quality, stopping only at Iridium.
- Fixed Casks containing an Iridium-quality item that were not marked as ready for harvest.
- Fixed Cask interaction state so collecting one Cask no longer affects another.
- Fixed Worm Bin and Deluxe Worm Bin timers to apply configured processing times immediately after collecting output.
- Fixed Bait Maker and Deluxe Bait Maker timers to apply configured processing times when a new cycle starts after collection.
- Fixed Wood Chipper timer initialization after inserting an item, including Hardwood, so the configured duration is applied immediately.
- Improved machine configuration reliability by using qualified machine IDs and safely migrating legacy name-based settings.
- Improved exclusion handling so excluded machines cannot be affected by forced timer initialization.
- Improved processing-time normalization with a 10-minute minimum, 10-minute increments, configured upper bounds, and overflow protection.
- Improved Harmony patch registration to prevent duplicate patches and handle partial patch failures safely.

## 2.1.5

### Correções

- Reconfigura imediatamente os tempos de Minhocários e Minhocários de Luxo após a coleta do produto, incluindo o próximo ciclo de processamento.
- Mantém os Minhocários elegíveis à configuração de tempo, apesar de sua classificação especial de atualização diária.
- Inicializa o temporizador do Picador de Madeira com a duração configurada imediatamente após a inserção bem-sucedida de um item, quando o jogo ainda não o tiver inicializado.

### Testes

- Adiciona testes de regressão para a classificação de Minhocários, Minhocários de Luxo, Máquinas de Isca, Máquinas de Isca de Luxo e Picador de Madeira.
- Corrige uma expectativa desatualizada nos testes que classificava incorretamente o Picador de Madeira como excluído.

### Nexus Mods (English)

- Fixed Worm Bin and Deluxe Worm Bin timers so configured processing times apply immediately after collecting output and starting the next cycle.
- Fixed Wood Chipper timer initialization after successfully inserting an item.
- Improved regression test coverage for affected machine types and their configuration rules.

## 2.1.4

### Alterações

- Substitui o estado estático compartilhado do patch de coleta de Casks por um snapshot imutável, isolado em cada execução do Harmony por meio de `__state`.
- Preserva a transição original da coleta verificando o estado de pronto para coleta e a presença do produto antes e depois da ação.
- Torna o registro dos patches Harmony sincronizado e idempotente.
- Adiciona a reversão de patches parcialmente aplicados quando o registro do Harmony falha, com mensagens específicas de sucesso e erro.
- Reconfigura as Máquinas de Isca e as Máquinas de Isca de Luxo imediatamente após a coleta do produto, quando o próximo ciclo começa.
- Aplica o tempo configurado imediatamente após a inserção bem-sucedida de um item, mesmo quando a máquina ainda não preencheu `heldObject`, corrigindo o atraso no Picador de Madeira.
- Mantém o envelhecimento dos Casks até as qualidades prata e ouro, interrompendo-o somente ao atingir irídio.
- Limpa o sinalizador anterior de interrupção do envelhecimento em Casks de qualidade inferior, permitindo que saves existentes retomem o envelhecimento após uma melhoria.

### Testes

- Adiciona testes isolados para chamadas intercaladas de Casks, independência do estado entre máquinas e chamadas que não envolvem Casks.
- Cobre as 16 combinações possíveis dos estados anterior e atual de pronto para coleta e presença de produto.
- Adiciona testes de regressão que confirmam que as Máquinas de Isca podem ser configuradas e que as exclusões existentes continuam sendo respeitadas.
- Conclui a validação manual em jogo do comportamento de coleta dos Casks e dos cenários de processamento das máquinas afetadas.

### Nexus Mods (English)

- Fixed Cask collection state handling to prevent interactions with one Cask from affecting another.
- Fixed Cask aging progression and ensured aging can resume after upgrading lower-quality Casks.
- Fixed Bait Maker and Deluxe Bait Maker timers when a new processing cycle starts after collection.
- Fixed Wood Chipper timing so configured durations apply immediately after item insertion.
- Improved Harmony patch registration reliability and recovery from partial patch failures.
