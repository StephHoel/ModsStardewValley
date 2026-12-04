# 014 - Todos os mods: automação de qualidade e testes de regressão

**Prioridade:** P1  
**Área:** Transversal  
**Situação:** Em andamento na PR #32

## Contexto

A solução não possuía uma suíte consolidada de testes automatizados. Como integrações com Stardew Valley, SMAPI, Harmony e GMCM dependem do runtime do jogo, os limites entre testes automatizados e verificações manuais precisam ser explícitos.

## Requisitos

- [x] Introduzir um projeto de testes para lógica pura: validação de configurações, cálculos de tempo, mapeamento de IDs e comparação de traduções.
- [x] Criar dublês restritos para dependências do jogo quando isso melhorar a testabilidade, sem replicar desnecessariamente APIs externas.
- [ ] Adicionar verificações básicas de compilação e carregamento para integrações com SMAPI e Harmony, quando viável.
- [x] Transformar relatos históricos conhecidos, incluindo cobertura de galpões/interiores e processamento duplicado, em cenários de regressão sem tratar relatos não verificados como defeitos confirmados.
- [x] Documentar quais comportamentos exigem verificação manual dentro do jogo.

## Critérios de aceitação

- [x] A lógica determinística central possui testes automatizados e reproduzíveis.
- [x] Os testes são executados no CI e suas falhas impedem a validação.
- [ ] Há instruções de testes manuais para todos os comportamentos que não podem ser cobertos de forma confiável por testes unitários.
- [ ] As verificações de integração com SMAPI/Harmony são executadas em um ambiente que disponha das dependências do jogo, quando essa infraestrutura estiver disponível.

## Implementação

### Suíte automatizada

A suíte consolidada está em `tests/ModsStardewValley.Tests.csproj`, com alvo .NET 6 e pacotes gerenciados por `Directory.Packages.props`. Os testes ficam organizados em subpastas por área:

- **AddMoney:** carregamento de configuração, cálculo seguro, processamento de saldo e tratamento do evento.
- **AutoWater:** regras de entrada/atalho e seleção de localidades por identidade de instância.
- **ConfigureMachineSpeed:** normalização de tempo, classificação de máquinas, progressão de qualidade de Casks, isolamento do estado de interação e resolução de configurações por ID qualificado/fallback legado.
- **Utils:** enumeração de localidades e interiores, preservação da identidade das instâncias, deduplicação e avaliação preguiçosa.
- **TranslationSummary:** status por idioma, detecção de traduções incompletas, coleta de avisos e geração determinística de relatórios.
- **VersionUpdater:** cálculo de versões, descoberta de projetos e atualização isolada do campo de versão.

Os arquivos de domínio são vinculados diretamente ao projeto de testes quando isso permite testar a lógica sem carregar as assemblies do jogo. Os testes de `Utils/Locations` usam dublês mínimos de `GameLocation` e `Game1`; eles não pretendem simular o runtime completo.

### CI

- `.github/workflows/tests.yml` executa a suíte consolidada para alterações relevantes em projetos, testes e dependências.
- O mesmo workflow executa validação de paridade de chaves de tradução em jobs independentes por mod, usando `scripts/validate-translations.py`.
- A validação geral do repositório permanece em `.github/workflows/validate.yml`, sem repetir a suíte de testes.

A validação de traduções compara cada arquivo JSON com o respectivo `i18n/default.json`. JSON inválido, raiz que não seja objeto, chaves duplicadas, chaves ausentes ou chaves adicionais fazem o job falhar.

### Cenários de regressão

Os testes cobrem regras determinísticas relacionadas a saldo, tempos, classificação de máquinas, estado independente de Casks, deduplicação de localidades e descoberta de interiores. Os relatos históricos de travamentos momentâneos não são tratados como defeitos confirmados: os testes verificam propriedades observáveis, como enumeração preguiçosa e ausência de processamento repetido da mesma instância.

## Limitações e pendências

- O runner hospedado do workflow de testes não inicializa Stardew Valley nem carrega SMAPI, Harmony ou GMCM. Portanto, a suíte não comprova carregamento real dos mods nem compatibilidade de runtime.
- A compilação completa dos mods depende da infraestrutura de build e das dependências descritas na Spec 012.
- Os cenários de jogo descritos em [tests/README.md](../../../tests/README.md) ainda precisam ser executados manualmente antes de considerar esta spec concluída.
- A validação de chaves de tradução no CI não substitui verificações de qualidade de tradução ou revisão linguística.

## Validação

Execute localmente:

```bash
dotnet test tests/ModsStardewValley.Tests.csproj --configuration Release
python scripts/validate-translations.py AddMoney
python scripts/validate-translations.py AutoWater
python scripts/validate-translations.py ConfigureMachineSpeed
```

A spec deve permanecer em andamento até que os cenários manuais e as verificações de integração viáveis sejam executados e registrados.
