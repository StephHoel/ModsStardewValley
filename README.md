# My Stardew Valley Mods

This repository contains my mods for [Stardew Valley for PC](http://stardewvalley.net/):

* [AddMoney](AddMoney) ([Nexus](https://www.nexusmods.com/stardewvalley/mods/21016))
* [AutoWater SDV1.6](AutoWater) ([Nexus](https://www.nexusmods.com/stardewvalley/mods/21022))
* [Configure Machine Speed SDV1.6](ConfigureMachineSpeed) ([Nexus](https://www.nexusmods.com/stardewvalley/mods/21005))

This codes are based on:

* AddMoney by [Pempi](https://www.nexusmods.com/stardewvalley/mods/20111)
* AutoWater SDV1.6 by [KochiPiccle](https://www.nexusmods.com/stardewvalley/mods/1666)
* Configure Machine Speed SDV1.6 by [BayesianBandit](https://www.nexusmods.com/stardewvalley/mods/3519)

<!-- TRANSLATIONS:START -->
## Translation validation

* Error: i18n/pt.json: [MISSING_KEY] Key 'PlayerUnavailable'. The translation is missing a key from default.json.

## Translating the mods

The mods can be translated into any language supported by the game, and SMAPI will automatically use the right translations.

Contributions are welcome! See [Modding:Translations](https://stardewvalleywiki.com/Modding:Translations) on the wiki for help contributing translations.

(❑ = untranslated, ↻ = partly translated, ✓ = fully translated, ⚠ = invalid, — = no translation support)

&nbsp;     | Add Money                  | AutoWater                   | Configure Machine Speed
:--------- | :------------------------- | :-------------------------- | :--------------------------------------
Chinese    | [✓](AddMoney/i18n/zh.json) | [✓](AutoWater/i18n/zh.json) | [✓](ConfigureMachineSpeed/i18n/zh.json)
French     | [✓](AddMoney/i18n/fr.json) | [✓](AutoWater/i18n/fr.json) | [✓](ConfigureMachineSpeed/i18n/fr.json)
German     | [✓](AddMoney/i18n/de.json) | [✓](AutoWater/i18n/de.json) | [✓](ConfigureMachineSpeed/i18n/de.json)
Hungarian  | [✓](AddMoney/i18n/hu.json) | [✓](AutoWater/i18n/hu.json) | [✓](ConfigureMachineSpeed/i18n/hu.json)
Italian    | [✓](AddMoney/i18n/it.json) | [✓](AutoWater/i18n/it.json) | [✓](ConfigureMachineSpeed/i18n/it.json)
Japanese   | [✓](AddMoney/i18n/ja.json) | [✓](AutoWater/i18n/ja.json) | [✓](ConfigureMachineSpeed/i18n/ja.json)
Korean     | [✓](AddMoney/i18n/ko.json) | [✓](AutoWater/i18n/ko.json) | [✓](ConfigureMachineSpeed/i18n/ko.json)
Portuguese | [↻](AddMoney/i18n/pt.json) | [✓](AutoWater/i18n/pt.json) | [✓](ConfigureMachineSpeed/i18n/pt.json)
Russian    | [✓](AddMoney/i18n/ru.json) | [✓](AutoWater/i18n/ru.json) | [✓](ConfigureMachineSpeed/i18n/ru.json)
Spanish    | [✓](AddMoney/i18n/es.json) | [✓](AutoWater/i18n/es.json) | [✓](ConfigureMachineSpeed/i18n/es.json)
Turkish    | [✓](AddMoney/i18n/tr.json) | [✓](AutoWater/i18n/tr.json) | [✓](ConfigureMachineSpeed/i18n/tr.json)
<!-- TRANSLATIONS:END -->

## Development and validation

The solution uses Central Package Management through `Directory.Packages.props`. Test projects are consolidated under `tests/` into a single .NET 6 test project.

Run the automated test suite from the repository root:

```bash
dotnet test tests/ModsStardewValley.Tests.csproj --configuration Release --settings tests/coverlet.runsettings --collect:"XPlat Code Coverage"
python3 scripts/check_coverage.py tests/TestResults --min-line 99 --min-branch 99
python -m unittest discover -s tests/python -v
```

The .github/workflows/tests.yml workflow runs the consolidated .NET test suite with Coverlet line/branch coverage collection using tests/coverlet.runsettings, enforces minimums of 99% for lines and branches through scripts/check_coverage.py, publishes the Cobertura report as the dotnet-coverage artifact, runs the existing Python unit tests, and validates translations through TranslationSummary. When a pull request changes files inside any mod's i18n directory, the same validation job generates the updated translation summary and commits only README.md to that PR branch when the managed block changes. For fork PRs, it does not attempt to push and publishes the generated README as an artifact. For PRs without i18n changes and pushes to main, the job runs TranslationSummary --check without modifying files. The fixed Python validation matrix per mod has been removed; TranslationSummary is the single source of translation-discovery and validation rules in CI.

The `.github/workflows/validate.yml` workflow performs repository-level checks, including project XML, JSON and mod manifests, and building the TranslationSummary tool. It also validates version changes for affected .NET projects.

`Utils/Utils.csproj` keeps absolute references to the game assemblies in the standard Stardew Valley installation path. Do not modify this project or parameterize these references, because doing so can prevent the local game installation from launching. Build the mods manually only in a local environment that matches this path. GitHub Actions runs tests and validators only; it does not build the mods. See [the test guide](tests/README.md#compilacao-manual-com-as-dependencias-do-jogo) for the limitation and manual validation steps. Uploads are handled by the corresponding publishing workflow after changes reach `main`.

## Dev

* [Steph Hoel](https://github.com/stephhoel)

## Thanks

Thanks for Pathoschild to help me.

<!-- Para atualizar o repositório local com o remoto e apagar a branch local:

git checkout main

git fetch --prune

git branch -D nome_da_branch

---

## MODS

### CMS Feature

* Outras máquinas que envelhecem apenas via DayUpdate identificadas. Lógica própria deve ser testada para cada uma

* Fazer novas fotos (prints) para colocar na página do mod

---

### O que foi aplicado na atualização - CMS v2.2.x

* ATUALIZAÇÃO

### Preciso validar em detalhe (antes de publicar)
-->

## Atualização de versão

A ferramenta `VersionUpdater` permite atualizar a versão de um mod exclusivamente no respectivo arquivo `.csproj`. O campo `Version` do `manifest.json` permanece inalterado, incluindo a referência `%ProjectVersion%`, resolvida pelo processo de build.

### Uso interativo

Execute sem argumentos para abrir os menus numerados no console:

```bash
dotnet run --project VersionUpdater
```

Também é possível iniciar o fluxo explicitamente:

```bash
dotnet run --project VersionUpdater -- --interactive
```

A ferramenta apresenta os projetos disponíveis, permite selecionar o tipo de atualização e solicita confirmação antes de gravar a nova versão.

### Uso por linha de comando

Informe o projeto e o tipo de atualização diretamente:

```bash
# Incrementar patch: 1.2.3 -> 1.2.4
dotnet run --project VersionUpdater -- --project AddMoney --type patch

# Incrementar minor: 1.2.3 -> 1.3.0
dotnet run --project VersionUpdater -- --project AutoWater --type minor

# Incrementar major: 1.2.3 -> 2.0.0
dotnet run --project VersionUpdater -- --project ConfigureMachineSpeed --type major

# Definir uma versão específica
dotnet run --project VersionUpdater -- --project AddMoney --type specific --version 3.0.0
```

Os tipos aceitos são `patch`, `minor`, `major` e `specific` (também aceita `especifico`). A versão específica deve seguir o formato `MAJOR.MINOR.PATCH`. A descoberta dos projetos é automática, considerando diretórios que possuem `manifest.json` e um arquivo `.csproj` com o mesmo nome do diretório.

### Tests

The tests for AddMoney, AutoWater, ConfigureMachineSpeed, Utils, TranslationSummary, and VersionUpdater are maintained in one project:

```bash
dotnet test tests/ModsStardewValley.Tests.csproj --configuration Release --settings tests/coverlet.runsettings --collect:"XPlat Code Coverage"
```

The project targets .NET 6. Package versions are managed centrally in `Directory.Packages.props`.
