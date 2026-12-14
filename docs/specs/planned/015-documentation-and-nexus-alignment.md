# 015 - Todos os mods: alinhamento da documentação e do Nexus

**Prioridade:** P2  
**Área:** Transversal

## Contexto

A documentação dos mods evoluiu ao longo de várias PRs. Parte do escopo inicialmente levantado nesta especificação já foi implementada e validada na `main`, portanto não deve ser refeita. Esta especificação passa a cobrir somente lacunas documentais ainda existentes, usando o comportamento e os arquivos da `main` como referência obrigatória.

## Escopo

Revisar a documentação voltada aos usuários e as informações destinadas às páginas do Nexus Mods dos três mods distribuídos:

- AddMoney
- AutoWater
- ConfigureMachineSpeed

A revisão deve comparar cada afirmação documental com o código, os manifestos, as configurações padrão, os changelogs e os registros de validação existentes na `main`. Corrigir apenas informações ausentes, desatualizadas, contraditórias ou pouco claras.

## Itens já cobertos na main (não repetir)

- **Metadados básicos e validação dos manifestos:** os três manifestos já possuem os campos essenciais e a workflow `.github/workflows/validate.yml` valida JSON, presença dos manifestos e campos obrigatórios.
- **Versões dos projetos:** a versão dos mods é mantida nos respectivos `.csproj`; o manifesto usa `%ProjectVersion%`. A ferramenta VersionUpdater e a validação de versão já documentam e automatizam esse fluxo.
- **Compatibilidade do AutoWater:** a spec 006 foi concluída. O requisito mínimo de SMAPI 4.2.0 no manifesto e na página do Nexus foi conferido e ajustado.
- **Documentação técnica do ConfigureMachineSpeed:** a descrição atual já documenta regras de configuração, IDs qualificados, migração de nomes antigos, exclusões, tempos, Casks, máquinas especiais, GMCM e comportamento dos temporizadores.
- **Comportamento e regras funcionais:** as specs concluídas e os changelogs existentes já registram as correções implementadas. Não reimplementar funcionalidades como parte desta tarefa.
- **Traduções:** a validação automatizada, a geração do resumo no README e os marcadores de cobertura são responsabilidade da ferramenta TranslationSummary e da automação concluída na spec 013. Não duplicar essa validação nesta spec.

Esses itens podem ser consultados para confirmar a precisão das descrições, mas não devem gerar uma nova implementação ou uma segunda automação.

### Funcionalidade identificada fora do escopo

Durante a revisão do AutoWater, foi identificada uma melhoria funcional independente da correção documental: permitir que o usuário escolha separadamente se o evento `DayStarted` deve irrigar solo arado, vasos internos e a tigela do animal. Essa solicitação foi separada da presente especificação e registrada em [Spec 019 - AutoWater: seleção dos alvos de irrigação automática](019-autowater-selective-watering.md). A implementação funcional não faz parte da Spec 015.

## Requisitos restantes

- Auditar `AddMoney/DESCRIPTION.md`, `AutoWater/DESCRIPTION.md` e `ConfigureMachineSpeed/DESCRIPTION.md` contra o comportamento efetivo na `main`. Corrigir somente divergências comprovadas e informações relevantes que estejam ausentes para instalação, configuração, uso, compatibilidade, limitações ou solução de problemas.
- Verificar se as seções em inglês destinadas ao Nexus nos changelogs de cada mod refletem as alterações efetivamente registradas e se não contradizem as descrições públicas. Não reconstruir histórico de versões sem evidência no repositório.
- Revisar o README raiz apenas quanto às informações gerais dos mods, links e instruções de desenvolvimento que estejam comprovadamente desatualizadas. Preservar o bloco gerenciado de traduções e sua automação; não editar manualmente o conteúdo gerado.
- Manter os formatos próprios de publicação: `DESCRIPTION.md` deve continuar no formato BBCode aceito pelo Nexus; changelogs do repositório podem usar Markdown e devem manter separadas as informações em português e as notas em inglês destinadas ao Nexus.
- Não alterar código, configurações, manifestos, versões, workflows ou páginas externas do Nexus. Se a auditoria identificar um problema funcional ou de metadados que exija esse tipo de mudança, registrá-lo como fora do escopo e propor uma especificação separada.

## Critérios de aceitação

- Cada afirmação alterada nas descrições públicas corresponde ao comportamento e às limitações comprováveis na `main`.
- As descrições dos três mods não contêm instruções contraditórias, promessas não suportadas ou informações obsoletas identificadas durante a auditoria.
- As notas em inglês dos changelogs, quando existentes, permanecem coerentes com as alterações documentadas no próprio repositório; lacunas históricas sem evidência permanecem explicitamente sem reconstrução.
- O README raiz contém somente informações gerais atuais e seu bloco gerenciado de traduções permanece intacto.
- Nenhuma funcionalidade, validação, automação ou documentação já concluída nas specs 006, 013 e 014 é refeita.
- A revisão é limitada a arquivos de documentação e não altera o comportamento dos mods.

