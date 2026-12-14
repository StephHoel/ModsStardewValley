# 014 - Todos os mods: automação de qualidade e testes de regressão

**Prioridade:** P1  
**Área:** Transversal  
**Situação:** Concluída e validada na PR #32

## Contexto

A solução não possuía uma suíte consolidada de testes automatizados. Como integrações com Stardew Valley, SMAPI, Harmony e GMCM dependem do runtime do jogo, os limites entre testes automatizados e verificações manuais precisam ser explícitos.

## Requisitos

- [x] Introduzir um projeto de testes para lógica pura: validação de configurações, cálculos de tempo, mapeamento de IDs e comparação de traduções.
- [x] Criar dublês restritos para dependências do jogo quando isso melhorar a testabilidade, sem replicar desnecessariamente APIs externas.
- [x] Compilar manualmente os três mods com as assemblies reais do jogo/SMAPI em ambiente local.
- [x] Validar o carregamento dos mods e patches Harmony em runtime.
- [x] Transformar relatos históricos conhecidos, incluindo cobertura de galpões/interiores e processamento duplicado, em cenários de regressão sem tratar relatos não verificados como defeitos confirmados.
- [x] Documentar quais comportamentos exigem verificação manual dentro do jogo.

## Critérios de aceitação

- [x] A lógica determinística central possui testes automatizados e reproduzíveis.
- [x] Os testes são executados no CI e suas falhas impedem a validação.
- [x] Há instruções de testes manuais para todos os comportamentos que não podem ser cobertos de forma confiável por testes unitários.
- [x] Os três mods são compilados manualmente com as assemblies reais e a integração SMAPI/Harmony é validada em runtime.

## Implementação

### Suíte automatizada

A suíte consolidada está em `tests/ModsStardewValley.Tests.csproj`, com alvo .NET 6, pacotes gerenciados por `Directory.Packages.props` e coleta de cobertura via `coverlet.collector`. O arquivo `tests/coverlet.runsettings` configura o formato Cobertura e `IncludeTestAssembly=true`, permitindo medir também os arquivos de lógica vinculados ao assembly de testes. Os testes ficam organizados em subpastas por área:

- **AddMoney:** carregamento de configuração válida/inválida, recuperação de defaults, cálculo seguro, limites de saldo, processamento e guards do evento.
- **AutoWater:** tabela de bloqueios do atalho, inversão de estado, seleção por identidade de instância, entradas nulas, enumeração lazy e reenumeração.
- **ConfigureMachineSpeed:** limites e arredondamento de tempo com testes de propriedades, classificação de máquinas especiais, máquinas por DayUpdate/incubadoras, ciclos de coleta, progressão de qualidade de Casks, isolamento do estado de interação, resolução de configurações por ID qualificado/fallback legado e normalização/migração de configurações de máquinas.
- **Utils:** enumeração de localidades e interiores, preservação da identidade das instâncias, deduplicação e avaliação preguiçosa.
- **TranslationSummary:** descoberta de mods, renomeação por UniqueID, exclusão de pastas arquivadas, status completo/incompleto/ausente, detecção de TODO, JSON inválido, comparação case-insensitive, coleta de avisos e geração de Markdown.
- **VersionUpdater:** cálculo SemVer, validação de entradas, overflow, descoberta e ordenação de projetos, validação XML/DTD, escrita isolada do campo de versão e preservação do manifesto; CLI interativa e por argumentos, aliases, confirmação, cancelamento e erros de uso.
- **Validador de traduções:** testes Python para igualdade de chaves, chaves ausentes/adicionais, JSON inválido, chaves duplicadas, raiz JSON inválida, ausência do arquivo de referência e seleção de mod não suportado.

Os arquivos de domínio são vinculados diretamente ao projeto de testes quando isso permite testar a lógica sem carregar as assemblies do jogo. Os testes de `Utils/Locations` usam dublês mínimos de `GameLocation` e `Game1`; eles não pretendem simular o runtime completo.

### CI

