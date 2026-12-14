# TranslationSummary

`TranslationSummary` generates the repository translation-status table and validates every discovered mod translation directory against its `default.json` reference.

## Usage

Run from the repository root:

```bash
dotnet run --project TranslationSummary/TranslationSummary.csproj --configuration Release
```

This generates or replaces the repository-root `README.md` with the translation summary and diagnostics.

Validate translations without changing any files:

```bash
dotnet run --project TranslationSummary/TranslationSummary.csproj --configuration Release -- --check
```

An optional directory can be supplied after `--check`:

```bash
dotnet run --project TranslationSummary/TranslationSummary.csproj --configuration Release -- --check ./path/to/repository
```

## Validation rules

- Every discovered `default.json` and locale JSON file must be strict JSON with an object at its root. Comments and trailing commas are rejected.
- Duplicate JSON properties are rejected. Keys are compared case-insensitively, matching the translation-status table.
- Missing keys are reported as `MISSING_KEY` errors.
- Keys absent from `default.json` are reported as `EXTRA_KEY` errors and may represent obsolete entries. The tool cannot infer historical obsolescence without a previous reference version.
- Formatting tokens are compared in string values, including numbered placeholders such as `{0}`, named game tokens such as `{{Season}}`, and printf-style tokens such as `%s`. Token order may differ, but token names and occurrence counts must match. A translation with a token mismatch is marked incomplete.
- `// TODO` markers in translated string values are reported as warnings. Warnings do not fail `--check`.
- Diagnostics include the mod-relative file path and, when the JSON parser provides it, line and column.

## Exit codes

| Code | Meaning |
| ---: | --- |
| `0` | Validation succeeded. TODO warnings may be present. |
| `1` | Translation validation found one or more errors. |
| `2` | Invalid command-line usage or an operational error prevented validation. |

`--check` never writes or modifies the repository README. The regular report-generation mode includes validation diagnostics in the generated README and returns `1` when validation errors are present.

## CI and tests

The `.github/workflows/tests.yml` workflow runs `--check` against the repository. The consolidated .NET test project covers JSON parsing, key differences, token comparison, TODO warnings, deterministic diagnostics, scanner status and CLI exit codes. The independent Python key-parity jobs remain as an additional per-mod check; they do not replace the TranslationSummary validation.