## Plano de execução e situação atual

A execução foi dividida em etapas para manter a auditoria, as alterações documentais e a revisão final separadas. O escopo continua exclusivamente documental.

| Etapa | Atividade | Situação |
| --- | --- | --- |
| 1 | Auditar descrições, changelogs e README contra a `main`; registrar os achados antes das alterações | Concluída |
| 2 | Alinhar descrição e changelog do AddMoney | Alterações concluídas e aprovadas em revisão manual |
| 3 | Alinhar descrição e changelog do AutoWater | Alterações concluídas; revisão manual do usuário pendente |
| 4 | Alinhar descrição e changelog do ConfigureMachineSpeed | Alterações concluídas; revisão manual do usuário pendente |
| 5 | Revisar README, links, testes, workflows e VersionUpdater | Alterações concluídas; revisão manual do usuário pendente |
| 6 | Conferir BBCode, Markdown, links, escopo e diff completo da PR | Revisão técnica concluída; fechamento depende das revisões manuais pendentes |

### Plano para concluir

1. Fazer a revisão manual das alterações das etapas 3, 4 e 5, verificando o conteúdo publicado e a precisão das instruções.
2. Registrar e corrigir somente divergências concretas encontradas nessa revisão, mantendo a `main` como referência para comportamento e histórico.
3. Repetir a revisão técnica do diff após eventuais correções.
4. Considerar a Spec 015 concluída somente depois da aprovação manual das etapas pendentes e da confirmação de que o diff continua limitado à documentação prevista.

Não há implementação de código pendente nesta especificação. A seleção independente dos alvos de irrigação do AutoWater pertence à Spec 019; a atualização dos diagnósticos obsoletos de tradução no README pertence à Spec 020. Nenhuma dessas funcionalidades deve ser antecipada ou duplicada aqui.

## Registro da auditoria e diagnóstico (Etapa 1)

Auditoria realizada usando os arquivos e o código da `main` como referência. Esta seção registra os achados antes de qualquer edição nas descrições, changelogs ou README.

### AddMoney

**Descrição (`AddMoney/DESCRIPTION.md`)**

- O valor padrão de 100.000 Gold e as regras de normalização descritas estão alinhados com `ModConfig.cs`, `ConfigUtils.cs` e o processamento do saldo.
- Informação ausente: a tecla padrão é `G` (`ModConfig.ButtonToAddMoney`), embora a descrição diga corretamente que a tecla pode ser configurada.
- Informação ausente: o atalho não é acionado enquanto há um menu aberto ou um campo de texto ativo. Esse comportamento foi implementado na Spec 017 e já está registrado no changelog 1.3.5; vale expô-lo na descrição para evitar surpresa ao usuário.
- Não foi encontrada divergência comprovada nas regras de valores inteiros, limites de `Int32` ou adição parcial ao saldo.

**Changelog (`AddMoney/CHANGELOG.md`)**

- As notas 1.3.5 em português e inglês correspondem ao bloqueio do atalho em menus e campos de texto, implementado na PR 48.
- A versão 1.3.4 contém notas em inglês, mas não possui seção inglesa identificada como destinada ao Nexus. As notas em português já registram as regras de valores e saldo. A lacuna é de publicação/tradução, não de histórico funcional.
- Não há indicação de que seja necessário reconstruir versões anteriores.

### AutoWater

**Descrição (`AutoWater/DESCRIPTION.md`)**

- Divergência: “watered overnight” não corresponde ao código. A rotina é executada no evento `DayStarted`, no início do dia.
- Afirmação ampla demais: “all crops” sugere cobertura de qualquer cultivo. O código altera o estado de `HoeDirt`, rega objetos `IndoorPot` e a tigela do pet; não implementa uma operação genérica sobre todos os tipos de cultivo.
- Divergência: “Toggle ... anytime” ignora as condições do handler. A tecla só alterna o estado quando o mundo está pronto, o jogador é o anfitrião e não há evento, menu, chat ou campo de texto ativo.
- Divergência/ambiguidade: “All changes apply instantly during gameplay” não vale para edição manual externa de `config.json`: a configuração é lida na entrada do mod. Alterações feitas pelo GMCM ou pelo atalho afetam a configuração ativa; edição externa deve ser carregada ao iniciar o mod novamente.
- Informações ausentes: a tecla padrão é `O` e o mod inicia ativo por padrão (`ModConfig.cs`). A descrição já documenta Stardew Valley 1.6.14+ e SMAPI 4.2.0+, conforme a Spec 006.
- O texto de instalação e a indicação de GMCM opcional não apresentam divergência identificada.

**Changelog (`AutoWater/CHANGELOG.md`)**

