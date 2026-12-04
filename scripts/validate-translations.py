#!/usr/bin/env python3
"""Validate that each mod translation has the same keys as its default locale."""

import json
import sys
from pathlib import Path

SUPPORTED_MODS = {"AddMoney", "AutoWater", "ConfigureMachineSpeed"}

def reject_duplicate_keys(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            raise ValueError(f"duplicate JSON key: {key}")
        result[key] = value
    return result

def load_keys(path):
    with path.open(encoding="utf-8-sig") as file:
        data = json.load(file, object_pairs_hook=reject_duplicate_keys)
    if not isinstance(data, dict):
        raise ValueError("the JSON root must be an object")
    return set(data)

def validate_mod(mod_name):
    translation_dir = Path(mod_name) / "i18n"
    default_path = translation_dir / "default.json"
    files = sorted(translation_dir.glob("*.json"))
    if not default_path.is_file():
        print(f"ERROR: {default_path} is missing.")
        return False
    if not files:
        print(f"ERROR: no translation files found in {translation_dir}.")
        return False
    try:
        reference_keys = load_keys(default_path)
    except (OSError, json.JSONDecodeError, ValueError) as error:
        print(f"ERROR: {default_path}: {error}")
        return False
    failed = False
    for path in files:
        try:
            keys = load_keys(path)
        except (OSError, json.JSONDecodeError, ValueError) as error:
            print(f"ERROR: {path}: {error}")
            failed = True
            continue
        missing = sorted(reference_keys - keys)
        extra = sorted(keys - reference_keys)
        if missing or extra:
            print(f"FAIL: {path}: missing={missing}, extra={extra}")
            failed = True
        else:
            print(f"PASS: {path}")
    if failed:
        print(f"Translation validation failed for {mod_name}.")
    else:
        print(f"All translation files are valid for {mod_name}.")
    return not failed

def main():
    if len(sys.argv) != 2 or sys.argv[1] not in SUPPORTED_MODS:
        supported = ", ".join(sorted(SUPPORTED_MODS))
        print(f"Usage: {Path(sys.argv[0]).name} <mod>; supported mods: {supported}", file=sys.stderr)
        return 2
    return 0 if validate_mod(sys.argv[1]) else 1

if __name__ == "__main__":
    raise SystemExit(main())
