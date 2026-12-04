import contextlib
import importlib.util
import io
import json
import os
import sys
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

REPOSITORY_ROOT = Path(__file__).resolve().parents[2]
SCRIPT_PATH = REPOSITORY_ROOT / "scripts" / "validate-translations.py"
SPEC = importlib.util.spec_from_file_location("validate_translations", SCRIPT_PATH)
VALIDATOR = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(VALIDATOR)


class ValidateTranslationsTests(unittest.TestCase):
    def setUp(self):
        self.temporary_directory = tempfile.TemporaryDirectory()
        self.original_directory = Path.cwd()
        os.chdir(self.temporary_directory.name)
        self.translation_directory = Path("AddMoney") / "i18n"
        self.translation_directory.mkdir(parents=True)
        self.default_path = self.translation_directory / "default.json"
        self.default_path.write_text(
            json.dumps({"title": "Title", "description": "Description"}),
            encoding="utf-8",
        )

    def tearDown(self):
        os.chdir(self.original_directory)
        self.temporary_directory.cleanup()

    def test_validate_mod_accepts_matching_translation_keys(self):
        (self.translation_directory / "pt.json").write_text(
            json.dumps({"title": "Título", "description": "Descrição"}),
            encoding="utf-8",
        )
        self.assertTrue(VALIDATOR.validate_mod("AddMoney"))

    def test_validate_mod_rejects_missing_and_extra_keys(self):
        (self.translation_directory / "pt.json").write_text(
            json.dumps({"title": "Título", "obsolete": "Obsoleto"}),
            encoding="utf-8",
        )
        output = io.StringIO()
        with contextlib.redirect_stdout(output):
            result = VALIDATOR.validate_mod("AddMoney")
        self.assertFalse(result)
        self.assertIn("missing=['description']", output.getvalue())
        self.assertIn("extra=['obsolete']", output.getvalue())

    def test_validate_mod_rejects_invalid_json(self):
        (self.translation_directory / "pt.json").write_text('{"title": "Título",', encoding="utf-8")
        output = io.StringIO()
        with contextlib.redirect_stdout(output):
            result = VALIDATOR.validate_mod("AddMoney")
        self.assertFalse(result)
        self.assertIn("pt.json", output.getvalue())
        self.assertIn("ERROR:", output.getvalue())

    def test_validate_mod_rejects_duplicate_keys(self):
        (self.translation_directory / "pt.json").write_text(
            '{"title": "Título", "title": "Outro", "description": "Descrição"}',
            encoding="utf-8",
        )
        output = io.StringIO()
        with contextlib.redirect_stdout(output):
            result = VALIDATOR.validate_mod("AddMoney")
        self.assertFalse(result)
        self.assertIn("duplicate JSON key: title", output.getvalue())

    def test_validate_mod_rejects_non_object_json_root(self):
        (self.translation_directory / "pt.json").write_text('["title", "description"]', encoding="utf-8")
        output = io.StringIO()
        with contextlib.redirect_stdout(output):
            result = VALIDATOR.validate_mod("AddMoney")
        self.assertFalse(result)
        self.assertIn("JSON root must be an object", output.getvalue())

    def test_validate_mod_requires_default_file(self):
        self.default_path.unlink()
        output = io.StringIO()
        with contextlib.redirect_stdout(output):
            result = VALIDATOR.validate_mod("AddMoney")
        self.assertFalse(result)
        self.assertIn("default.json is missing", output.getvalue())

    def test_validate_mod_rejects_invalid_default_json(self):
        self.default_path.write_text('{"title":', encoding="utf-8")
        output = io.StringIO()
        with contextlib.redirect_stdout(output):
            result = VALIDATOR.validate_mod("AddMoney")
        self.assertFalse(result)
        self.assertIn("default.json", output.getvalue())
        self.assertIn("ERROR:", output.getvalue())

    def test_validate_mod_rejects_duplicate_default_keys(self):
        self.default_path.write_text('{"title":"one","title":"two"}', encoding="utf-8")
        output = io.StringIO()
        with contextlib.redirect_stdout(output):
            result = VALIDATOR.validate_mod("AddMoney")
        self.assertFalse(result)
        self.assertIn("duplicate JSON key: title", output.getvalue())

    def test_validate_mod_rejects_non_object_default_root(self):
        self.default_path.write_text('["title"]', encoding="utf-8")
        output = io.StringIO()
        with contextlib.redirect_stdout(output):
            result = VALIDATOR.validate_mod("AddMoney")
        self.assertFalse(result)
        self.assertIn("JSON root must be an object", output.getvalue())

    def test_validate_mod_accepts_utf8_bom(self):
        (self.translation_directory / "pt.json").write_text(
            '{"title":"Título","description":"Descrição"}',
            encoding="utf-8-sig",
        )
        self.assertTrue(VALIDATOR.validate_mod("AddMoney"))

    def test_validate_mod_ignores_non_json_files(self):
        (self.translation_directory / "notes.txt").write_text("not JSON", encoding="utf-8")
        (self.translation_directory / "pt.json").write_text(
            '{"title":"Título","description":"Descrição"}',
            encoding="utf-8",
        )
        self.assertTrue(VALIDATOR.validate_mod("AddMoney"))

    def test_main_rejects_unsupported_mod(self):
        output = io.StringIO()
        with patch.object(sys, "argv", ["validate-translations.py", "UnknownMod"]):
            with contextlib.redirect_stderr(output):
                result = VALIDATOR.main()
        self.assertEqual(2, result)
        self.assertIn("supported mods", output.getvalue())

    def test_main_rejects_missing_argument(self):
        with patch.object(sys, "argv", ["validate-translations.py"]):
            with contextlib.redirect_stderr(io.StringIO()):
                self.assertEqual(2, VALIDATOR.main())

    def test_main_returns_success_for_valid_mod(self):
        (self.translation_directory / "pt.json").write_text(
            '{"title":"Título","description":"Descrição"}',
            encoding="utf-8",
        )
        with patch.object(sys, "argv", ["validate-translations.py", "AddMoney"]):
            self.assertEqual(0, VALIDATOR.main())


if __name__ == "__main__":
    unittest.main()
