# 005 - AutoWater: cobertura de localidades

**Prioridade:** P1  
**Área:** AutoWater

## Contexto

O AutoWater percorria apenas `Game1.locations`, deixando de considerar interiores de construções que não estivessem diretamente nessa coleção. A rotina compartilhada `Utils.Locations.GetLocations()` já reúne as localidades do mundo e os interiores de construções disponíveis.

## Decisões de implementação

- Utilizar `Utils.Locations.GetLocations()` como fonte de localidades, preservando o mecanismo compartilhado do repositório.
- Considerar os interiores de construções cujo valor de `indoors` esteja disponível.
- Deduplicar por identidade da instância, não pelo nome. Duas instâncias diferentes podem ter o mesmo nome e ambas devem ser processadas.
- Ignorar referências nulas durante a seleção.
- Isolar falhas de rega de vasos e de solo arado. Uma falha em uma dessas operações não impede a tentativa da outra operação nem interrompe o processamento das demais localidades.
- Manter a rega do pote do animal em sua rotina específica.
- Não armazenar a lista de localidades em cache, pois construções e localidades podem mudar durante a sessão.

## Cobertura e exclusões

| Tipo de localidade | Origem | Comportamento esperado |
| --- | --- | --- |
| Fazenda e localidades carregadas pelo jogo | `Game1.locations` | Processar vasos e solo arado |
| Estufa | Coleção de localidades do jogo ou interior de construção, conforme a instalação | Processar quando enumerada pelo helper |
| Celeiros, galpões e outras construções | Interiores disponíveis em `Utils.Locations.GetLocations()` | Processar uma vez por instância |
| Fazenda ou mapa personalizado registrado em `Game1.locations` | Coleção de localidades do jogo | Processar |
| Interior personalizado exposto pela coleção de construções | `Utils.Locations.GetLocations()` | Processar uma vez por instância |
| Interior sem instância disponível (`indoors.Value == null`) | Não é retornado pelo helper | Ignorar |
| Interior que não é exposto por `Utils.Locations.GetLocations()` | Fora da enumeração suportada | Não processar |
| Referência nula | Qualquer origem | Ignorar |
| Localidade cuja operação de rega lança exceção | Localidade enumerada | Registrar aviso e continuar com as outras operações/localidades |

A cobertura de mapas personalizados depende de eles serem registrados em `Game1.locations` ou de seus interiores serem expostos pelo helper compartilhado. A implementação não tenta descobrir recursivamente localidades que não estejam nessas fontes.

## Validação automatizada

O projeto `tests/AutoWater.Tests` cobre a seleção de localidades:

- A mesma referência repetida é retornada uma única vez.
- Instâncias diferentes com o mesmo nome são preservadas.
- Referências nulas são ignoradas.
- Uma coleção nula resulta em sequência vazia.

Esses testes validam a regra de seleção, mas não substituem a execução do Stardew Valley nem comprovam a disponibilidade de cada tipo de interior em runtime.

## Cenários de validação manual

1. Iniciar um dia com o AutoWater ativo e verificar o solo arado da fazenda.
2. Verificar vasos internos na fazenda e em outros mapas carregados.
3. Verificar a estufa com vasos e plantações em solo arado.
4. Verificar interiores de celeiros e galpões com vasos e solo arado.
5. Verificar interiores de construções personalizadas compatíveis.
6. Verificar uma fazenda ou mapa personalizado registrado pelo jogo/mod.
7. Confirmar que uma localidade acessível por mais de uma coleção não recebe processamento duplicado.
8. Confirmar que uma construção sem interior disponível não interrompe a rega das demais localidades.
9. Confirmar que uma falha em vasos não impede a tentativa de regar o solo arado da mesma localidade.
10. Comparar o tempo de execução em uma fazenda pequena e em uma fazenda com várias construções, observando logs e possíveis pausas.
11. Desativar o AutoWater e confirmar que a rotina diária não altera vasos, solo arado nem o pote do animal.
12. Confirmar separadamente que o pote do animal continua sendo regado quando o mod está ativo.

## Situação

**Implementação e validação manual concluídas.**

A especificação foi validada dentro do Stardew Valley e está concluída.