- `.github/workflows/tests.yml` executa a suíte consolidada .NET para alterações relevantes em projetos, testes e dependências, coletando cobertura de linhas e branches com Coverlet, incluindo os arquivos de lógica vinculados ao projeto de testes por meio de `tests/coverlet.runsettings`, aplicando limites mínimos de 99% para linhas e branches com `scripts/check_coverage.py` e publicando o relatório Cobertura como artefato `dotnet-coverage`.
- O mesmo workflow executa os testes unitários Python do validador e a validação de paridade de chaves em jobs independentes por mod.
- A validação geral do repositório permanece em `.github/workflows/validate.yml`, sem repetir a suíte de testes.

A validação de traduções compara cada arquivo JSON com o respectivo `i18n/default.json`. JSON inválido, raiz que não seja objeto, chaves duplicadas, chaves ausentes ou chaves adicionais fazem o job falhar. Os testes unitários do script cobrem também os cenários negativos, sem depender dos arquivos reais dos mods.

### Cenários de regressão

Os testes cobrem regras determinísticas relacionadas a saldo, tempos, classificação de máquinas, estado independente de Casks, deduplicação de localidades e descoberta de interiores. Os relatos históricos de travamentos momentâneos não são tratados como defeitos confirmados: os testes verificam propriedades observáveis, como enumeração preguiçosa e ausência de processamento repetido da mesma instância.

### Plano de implementação executado na PR #32

A implementação foi dividida em etapas funcionais, mantendo um commit por etapa:

| Etapa | Entrega | Commit |
| --- | --- | --- |
| 1 | Ampliação da cobertura do scanner e dos relatórios do TranslationSummary | `a33888d` |
| 2 | Cobertura de validação, descoberta e casos extremos do VersionUpdater | `9a554d3` |
| 3 | Expansão dos testes de regressão dos mods e do validador Python, com publicação da cobertura .NET | `24209dd` |
| 4 | Remoção do job de compilação dos mods no GitHub Actions | `8059fbb` |
| 5 | Atualização dos guias de desenvolvimento, testes e validação manual | `5366c7a` |
| 6 | Correção dos filtros de caminhos do workflow de testes | `4633022` |
| 7 | Atualização documental, registro da validação de coexistência e correção das instruções de compilação local | `928fb62` |

A compilação dos mods foi deliberadamente mantida fora do CI. O workflow automatizado valida testes e traduções; a compilação com as assemblies reais de Stardew Valley/SMAPI e a inspeção do carregamento em runtime são atividades locais. `Utils/Utils.csproj` mantém referências absolutas para o caminho padrão de instalação do jogo e **não deve ser alterado**: a parametrização dessas referências compromete a execução do jogo no ambiente local.

### Resultado da validação automatizada

