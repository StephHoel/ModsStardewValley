from __future__ import annotations

import sys
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(ROOT))

from scripts.check_coverage import calculate_coverage, threshold_errors


class CoverageThresholdTests(unittest.TestCase):
    def write_report(
        self,
        directory: Path,
        name: str,
        lines_covered: int,
        lines_valid: int,
        branches_covered: int,
        branches_valid: int,
    ) -> Path:
        report = directory / name
        report.write_text(
            (
                '<coverage '
                f'lines-covered="{lines_covered}" lines-valid="{lines_valid}" '
                f'branches-covered="{branches_covered}" branches-valid="{branches_valid}" />'
            ),
            encoding="utf-8",
        )
        return report

    def test_calculate_coverage_aggregates_multiple_reports_by_totals(self):
        with tempfile.TemporaryDirectory() as temporary:
            directory = Path(temporary)
            first = self.write_report(directory, "first.xml", 90, 100, 45, 50)
            second = self.write_report(directory, "second.xml", 50, 50, 25, 25)

            line_rate, branch_rate = calculate_coverage([first, second])

        self.assertAlmostEqual(93.3333, line_rate, places=3)
        self.assertAlmostEqual(93.3333, branch_rate, places=3)

    def test_threshold_errors_returns_empty_when_both_minimums_are_met(self):
        self.assertEqual([], threshold_errors(100, 100, 99, 99))

    def test_threshold_errors_reports_line_coverage_regression(self):
        errors = threshold_errors(98.5, 100, 99, 99)

        self.assertEqual(1, len(errors))
        self.assertIn("Line coverage", errors[0])

    def test_threshold_errors_reports_branch_coverage_regression(self):
        errors = threshold_errors(100, 98.5, 99, 99)

        self.assertEqual(1, len(errors))
        self.assertIn("Branch coverage", errors[0])

    def test_threshold_errors_reports_both_regressions(self):
        errors = threshold_errors(98, 97, 99, 99)

        self.assertEqual(2, len(errors))


if __name__ == "__main__":
    unittest.main()
