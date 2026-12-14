# Estratégia de testes

## Execução automatizada

Execute a suíte consolidada .NET a partir da raiz do repositório:

```bash
dotnet test tests/ModsStardewValley.Tests.csproj --configuration Release --settings tests/coverlet.runsettings --collect:"XPlat Code Coverage"
python3 scripts/check_coverage.py tests/TestResults --min-line 99 --min-branch 99
python -m unittest discover -s tests/python -v
```

O projeto utiliza .NET 6, Central Package Management em `Directory.Packages.props` e `coverlet.collector` para gerar cobertura de linhas e branches. O CI exige pelo menos 99% de cobertura de linhas e 99% de branches; `scripts/check_coverage.py` aplica esses limites e agrega relatórios Cobertura quando há mais de um.

Os comandos acima executam a suíte .NET e os testes unitários Python do validador legado. No CI, a suíte .NET é executada com --settings tests/coverlet.runsettings --collect:"XPlat Code Coverage". O arquivo de configuração define Cobertura, IncludeTestAssembly=true e exclui os próprios arquivos de teste e código NuGet gerado, para medir o código de produção vinculado ao projeto de testes e os fluxos da CLI do VersionUpdater. O relatório coverage.cobertura.xml é publicado como artefato dotnet-coverage.

O workflow .github/workflows/tests.yml executa os testes .NET, os testes unitários Python e a validação do TranslationSummary. O job validar-translation-summary também atualiza o README quando um PR altera arquivos em qualquer diretório i18n: em branches do próprio repositório, faz commit somente de README.md na branch da PR; em forks, publica o README gerado como artefato. Para PRs sem alterações em i18n e para pushes em main, executa --check sem modificar arquivos. A validação e a geração são realizadas pela mesma execução da ferramenta.

Os testes do VersionUpdater também exercitam os fluxos interativos e por linha de comando, incluindo aliases, validação de argumentos, confirmação, cancelamento, localização da raiz do repositório e gravação de versão. Os testes de ConfigureMachineSpeed cobrem também a normalização de configurações, migração de nomes legados, deduplicação e limpeza de metadados. A suíte cobre os cenários listados abaixo, incluindo casos de fronteira, entradas inválidas, isolamento de estado, identidade de instâncias e propriedades invariantes:

- **AddMoney:** carregamento de configurações válidas/inválidas, valores não positivos, limite de saldo, overflow, processamento e condições do evento.
- **AutoWater:** bloqueios de entrada durante menus, chat, campos de texto, eventos e multiplayer; deduplicação de localidades por referência.
- **ConfigureMachineSpeed:** arredondamento e limites de tempo, classificação de máquinas especiais, ciclo de Casks e isolamento do estado entre interações, precedência de IDs qualificados e fallback para nomes legados.
- **Utils:** inclusão de localidades carregadas e interiores instanciados, deduplicação por identidade, preservação de instâncias distintas e enumeração preguiçosa.
- **TranslationSummary:** descoberta determinística de mods, renomeação por UniqueID, exclusão de pastas arquivadas, status completo/incompleto/ausente, JSON inválido com localização, raízes e propriedades duplicadas, chaves ausentes/adicionais, tokens de formatação, marcadores TODO, ordenação dos diagnósticos, geração de Markdown e códigos de saída da CLI.
- **VersionUpdater:** cálculo SemVer, versões inválidas e overflow, descoberta/ordenação de projetos, XML inválido, DTD proibido, ausência/duplicidade de `Version`, gravação isolada do campo `Version` e manifesto inalterado.

Os dublês de `GameLocation` e `Game1` em `tests/Utils/LocationsTests.cs` são intencionalmente mínimos. Eles permitem testar a regra de enumeração sem exigir assemblies ou instalação do Stardew Valley. Não representam um ambiente completo do jogo.

## Validação de traduções

O TranslationSummary é a fonte única das regras de validação e da geração do resumo no CI. Também pode ser executado localmente:

~~~bash
dotnet run --project TranslationSummary/TranslationSummary.csproj --configuration Release
dotnet run --project TranslationSummary/TranslationSummary.csproj --configuration Release -- --check
~~~

O modo padrão atualiza somente o bloco delimitado por <!-- TRANSLATIONS:START --> e <!-- TRANSLATIONS:END --> no README da raiz. O modo --check valida todos os mods e idiomas descobertos sem modificar arquivos. JSON inválido, raiz que não seja objeto, propriedades duplicadas, chaves ausentes/adicionais, divergências de tokens e marcadores TODO são classificados conforme a documentação do TranslationSummary.

O script scripts/validate-translations.py permanece disponível para uso local e seus testes unitários Python continuam sendo executados. Ele não é mais executado em uma matriz por mod no CI, evitando duplicar a validação. Os testes em tests/python/test_validate_translations.py continuam cobrindo os cenários do script legado, mas não são a fonte das regras do workflow automatizado.

A validação automatizada não substitui revisão de qualidade, correção semântica ou revisão linguística das traduções.

## Compilação manual com as dependências do jogo

O arquivo `Utils/Utils.csproj` contém referências absolutas para `Stardew Valley.dll` e `StardewModdingAPI.dll` no caminho padrão de instalação do Steam:

`C:\\Program Files (x86)\\Steam\\steamapps\\common\\Stardew Valley`

**Não altere `Utils/Utils.csproj` para parametrizar ou substituir esses caminhos.** Essa configuração é uma restrição do ambiente local: alterações nesse projeto podem impedir que a instalação local do jogo execute corretamente. Por isso, não use `GamePath` nem `STARDEW_VALLEY_PATH` como se fossem propriedades suportadas pelo projeto.

Quando o ambiente local já possui as assemblies no caminho esperado, compile os mods individualmente a partir da raiz do repositório:

```powershell
dotnet build AddMoney/AddMoney.csproj --configuration Release
dotnet build AutoWater/AutoWater.csproj --configuration Release
dotnet build ConfigureMachineSpeed/ConfigureMachineSpeed.csproj --configuration Release
```

Se o caminho ou as assemblies não estiverem disponíveis, não modifique `Utils/Utils.csproj` para contornar a limitação. Registre a compilação como não executada nesse ambiente. A compilação local não é executada pelo GitHub Actions.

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

- Compilar manualmente os mods em um ambiente local com Stardew Valley/SMAPI instalados ou com `STARDEW_VALLEY_PATH` configurado. Essa compilação não faz parte dos workflows do GitHub Actions.
- Iniciar o jogo e conferir o log do SMAPI para erros de carregamento e registro de patches Harmony.
- Abrir e salvar as configurações do GMCM, incluindo redefinição e reinicialização do jogo.
- Conferir os ZIPs gerados em `_releases` e verificar se cada pacote contém somente os arquivos do mod correspondente.
- Executar o workflow de publicação manual somente após revisar versão, nome e descrição enviados ao Nexus Mods.

## Limites conhecidos

Os testes automatizados cobrem regras determinísticas, não o runtime completo do jogo. Mods de terceiros, localidades personalizadas, multiplayer e diferenças entre versões devem ser verificados em instalações representativas antes de uma publicação. Relatos históricos de travamentos momentâneos não são considerados defeitos confirmados sem reprodução; os testes automatizados verificam propriedades observáveis de enumeração e processamento, e a observação de desempenho permanece parte da validação manual.


## Resultado da validação local da Spec 014

Em 07/12/2026, foi confirmado que os três mods foram compilados localmente com sucesso usando as assemblies reais do jogo/SMAPI. Os testes locais de integração e comportamento também foram executados com sucesso. AddMoney, AutoWater e ConfigureMachineSpeed foram testados em conjunto e funcionaram normalmente, sem interferência entre eles.

A compilação continua sendo uma etapa local, fora do GitHub Actions. **Não altere `Utils/Utils.csproj`**: suas referências absolutas às assemblies do jogo são necessárias para preservar a execução da instalação local. As versões exatas do jogo, SMAPI e .NET não foram informadas.