Na execução do workflow associada ao commit `5366c7a` (run [47378252647](https://github.com/StephHoel/ModsStardewValley/actions/runs/47378252647)), todos os jobs terminaram com sucesso:

- Suíte consolidada .NET 6.
- Testes unitários Python do validador de traduções.
- Paridade de chaves de tradução do AddMoney.
- Paridade de chaves de tradução do AutoWater.
- Paridade de chaves de tradução do ConfigureMachineSpeed.

O relatório de cobertura foi publicado no artefato `dotnet-coverage`. A validação geral do repositório também foi aprovada na execução [47378252708](https://github.com/StephHoel/ModsStardewValley/actions/runs/47378252708).

Esses resultados confirmam a etapa automatizada. A compilação local e os testes de integração dentro do jogo também foram executados com sucesso, conforme o registro de validação abaixo.

### Ampliação de cobertura e limite automatizado

Após a implementação inicial, a suíte foi ampliada com testes de fronteira para o AddMoney, persistência de versões e fluxos interativos da CLI do VersionUpdater, renderização e caminhos alternativos do TranslationSummary, além da normalização de configurações do ConfigureMachineSpeed. A coleta passou a incluir explicitamente o código de produção vinculado ao assembly de testes, sem contar os próprios arquivos de teste ou código NuGet gerado.

As principais etapas complementares foram registradas em commits funcionais:

| Área | Entregas principais | Commits |
| --- | --- | --- |
| AddMoney | Guards de eventos, recuperação de configuração e normalização | `e531bd6`, `dd84235` |
| VersionUpdater | Persistência segura, CLI interativa/argumentos, aliases, validação e localização da raiz | `4b47434`, `726f0a5`, `fc970d1`, `fd1e5db` |
| TranslationSummary | Caminhos alternativos do scanner e Markdown, metadados opcionais e entradas desconhecidas | `4b47434`, `fd1e5db`, `bdcec99` |
| ConfigureMachineSpeed | Normalização, migração de nomes legados, IDs não resolvidos, duplicidade e metadados | `1936af5`, `a00cd20`, `04548fe` |
| Coleta e proteção de cobertura | Instrumentação do assembly de testes, relatório Cobertura e gate de 99%/99% | `726f0a5`, `2d929aa`, `15c442a`, `489bdd4` |

### Resultado final da cobertura automatizada

Na execução final associada ao commit `489bdd4`, a suíte .NET concluiu com **265 testes aprovados, 0 falhas e 0 ignorados**. O relatório Cobertura registrou:

| Métrica | Resultado | Total |
| --- | ---: | ---: |
| Cobertura de linhas | **100,00%** | 628 / 628 |
| Cobertura de branches | **100,00%** | 358 / 358 |

O gate de cobertura também passou, mantendo os limites mínimos de 99% para ambas as métricas. Os testes Python do validador e do gate totalizaram **19 testes aprovados**. Os três validadores de tradução e a validação geral do repositório também terminaram com sucesso.

- Workflow de testes: [execução 47703641626](https://github.com/StephHoel/ModsStardewValley/actions/runs/47703641626)
- Validação geral: [execução 47703641525](https://github.com/StephHoel/ModsStardewValley/actions/runs/47703641525)

**Escopo da métrica:** os 100% representam todo o código de produção instrumentado pela suíte determinística, incluindo as classes de lógica vinculadas e os projetos de VersionUpdater. Não significam 100% de cobertura de todos os arquivos do repositório nem substituem testes de integração com Stardew Valley/SMAPI. Classes cujo comportamento depende do runtime real do jogo permanecem sujeitas à compilação local e à validação manual descrita nesta spec.

## Validação local e compatibilidade entre os mods

A compilação local dos três projetos foi executada com sucesso utilizando as assemblies reais de Stardew Valley e SMAPI. Os testes locais de integração e comportamento também foram concluídos com sucesso.

AddMoney, AutoWater e ConfigureMachineSpeed foram instalados e testados em conjunto. Os três funcionaram normalmente, sem interferência entre si. O carregamento dos mods e a integração dependente do runtime foram considerados validados no ambiente local utilizado.

As versões exatas de Stardew Valley, SMAPI e .NET não foram informadas e, portanto, não são presumidas nem registradas. A validação foi realizada localmente e não foi transferida para o GitHub Actions.

## Restrições preservadas

- A compilação dos mods permanece fora dos workflows do GitHub Actions. Os builds com as assemblies reais de Stardew Valley/SMAPI são executados localmente.
- `Utils/Utils.csproj` mantém referências absolutas para as assemblies no caminho padrão de instalação do Steam. **Esse arquivo não foi alterado e não deve ser parametrizado**, pois alterações podem impedir a execução do jogo local. O guia em [tests/README.md](../../../tests/README.md#compilacao-manual-com-as-dependencias-do-jogo) documenta essa restrição.
- A validação automatizada de paridade de chaves não substitui revisão de qualidade semântica ou linguística das traduções.

## Validação local

Execute a partir da raiz do repositório:

```bash
dotnet test tests/ModsStardewValley.Tests.csproj --configuration Release --settings tests/coverlet.runsettings --collect:"XPlat Code Coverage"
python -m unittest discover -s tests/python -v
python scripts/validate-translations.py AddMoney
python scripts/validate-translations.py AutoWater
python scripts/validate-translations.py ConfigureMachineSpeed
```

A execução local da compilação e dos testes de integração foi concluída com sucesso. A spec está concluída e arquivada em `docs/specs/done/`.
