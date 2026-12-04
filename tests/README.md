# Estratégia de testes

## Execução automatizada

Execute a suíte consolidada .NET a partir da raiz do repositório:

```bash
dotnet test tests/ModsStardewValley.Tests.csproj --configuration Release
python -m unittest discover -s tests/python -v
```

O projeto utiliza .NET 6, Central Package Management em `Directory.Packages.props` e `coverlet.collector` para gerar cobertura de linhas e branches.

Os comandos acima executam tanto a suíte .NET quanto os testes unitários Python do validador de traduções. No CI, a suíte .NET é executada com `--collect:"XPlat Code Coverage"`; o relatório `coverage.cobertura.xml` é publicado como artefato `dotnet-coverage` na execução do workflow.

A suíte cobre os cenários listados abaixo, incluindo casos de fronteira, entradas inválidas, isolamento de estado, identidade de instâncias e propriedades invariantes:

- **AddMoney:** carregamento de configurações válidas/inválidas, valores não positivos, limite de saldo, overflow, processamento e condições do evento.
- **AutoWater:** bloqueios de entrada durante menus, chat, campos de texto, eventos e multiplayer; deduplicação de localidades por referência.
- **ConfigureMachineSpeed:** arredondamento e limites de tempo, classificação de máquinas especiais, ciclo de Casks e isolamento do estado entre interações, precedência de IDs qualificados e fallback para nomes legados.
- **Utils:** inclusão de localidades carregadas e interiores instanciados, deduplicação por identidade, preservação de instâncias distintas e enumeração preguiçosa.
- **TranslationSummary:** descoberta de mods, renomeação por UniqueID, exclusão de pastas arquivadas, status completo/incompleto/ausente, detecção de TODO, JSON inválido, comparação case-insensitive, coleta de avisos e geração de Markdown.
- **VersionUpdater:** cálculo SemVer, versões inválidas e overflow, descoberta/ordenação de projetos, XML inválido, DTD proibido, ausência/duplicidade de `Version`, gravação isolada do campo `Version` e manifesto inalterado.

Os dublês de `GameLocation` e `Game1` em `tests/Utils/LocationsTests.cs` são intencionalmente mínimos. Eles permitem testar a regra de enumeração sem exigir assemblies ou instalação do Stardew Valley. Não representam um ambiente completo do jogo.

## Validação de traduções

O CI executa a validação de cada mod em um job independente. Também é possível executá-la localmente:

```bash
python scripts/validate-translations.py AddMoney
python scripts/validate-translations.py AutoWater
python scripts/validate-translations.py ConfigureMachineSpeed
```

O arquivo `i18n/default.json` é a referência. Todos os outros arquivos JSON do diretório devem possuir exatamente o mesmo conjunto de chaves. JSON inválido, raiz que não seja objeto, chaves duplicadas, ausentes ou adicionais causam falha.

Essa validação verifica estrutura e paridade de chaves. Os testes em `tests/python/test_validate_translations.py` cobrem os cenários válidos e inválidos do script, incluindo chaves ausentes/adicionais, JSON malformado, chaves duplicadas, raiz que não seja objeto, referência ausente e argumento de mod não suportado. A validação não substitui revisão de qualidade, correção semântica ou revisão linguística das traduções.

## Build com as dependências do jogo

`Utils/Utils.csproj` resolve as assemblies do jogo pelo parâmetro MSBuild `GamePath` ou pela variável de ambiente `STARDEW_VALLEY_PATH`. No PowerShell, configure o diretório de instalação do Stardew Valley (que também contém `StardewModdingAPI.dll`) e compile cada mod:

```powershell
$env:STARDEW_VALLEY_PATH = "C:\Program Files (x86)\Steam\steamapps\common\Stardew Valley"

dotnet build AddMoney/AddMoney.csproj --configuration Release "-p:GamePath=$env:STARDEW_VALLEY_PATH"
dotnet build AutoWater/AutoWater.csproj --configuration Release "-p:GamePath=$env:STARDEW_VALLEY_PATH"
dotnet build ConfigureMachineSpeed/ConfigureMachineSpeed.csproj --configuration Release "-p:GamePath=$env:STARDEW_VALLEY_PATH"
```

O build valida a resolução das referências e a compilação dos mods com suas dependências, incluindo a configuração de Harmony do ConfigureMachineSpeed. Ele não substitui o teste de carregamento em runtime.