- As notas em português 1.4.2–1.4.5 são compatíveis com os comportamentos e mudanças identificáveis no histórico. A nota 1.4.5 corresponde à inclusão de interiores, deduplicação por referência e isolamento de falhas.
- Não há seções inglesas para Nexus no arquivo. As notas históricas verificáveis em português podem ser traduzidas sem inventar eventos, caso se decida preencher essa lacuna.
- A expressão “at any time” em 1.4.2 é ampla demais diante das restrições atuais do atalho e deve ser qualificada se a nota for mantida como texto de release.
- A nota histórica que limita o registro detalhado até 1.4.5 e explica a ausência de notas verificáveis para 1.4.6–1.4.8 deve ser preservada. A Spec 006 também confirma que a existência do pacote 1.4.7 não fornece evidência suficiente para reconstruir notas dessas versões.

### ConfigureMachineSpeed

**Descrição (`ConfigureMachineSpeed/DESCRIPTION.md`)**

- As regras de IDs qualificados, migração de nomes legados, normalização de tempo, limite pelo tempo original, exclusões, Casks, configuração em memória e atualização do GMCM são compatíveis com o código atual consultado.
- Contradição na classificação de máquinas: `Dehydrator` aparece em “Tested and Supported Machines”, mas o código atual o inclui em `DayUpdateMachines` e o exclui da configuração acelerada. A lista de máquinas dependentes de DayUpdate não o menciona. Corrigir a classificação/documentação, sem alterar a lógica.
- A descrição lista “Incubator”, “Ostrich Incubator” e “Slime Incubator” como dependentes de DayUpdate; o código os mantém excluídos da configuração acelerada. Essa parte está coerente.
- A descrição explica que Worm Bins e Bait Makers recebem o tempo após a coleta. Isso corresponde às exceções explícitas do código para máquinas cujo próximo ciclo começa ao coletar o produto.
- Informação ausente: o tempo padrão criado para cada máquina é 100 minutos (`MachineConfig.Time`). O GMCM limita a entrada exibida a 10–200 minutos, embora a normalização do arquivo de configuração tenha limites próprios. Avaliar se esses detalhes são úteis na documentação voltada ao usuário.
- O texto de compatibilidade declara SMAPI 4.x, enquanto o manifesto define mínimo 4.2.0. Não é uma contradição estrita, mas a descrição pode ser mais precisa usando “SMAPI 4.2.0 ou posterior”.
- A lista “Tested and Supported Machines” deve ser tratada com cuidado: a configuração é descoberta dinamicamente a partir de `Data/Machines`, mas isso por si só não comprova teste manual de cada máquina listada.

**Changelog (`ConfigureMachineSpeed/CHANGELOG.md`)**

- As notas inglesas Nexus existentes para 2.1.4–2.1.6 e 2.1.9 acompanham as alterações registradas nas respectivas seções em português. Não foi identificada contradição funcional clara.
- A nota 2.1.9 em inglês é um resumo mais curto que a seção portuguesa, não uma tradução integral; não há necessidade de duplicar detalhes internos de testes na descrição do Nexus.
- Preservar o histórico consolidado em 2.1.9 e não reabrir versões anteriores sem evidência.

### README raiz e instruções de desenvolvimento

- Os comandos documentados para executar a suíte .NET, verificar cobertura e executar testes Python correspondem aos arquivos e ao workflow atuais.
- A descrição dos workflows `tests.yml` e `validate.yml`, incluindo a geração/validação do resumo de traduções e a validação de versões, está alinhada com os arquivos atuais.
- As instruções do VersionUpdater correspondem ao projeto e aos exemplos de uso presentes no README; não foi identificada divergência funcional.
- O README repete a instrução de execução dos testes .NET em duas seções (“Development and validation” e “Tests”). É redundância editorial, não erro de execução.
- Há um bloco HTML comentado com instruções operacionais antigas e itens de backlog de ConfigureMachineSpeed, inclusive referência a uma atualização v2.2.x e validação pendente. Esse conteúdo não é instrução ativa, mas está obsoleto e pode ser removido ou atualizado na revisão do README.
- O bloco entre `TRANSLATIONS:START` e `TRANSLATIONS:END` é gerenciado automaticamente. Deve permanecer byte a byte intacto em qualquer edição manual.

### Resumo dos ajustes candidatos para as próximas etapas

1. AddMoney: acrescentar tecla padrão e restrições de ativação do atalho; avaliar seção Nexus em inglês para 1.3.4.
2. AutoWater: corrigir momento e alvos da rega, restringir a promessa sobre o atalho, explicar quando mudanças de configuração entram em vigor e documentar os padrões; acrescentar notas inglesas apenas a partir do histórico verificável.
3. ConfigureMachineSpeed: corrigir a classificação do Dehydrator, alinhar o requisito de SMAPI ao manifesto e decidir se o padrão/limite GMCM e o rótulo “Tested and Supported” precisam de maior precisão; manter o restante da descrição técnica.
4. README: remover a redundância dos comandos de teste e limpar o bloco comentado de backlog, preservando integralmente o bloco gerenciado de traduções.

Nenhum dos arquivos públicos descritos acima foi editado nesta etapa. Os achados são diagnósticos para orientar as etapas seguintes; qualquer ponto que dependa de validação manual ou confirmação externa deve continuar identificado como tal.
