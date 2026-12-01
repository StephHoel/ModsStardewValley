# 003 - AutoWater: tecla de alternância

**Prioridade:** P1  
**Área:** AutoWater  
**Situação:** Implementação automatizada concluída; validação manual pendente

## Contexto

O GMCM disponibiliza uma tecla de atalho (relatada como `O` por padrão) cuja descrição promete alternar a ativação do AutoWater. A análise estática inicial não identificou um manipulador de entrada que alterasse `IsActive`; a implementação foi corrigida para processar a tecla configurada e manter o estado sincronizado.

## Requisitos

- Verificar se a tecla configurada realmente ativa e desativa o AutoWater.
- Caso o comportamento não exista, implementar o manipulador ou corrigir a configuração e sua descrição para não prometer uma funcionalidade indisponível.
- Respeitar teclas personalizadas e não processar a entrada enquanto o jogador estiver digitando em um campo de texto.
- Exibir feedback quando apropriado e evitar alternâncias repetidas causadas pela repetição automática da tecla.

## Critérios de aceitação

- A tecla padrão e as teclas personalizadas funcionam.
- Digitar no chat, em menus ou em campos de texto não alterna o recurso acidentalmente.
- O estado em execução e o estado exibido na configuração permanecem sincronizados.
- O estado configurado é persistido e restaurado ao iniciar o mod.

## Implementação

### Concluído

- A tecla configurada é processada somente quando o mundo está pronto, o jogador é o host, não há evento ativo, menu, chat ou campo de texto com foco.
- O manipulador usa o evento `ButtonPressed`, que representa a pressão da tecla; não foi adicionado rastreamento paralelo de pressionamento/liberação.
- A mesma instância de configuração é usada pelo mod e pelo GMCM.
- O estado é persistido e uma mensagem localizada é exibida ao alternar.
- As regras de elegibilidade da entrada foram isoladas em uma classe sem dependências do jogo e cobertas por testes unitários.
- O workflow de testes verifica as regras de alternância e a paridade das chaves de todos os arquivos i18n.

### Validação automatizada

O workflow `Testes do AutoWater` executa os testes unitários e verifica que todos os idiomas possuem as mesmas chaves de tradução do arquivo padrão. Os testes unitários cobrem:

- Tecla diferente da configurada.
- Mundo indisponível e jogador que não é o host.
- Evento, menu, chat ou campo de texto ativo.
- Alternância nos dois sentidos quando a entrada é permitida.

Essas verificações não substituem os testes dentro do jogo. Em particular, o comportamento real do evento de entrada, a persistência após reinicialização e a interação com o GMCM/SMAPI precisam ser observados em execução.

A compilação do mod completo ainda não foi incluída no CI. O projeto `Utils` referencia `Stardew Valley.dll` e `StardewModdingAPI.dll` por um caminho fixo de instalação Windows. O runner hospedado do GitHub não possui os binários do jogo; a configuração de build do SMAPI também precisa de uma instalação local do Stardew Valley. Para habilitar essa etapa de forma confiável, será necessário disponibilizar uma instalação do jogo em um runner próprio ou definir um mecanismo autorizado de provisionamento dos binários e corrigir as referências de `Utils.csproj` para usar `$(GamePath)`. Essa melhoria é de infraestrutura e não deve ser confundida com a validação funcional desta spec.

## Plano de conclusão

A implementação automatizada está concluída. Não há mudança funcional adicional justificada pela análise atual. O próximo passo é executar a matriz manual abaixo em uma instalação real do Stardew Valley, registrar o resultado de cada cenário e corrigir somente os casos que falharem. Para cada falha, adicionar um teste de regressão automatizado sempre que a regra puder ser isolada sem dependências do jogo.

### Validação manual pendente no jogo

- [ ] Com a configuração padrão, pressionar `O` alterna de ativo para inativo e vice-versa.
- [ ] Alterar a tecla no GMCM e confirmar que a nova tecla alterna o estado, enquanto a tecla anterior deixa de fazê-lo.
- [ ] Manter a tecla pressionada e confirmar que não ocorrem alternâncias repetidas indesejadas.
- [ ] Digitar no chat e em campos de texto e confirmar que a tecla não alterna o recurso.
- [ ] Abrir menus e participar de um evento e confirmar que a tecla não alterna o recurso.
- [ ] Entrar como cliente em uma sessão multiplayer e confirmar que o cliente não altera o estado.
- [ ] Alternar o estado, fechar o jogo, reabri-lo e confirmar que a configuração persistiu.
- [ ] Abrir o GMCM após alternar e confirmar que a opção reflete o estado atual; testar também o reset e a persistência dos valores padrão.
- [ ] Confirmar que, com o mod ativo, a rega automática ocorre no início do dia e, desativado, não ocorre.

### Critério para encerrar a spec

A spec só poderá ser movida para `docs/specs/done/` quando todos os cenários manuais acima forem executados e aprovados. Se algum cenário falhar, registrar o comportamento observado, corrigir a implementação e os testes pertinentes, e repetir a validação afetada. Não marcar cenários como aprovados sem execução real no jogo.
