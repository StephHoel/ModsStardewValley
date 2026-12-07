# 006 - AutoWater: auditoria de compatibilidade e metadados

**Prioridade:** P2  
**Área:** AutoWater  
**Situação:** Concluída  
**Escopo:** auditoria técnica e documentação; sem alterações na lógica funcional do mod.

## Contexto

A divergência inicialmente identificada entre o requisito mínimo de SMAPI no Nexus e no manifesto foi corrigida manualmente pelo mantenedor. Nesta revisão, os seguintes valores foram considerados confirmados:

- `AutoWater/manifest.json` declara `MinimumApiVersion: 4.2.0`.
- O requisito mínimo de SMAPI na página do Nexus foi ajustado para `4.2.0`, conforme confirmação do mantenedor.
- A versão publicada no Nexus é `1.4.8`, também conforme confirmação do mantenedor.
- `AutoWater/AutoWater.csproj` declara `1.4.8`.

## Auditoria técnica de compatibilidade

### SMAPI 4.2.0

O código de `AutoWater/Config/GMCM.cs` consulta a integração opcional com o Generic Mod Config Menu por meio de `helper.ModRegistry.GetApi<IGenericModConfigMenuApi>(...)` e encerra o registro quando a API retorna `null`.

As notas oficiais do SMAPI 4.2.0 registram uma correção para uma exceção que podia ocorrer quando `ModRegistry.GetApi<T>` não conseguia criar o proxy da API solicitada. A partir dessa correção, o método registra o erro e retorna `null`, permitindo que a integração opcional siga o fluxo de ausência de GMCM previsto pelo AutoWater.

Fonte: [SMAPI 4.2.0 release notes](https://github.com/Pathoschild/SMAPI/blob/develop/docs/release-notes.md#420).

Essa evidência justifica manter `MinimumApiVersion: 4.2.0` como requisito mínimo de compatibilidade para o comportamento atual da integração opcional. Ela não significa que o AutoWater utilize uma API introduzida exclusivamente no SMAPI 4.2.0; o motivo é a correção do tratamento de falha de `GetApi<T>`.

### Stardew Valley 1.6.14 ou posterior

As notas oficiais do SMAPI 4.2.0 declaram suporte a Stardew Valley 1.6.14 ou posterior. Como o AutoWater exige SMAPI 4.2.0 ou posterior, a documentação de instalação deve declarar Stardew Valley 1.6.14 ou posterior, sem prometer compatibilidade com versões anteriores.

O helper compartilhado `Utils/Locations.cs` também utiliza `GameLocation.GetInstancedBuildingInteriors()`, documentado no próprio código como parte da API pública de Stardew Valley 1.6.

## Fontes de verdade verificadas

| Fonte | Valor | Resultado |
| --- | --- | --- |
| `AutoWater/manifest.json` | `MinimumApiVersion: 4.2.0` | Mantido |
| Página do Nexus Mods | SMAPI `4.2.0` ou posterior | Confirmado pelo mantenedor; nenhuma edição externa nesta tarefa |
| `AutoWater/AutoWater.csproj` | Versão `1.4.8` | Mantida |
| Publicação no Nexus Mods | Versão `1.4.8` | Confirmada pelo mantenedor |

Não houve necessidade de alterar o manifesto, o projeto, dependências ou arquivos de build.

## Auditoria do histórico de versões

O histórico do repositório permite confirmar notas detalhadas até a versão 1.4.5. Foi localizado um commit que adiciona o arquivo de distribuição `_releases/AutoWater 1.4.7.zip`, mas esse commit não contém alterações de código ou notas que permitam reconstruir o conteúdo funcional da versão.

Não foram encontradas evidências suficientes para descrever alterações específicas das versões 1.4.6, 1.4.7 ou 1.4.8. Por isso, o changelog não inventa entradas para essas versões. Foi incluída uma nota histórica explícita sobre a limitação da informação disponível.

## Documentação atualizada

- `AutoWater/DESCRIPTION.md` agora declara Stardew Valley 1.6.14 ou posterior e SMAPI 4.2.0 ou posterior.
- A descrição identifica GMCM como opcional e mantém a configuração manual como alternativa.
- `AutoWater/CHANGELOG.md` preserva as alterações verificáveis até 1.4.5 e explica por que não há notas reconstruídas para 1.4.6–1.4.8.

## Validação e limitações

- [x] Auditoria do uso de `ModRegistry.GetApi<T>` no fluxo de integração com GMCM.
- [x] Consulta às notas oficiais do SMAPI 4.2.0 para fundamentar o requisito mínimo.
- [x] Confirmação da faixa de Stardew Valley suportada pelo SMAPI 4.2.0.
- [x] Conferência de consistência entre manifesto, versão do projeto e valores do Nexus informados pelo mantenedor.
- [x] Revisão do histórico Git disponível para evitar notas de versão inventadas.
- [x] Atualização da descrição de instalação e do changelog.
- [x] Nenhuma alteração em lógica funcional, dependências, versão do projeto ou arquivos de build.

Esta entrega altera somente documentação. Não foram executados build, testes automatizados ou validação dentro do jogo, pois nenhum código ou arquivo de build foi modificado. Os valores do Nexus foram tratados como confirmação do mantenedor, não como uma verificação independente da página externa.

## Critérios de aceitação

- [x] O requisito mínimo de SMAPI 4.2.0 está justificado por uma correção documentada que afeta o tratamento da integração opcional com GMCM.
- [x] A compatibilidade documentada de Stardew Valley está limitada a 1.6.14 ou posterior, conforme os requisitos oficiais do SMAPI 4.2.0.
- [x] O manifesto e os metadados do Nexus permanecem alinhados em SMAPI 4.2.0 ou posterior.
- [x] A versão publicada no Nexus e a versão do projeto permanecem alinhadas em 1.4.8, conforme confirmação do mantenedor.
- [x] A documentação de instalação comunica os requisitos confirmados e identifica GMCM como opcional.
- [x] O changelog não contém alterações ou notas de versões sem evidência.
- [x] A lógica funcional do AutoWater permanece inalterada.

**Conclusão:** Spec 006 concluída. A auditoria técnica e a documentação foram atualizadas; nenhuma alteração de código ou ação externa no Nexus foi necessária.
