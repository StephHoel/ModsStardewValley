# 003 - AutoWater: tecla de alternância

**Prioridade:** P1  
**Área:** AutoWater  
**Situação:** Concluída e validada manualmente no jogo

## Contexto

O GMCM disponibilizava uma tecla de atalho (relatada como `O` por padrão) cuja descrição prometia alternar a ativação do AutoWater. A análise estática inicial não identificou um manipulador de entrada que alterasse `IsActive`; a implementação foi corrigida para processar a tecla configurada e manter o estado sincronizado.

## Requisitos

- Verificar se a tecla configurada realmente ativa e desativa o AutoWater.
- Caso o comportamento não exista, implementar o manipulador ou corrigir a configuração e sua descrição para não prometer uma funcionalidade indisponível.
- Respeitar teclas personalizadas e não processar a entrada enquanto o jogador estiver digitando em um campo de texto.
- Exibir feedback quando apropriado e evitar alternâncias repetidas causadas pela repetição automática da tecla.

## Critérios de aceitação

- [x] A tecla padrão e as teclas personalizadas funcionam.
- [x] Digitar no chat, em menus ou em campos de texto não alterna o recurso acidentalmente.
- [x] O estado em execução e o estado exibido na configuração permanecem sincronizados.
- [x] O estado configurado é persistido e restaurado ao iniciar o mod.

## Implementação

- [x] A tecla configurada é processada somente quando o mundo está pronto, o jogador é o host, não há evento ativo, menu, chat ou campo de texto com foco.
- [x] O manipulador usa o evento `ButtonPressed`, que representa a pressão da tecla; não foi adicionado rastreamento paralelo de pressionamento/liberação.
- [x] A mesma instância de configuração é usada pelo mod e pelo GMCM.
- [x] O estado é persistido e uma mensagem localizada é exibida ao alternar.
- [x] As regras de elegibilidade da entrada foram isoladas em uma classe sem dependências do jogo e cobertas por testes unitários.
- [x] O workflow de testes verifica as regras de alternância e a paridade das chaves de todos os arquivos i18n.

## Validação automatizada

O workflow `Testes do AutoWater` executa os testes unitários e verifica que todos os idiomas possuem as mesmas chaves de tradução do arquivo padrão. Os testes unitários cobrem:

- Tecla diferente da configurada.
- Mundo indisponível e jogador que não é o host.
- Evento, menu, chat ou campo de texto ativo.
- Alternância nos dois sentidos quando a entrada é permitida.

A compilação do mod completo não está incluída no CI. O projeto `Utils` referencia `Stardew Valley.dll` e `StardewModdingAPI.dll` por um caminho fixo de instalação Windows. O runner hospedado do GitHub não possui os binários do jogo; a configuração de build do SMAPI também precisa de uma instalação local do Stardew Valley. Para habilitar essa etapa de forma confiável, será necessário disponibilizar uma instalação do jogo em um runner próprio ou definir um mecanismo autorizado de provisionamento dos binários e corrigir as referências de `Utils.csproj` para usar `$(GamePath)`. Essa melhoria é de infraestrutura e não impediu a validação funcional desta spec.

## Validação manual no jogo

Todos os cenários abaixo foram executados e aprovados manualmente no Stardew Valley.

- [x] Com a configuração padrão, pressionar `O` alterna de ativo para inativo e vice-versa.
- [x] Alterar a tecla no GMCM e confirmar que a nova tecla alterna o estado, enquanto a tecla anterior deixa de fazê-lo.
- [x] Manter a tecla pressionada e confirmar que não ocorrem alternâncias repetidas indesejadas.
- [x] Digitar no chat e em campos de texto e confirmar que a tecla não alterna o recurso.
- [x] Abrir menus e participar de um evento e confirmar que a tecla não alterna o recurso.
- [x] Entrar como cliente em uma sessão multiplayer e confirmar que o cliente não altera o estado.
- [x] Alternar o estado, fechar o jogo, reabri-lo e confirmar que a configuração persistiu.
- [x] Abrir o GMCM após alternar e confirmar que a opção reflete o estado atual; testar também o reset e a persistência dos valores padrão.
- [x] Confirmar que, com o mod ativo, a rega automática ocorre no início do dia e, desativado, não ocorre.

## Resultado

Implementação, validação automatizada e validação manual concluídas. A spec pode ser considerada encerrada. A melhoria de portabilidade do build permanece uma questão separada de infraestrutura, acompanhada pela Spec 012.
