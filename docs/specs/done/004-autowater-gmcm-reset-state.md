# 004 - AutoWater: estado após redefinição no GMCM

**Prioridade:** P1  
**Área:** AutoWater

## Contexto

A redefinição das configurações pelo GMCM pode substituir a instância do objeto de configuração. Callbacks que capturam uma instância anterior deixam de representar o estado usado pelo mod. A implementação também continha uma segunda alternância após a primeira, fazendo a tecla reverter imediatamente o estado recém-gravado.

## Decisão de implementação

- Manter uma única referência mutável à configuração atual em `ModEntry`.
- Injetar no GMCM funções para obter e substituir a configuração atual, em vez de capturar uma instância específica.
- Fazer todos os getters, setters, reset e save consultarem a referência atual.
- No reset, criar uma nova configuração com os padrões documentados, substituir a referência central e persistir essa mesma instância.
- No save, gravar a configuração obtida no momento do salvamento.
- Manter os eventos de entrada e início do dia registrados uma única vez em `Entry`.
- Processar a tecla configurada uma única vez por evento e persistir o novo estado.

## Requisitos

- Garantir que todos os callbacks do GMCM leiam e alterem o objeto de configuração atual.
- Persistir os valores redefinidos pelo fluxo normal de gravação da configuração.
- Evitar referências obsoletas e inscrições duplicadas em eventos.
- Garantir que a tecla alterne o estado uma única vez e que a rotina diária consulte o mesmo estado.

## Critérios de aceitação

- A redefinição restaura os valores padrão documentados tanto na interface quanto durante a execução.
- Salvar e reiniciar o jogo preserva os valores redefinidos.
- Alterações feitas depois da redefinição continuam afetando o comportamento do mod.
- Uma única pressão da tecla configurada alterna o estado uma única vez.

## Cenários de validação manual

1. Abrir o GMCM e alterar a tecla e o estado ativo.
2. Salvar, fechar e reabrir o GMCM; confirmar que os valores permanecem.
3. Redefinir as opções; confirmar tecla padrão `O` e estado ativo `true`.
4. Salvar e reiniciar o jogo; confirmar que os padrões redefinidos foram persistidos.
5. Alterar novamente as opções depois do reset e confirmar que os novos valores são usados.
6. Pressionar a tecla configurada uma vez; confirmar uma única mudança de estado, uma única mensagem HUD e persistência no arquivo.
7. Confirmar que menus, chat, campos de texto, eventos e personagens que não sejam o jogador principal continuam bloqueando a alternância conforme as regras existentes.

## Resultado da validação

**Concluída e aprovada manualmente no Stardew Valley.**

Todos os cenários de validação manual foram executados e aprovados. A implementação e a documentação da especificação foram concluídas na PR 26.
