# 014 - Todos os mods: automação de qualidade e testes de regressão

**Prioridade:** P1  
**Área:** Transversal  
**Situação:** Em andamento na PR #32

## Contexto

A solução não possuía uma suíte consolidada de testes automatizados. Como integrações com Stardew Valley, SMAPI, Harmony e GMCM dependem do runtime do jogo, os limites entre testes automatizados e verificações manuais precisam ser explícitos.

## Requisitos

- [x] Introduzir um projeto de testes para lógica pura: validação de configurações, cálculos de tempo, mapeamento de IDs e comparação de traduções.
- [x] Criar dublês restritos para dependências do jogo quando isso melhorar a testabilidade, sem replicar desnecessariamente APIs externas.
- [ ] Compilar manualmente os mods com as assemblies reais do jogo/SMAPI antes de preparar os pacotes para publicação e validar o carregamento dos mods e patches Harmony em runtime.
- [x] Transformar relatos históricos conhecidos, incluindo cobertura de galpões/interiores e processamento duplicado, em cenários de regressão sem tratar relatos não verificados como defeitos confirmados.
- [x] Documentar quais comportamentos exigem verificação manual dentro do jogo.

## Critérios de aceitação

- [x] A lógica determinística central possui testes automatizados e reproduzíveis.
- [x] Os testes são executados no CI e suas falhas impedem a validação.
- [x] Há instruções de testes manuais para todos os comportamentos que não podem ser cobertos de forma confiável por testes unitários.
- [ ] Os mods são compilados manualmente com as assemblies reais do jogo/SMAPI antes do upload, e as verificações de integração com SMAPI/Harmony são realizadas em jogo.

## Implementação

### Suíte automatizada

A suíte consolidada está em `tests/ModsStardewValley.Tests.csproj`, com alvo .NET 6 e pacotes gerenciados por `Directory.Packages.props`. Os testes ficam organizados em subpastas por área:

- **AddMoney:** carregamento de configuração, cálculo seguro, processamento de saldo e tratamento do evento.
- **AutoWater:** regras de entrada/atalho e seleção de localidades por identidade de instância.
- **ConfigureMachineSpeed:** normalização de tempo, classificação de máquinas, progressão de qualidade de Casks, isolamento do estado de interação e resolução de configurações por ID qualificado/fallback legado.
- **Utils:** enumeração de localidades e interiores, preservação da identidade das instâncias, deduplicação e avaliação preguiçosa.
- **TranslationSummary:** status por idioma, detecção de traduções incompletas, coleta de avisos e geração determinística de relatórios.
- **VersionUpdater:** cálculo de versões, descoberta de projetos e atualização isolada do campo de versão.
- **Validador de traduções:** testes Python para igualdade de chaves, chaves ausentes/adicionais, JSON inválido, chaves duplicadas, raiz JSON inválida, ausência do arquivo de referência e seleção de mod não suportado.

Os arquivos de domínio são vinculados diretamente ao projeto de testes quando isso permite testar a lógica sem carregar as assemblies do jogo. Os testes de `Utils/Locations` usam dublês mínimos de `GameLocation` e `Game1`; eles não pretendem simular o runtime completo.

### CI

- `.github/workflows/tests.yml` executa a suíte consolidada .NET para alterações relevantes em projetos, testes e dependências.
- O mesmo workflow executa os testes unitários Python do validador e a validação de paridade de chaves em jobs independentes por mod.
- A compilação dos mods não é executada no GitHub Actions. Ela deve ser feita manualmente em ambiente com Stardew Valley/SMAPI instalado, antes do upload dos pacotes pelo workflow de publicação correspondente após as alterações chegarem à `main`.
- A validação geral do repositório permanece em `.github/workflows/validate.yml`, sem repetir a suíte de testes.

A validação de traduções compara cada arquivo JSON com o respectivo `i18n/default.json`. JSON inválido, raiz que não seja objeto, chaves duplicadas, chaves ausentes ou chaves adicionais fazem o job falhar. Os testes unitários do script cobrem também os cenários negativos, sem depender dos arquivos reais dos mods.

### Cenários de regressão

Os testes cobrem regras determinísticas relacionadas a saldo, tempos, classificação de máquinas, estado independente de Casks, deduplicação de localidades e descoberta de interiores. Os relatos históricos de travamentos momentâneos não são tratados como defeitos confirmados: os testes verificam propriedades observáveis, como enumeração preguiçosa e ausência de processamento repetido da mesma instância.

## Limitações e pendências

- O ambiente de CI não dispõe das dependências necessárias para compilar os mods e não será configurado para isso. A compilação será sempre manual, em ambiente com Stardew Valley e SMAPI instalados, antes de preparar os arquivos para upload.
- `Utils/Utils.csproj` aceita o parâmetro `GamePath` ou a variável de ambiente `STARDEW_VALLEY_PATH` para localizar as assemblies; a compilação falha com mensagem explícita quando elas não são encontradas.
- O upload será realizado pelo workflow de publicação correspondente quando as alterações estiverem na `main`. O workflow de publicação não substitui a compilação manual nem a revisão dos pacotes.
- A compilação não inicia o jogo nem comprova carregamento real de SMAPI/Harmony; essa parte continua exigindo execução e inspeção do log do SMAPI em jogo.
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

A spec deve permanecer em andamento até que a compilação manual com as assemblies reais e os cenários de carregamento, Harmony, GMCM e comportamento dos mods sejam validados dentro do jogo.
