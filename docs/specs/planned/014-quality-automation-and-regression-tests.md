# 014 - Todos os mods: automação de qualidade e testes de regressão

**Prioridade:** P1  
**Área:** Transversal  
**Situação:** Em andamento na PR #32

## Contexto

A solução não possuía uma suíte consolidada de testes automatizados. Como integrações com Stardew Valley, SMAPI, Harmony e GMCM dependem do runtime do jogo, os limites entre testes automatizados e verificações manuais precisam ser explícitos.

## Requisitos

- [x] Introduzir um projeto de testes para lógica pura: validação de configurações, cálculos de tempo, mapeamento de IDs e comparação de traduções.
- [x] Criar dublês restritos para dependências do jogo quando isso melhorar a testabilidade, sem replicar desnecessariamente APIs externas.
- [x] Disponibilizar um job manual e opcional para compilar os três mods com as assemblies reais do jogo/SMAPI em runner Windows próprio.
- [ ] Executar esse build em um runner configurado e validar o carregamento dos mods e patches Harmony em runtime.
- [x] Transformar relatos históricos conhecidos, incluindo cobertura de galpões/interiores e processamento duplicado, em cenários de regressão sem tratar relatos não verificados como defeitos confirmados.
- [x] Documentar quais comportamentos exigem verificação manual dentro do jogo.

## Critérios de aceitação

- [x] A lógica determinística central possui testes automatizados e reproduzíveis.
- [x] Os testes são executados no CI e suas falhas impedem a validação.
- [x] Há instruções de testes manuais para todos os comportamentos que não podem ser cobertos de forma confiável por testes unitários.
- [ ] O build com assemblies reais é executado em runner configurado e a integração SMAPI/Harmony é validada em runtime.

## Implementação

### Suíte automatizada

A suíte consolidada está em `tests/ModsStardewValley.Tests.csproj`, com alvo .NET 6, pacotes gerenciados por `Directory.Packages.props` e coleta de cobertura via `coverlet.collector`. Os testes ficam organizados em subpastas por área:

- **AddMoney:** carregamento de configuração válida/inválida, recuperação de defaults, cálculo seguro, limites de saldo, processamento e guards do evento.
- **AutoWater:** tabela de bloqueios do atalho, inversão de estado, seleção por identidade de instância, entradas nulas, enumeração lazy e reenumeração.
- **ConfigureMachineSpeed:** limites e arredondamento de tempo com testes de propriedades, classificação de máquinas especiais, máquinas por DayUpdate/incubadoras, ciclos de coleta, progressão de qualidade de Casks, isolamento do estado de interação e resolução de configurações por ID qualificado/fallback legado.
- **Utils:** enumeração de localidades e interiores, preservação da identidade das instâncias, deduplicação e avaliação preguiçosa.
- **TranslationSummary:** descoberta de mods, renomeação por UniqueID, exclusão de pastas arquivadas, status completo/incompleto/ausente, detecção de TODO, JSON inválido, comparação case-insensitive, coleta de avisos e geração de Markdown.
- **VersionUpdater:** cálculo SemVer, validação de entradas, overflow, descoberta e ordenação de projetos, validação XML/DTD, escrita isolada do campo de versão e preservação do manifesto.
- **Validador de traduções:** testes Python para igualdade de chaves, chaves ausentes/adicionais, JSON inválido, chaves duplicadas, raiz JSON inválida, ausência do arquivo de referência e seleção de mod não suportado.

Os arquivos de domínio são vinculados diretamente ao projeto de testes quando isso permite testar a lógica sem carregar as assemblies do jogo. Os testes de `Utils/Locations` usam dublês mínimos de `GameLocation` e `Game1`; eles não pretendem simular o runtime completo.

### CI

- `.github/workflows/tests.yml` executa a suíte consolidada .NET para alterações relevantes em projetos, testes e dependências, coletando cobertura de linhas e branches com Coverlet e publicando o relatório Cobertura como artefato `dotnet-coverage`.
- O mesmo workflow oferece um job manual e opcional de build dos três mods em runner Windows próprio. O job só é executado em `workflow_dispatch` e quando a variável de repositório `STARDEW_VALLEY_RUNNER_ENABLED` está definida como `true`; o runner precisa ter as labels `self-hosted`, `windows` e `stardew-valley`, além da variável de ambiente `STARDEW_VALLEY_PATH`. O job valida a presença de `Stardew Valley.dll` e `StardewModdingAPI.dll` e compila cada mod em uma etapa separada.
- O mesmo workflow executa os testes unitários Python do validador e a validação de paridade de chaves em jobs independentes por mod.
- A validação geral do repositório permanece em `.github/workflows/validate.yml`, sem repetir a suíte de testes.

A validação de traduções compara cada arquivo JSON com o respectivo `i18n/default.json`. JSON inválido, raiz que não seja objeto, chaves duplicadas, chaves ausentes ou chaves adicionais fazem o job falhar. Os testes unitários do script cobrem também os cenários negativos, sem depender dos arquivos reais dos mods.

### Cenários de regressão

Os testes cobrem regras determinísticas relacionadas a saldo, tempos, classificação de máquinas, estado independente de Casks, deduplicação de localidades e descoberta de interiores. Os relatos históricos de travamentos momentâneos não são tratados como defeitos confirmados: os testes verificam propriedades observáveis, como enumeração preguiçosa e ausência de processamento repetido da mesma instância.

## Limitações e pendências

- O runner hospedado padrão não possui Stardew Valley/SMAPI e não executa o job de build específico do jogo. Esse job depende de um runner Windows próprio, com a instalação do jogo e SMAPI, e permanece desativado até a configuração da variável `STARDEW_VALLEY_RUNNER_ENABLED=true` no repositório.
- `Utils/Utils.csproj` não depende mais de um caminho absoluto de instalação. As referências são resolvidas por `GamePath` ou pela variável de ambiente `STARDEW_VALLEY_PATH`; a compilação falha com mensagem explícita quando as assemblies não são encontradas.
- O job opcional verifica a compilação com as referências reais e as dependências de build dos mods, incluindo a configuração de Harmony do ConfigureMachineSpeed. Ele não inicia o jogo nem comprova carregamento real de SMAPI/Harmony; essa parte continua exigindo execução e inspeção do log do SMAPI em jogo.
- Os cenários de jogo descritos em [tests/README.md](../../../tests/README.md) precisam ser executados manualmente antes de considerar esta spec concluída.
- A validação de chaves no CI não substitui verificações de qualidade de tradução ou revisão linguística.

## Validação local

Execute a partir da raiz do repositório:

```bash
dotnet test tests/ModsStardewValley.Tests.csproj --configuration Release
python -m unittest discover -s tests/python -v
python scripts/validate-translations.py AddMoney
python scripts/validate-translations.py AutoWater
python scripts/validate-translations.py ConfigureMachineSpeed
```

A spec deve permanecer em andamento até que o job de build seja executado em um runner configurado e os cenários manuais de carregamento, Harmony, GMCM e comportamento dos mods sejam validados dentro do jogo.