### Job opcional no GitHub Actions

O workflow `.github/workflows/tests.yml` possui um job manual para essa compilação. Para habilitá-lo:

1. Configure um runner Windows próprio com as labels `self-hosted`, `windows` e `stardew-valley`.
2. Defina `STARDEW_VALLEY_PATH` no ambiente do serviço do runner, apontando para a pasta que contém `Stardew Valley.dll` e `StardewModdingAPI.dll`.
3. Crie a variável de repositório `STARDEW_VALLEY_RUNNER_ENABLED` com o valor `true`.
4. Execute manualmente o workflow **Testes automatizados** pela aba Actions, selecionando a branch que contém as alterações.

Sem essa variável, o job específico do jogo permanece desativado e o CI hospedado continua independente da instalação local. O job só roda em eventos `workflow_dispatch`, valida a existência das duas assemblies e compila AddMoney, AutoWater e ConfigureMachineSpeed em etapas separadas. Ele não inicia o jogo nem verifica o carregamento dos patches Harmony. A variável `STARDEW_VALLEY_RUNNER_ENABLED` é uma variável de repositório do GitHub Actions; `STARDEW_VALLEY_PATH` deve estar disponível no ambiente do serviço do runner.

## Verificações manuais dentro do jogo

Os cenários abaixo dependem do runtime de Stardew Valley/SMAPI e devem ser executados em um perfil de teste, preferencialmente com backup do salvamento.

### AddMoney

- Testar valores zero e negativos; o saldo não deve mudar e o feedback deve ser apresentado.
- Testar valor positivo e confirmar o saldo final.
- Testar saldo próximo ao limite de inteiro e valor solicitado acima da capacidade restante; não deve ocorrer overflow e o feedback deve refletir o valor efetivamente adicionado.
- Testar com o mundo não carregado.
- Digitar em chat, menus, campos de texto e interfaces de mods de terceiros; o atalho não deve ser acionado enquanto o usuário estiver digitando.

### AutoWater

- Testar tecla padrão e tecla personalizada.
- Digitar no chat e interagir com menus/campos de texto; a tecla não deve alternar o recurso.
- Alternar o estado, abrir o GMCM, redefinir, salvar e reiniciar o jogo; interface, configuração e comportamento devem permanecer sincronizados.
- Validar fazenda, estufa, galpões, interiores de construções e localidades personalizadas.
- Confirmar que a mesma localidade não é processada repetidamente e observar o comportamento em mapas com muitos interiores.
- Em multiplayer, confirmar que somente o anfitrião executa a rega.

### Configure Machine Speed

- Colocar várias máquinas em processamento e alternar interações entre elas; o estado de coleta de uma máquina não deve afetar outra.
- Validar Crystalarium e Cask, incluindo progressão de qualidade, retirada do produto e reinício do ciclo.
- Confirmar que máquinas dependentes de DayUpdate e máquinas excluídas continuam com o comportamento normal.
- Testar arquivos de configuração atuais e configurações antigas com nomes legados, verificando a migração e os avisos para entradas não resolvidas.
- Validar Worm Bin, Deluxe Worm Bin, Bait Makers e Wood Chipper com tempos configurados diferentes do tempo padrão.
- Repetir os cenários em multiplayer como anfitrião e como farmhand.

### Integração, compatibilidade e publicação

- Compilar os mods em um ambiente com Stardew Valley/SMAPI detectados ou com `STARDEW_VALLEY_PATH` configurado.
- Iniciar o jogo e conferir o log do SMAPI para erros de carregamento e registro de patches Harmony.
- Abrir e salvar as configurações do GMCM, incluindo redefinição e reinicialização do jogo.
- Conferir os ZIPs gerados em `_releases` e verificar se cada pacote contém somente os arquivos do mod correspondente.
- Executar o workflow de publicação manual somente após revisar versão, nome e descrição enviados ao Nexus Mods.

## Limites conhecidos

Os testes automatizados cobrem regras determinísticas, não o runtime completo do jogo. Mods de terceiros, localidades personalizadas, multiplayer e diferenças entre versões devem ser verificados em instalações representativas antes de uma publicação. Relatos históricos de travamentos momentâneos não são considerados defeitos confirmados sem reprodução; os testes automatizados verificam propriedades observáveis de enumeração e processamento, e a observação de desempenho permanece parte da validação manual.
