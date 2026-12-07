from __future__ import annotations

import argparse
import sys
import xml.etree.ElementTree as ET
from pathlib import Path
from typing import Iterable


def calculate_coverage(report_paths: Iterable[Path]) -> tuple[float, float]:
    lines_covered = 0
    lines_valid = 0
    branches_covered = 0
    branches_valid = 0

    for report_path in report_paths:
        root = ET.parse(report_path).getroot()
        lines_covered += int(root.attrib.get("lines-covered", 0))
        lines_valid += int(root.attrib.get("lines-valid", 0))
        branches_covered += int(root.attrib.get("branches-covered", 0))
        branches_valid += int(root.attrib.get("branches-valid", 0))

    if lines_valid == 0 or branches_valid == 0:
        raise ValueError("Coverage report does not contain valid line and branch totals.")

    line_rate = lines_covered / lines_valid * 100
    branch_rate = branches_covered / branches_valid * 100
    return line_rate, branch_rate


def threshold_errors(
    line_rate: float,
    branch_rate: float,
    minimum_line: float,
    minimum_branch: float,
) -> list[str]:
    errors = []

    if line_rate < minimum_line:
        errors.append(f"Line coverage {line_rate:.2f}% is below the {minimum_line:.2f}% minimum.")

    if branch_rate < minimum_branch:
        errors.append(f"Branch coverage {branch_rate:.2f}% is below the {minimum_branch:.2f}% minimum.")

    return errors


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description="Validate Cobertura line and branch coverage thresholds.")
    parser.add_argument("report_directory", type=Path, help="Directory containing coverage.cobertura.xml reports.")
    parser.add_argument("--min-line", type=float, default=99.0)
    parser.add_argument("--min-branch", type=float, default=99.0)
    args = parser.parse_args(argv)

    reports = sorted(args.report_directory.rglob("coverage.cobertura.xml"))
    if not reports:
        print(f"Coverage report not found under: {args.report_directory}", file=sys.stderr)
        return 2

    try:
        line_rate, branch_rate = calculate_coverage(reports)
    except (OSError, ET.ParseError, ValueError) as exception:
        print(f"Unable to read coverage report: {exception}", file=sys.stderr)
        return 2

    print(f"Line coverage:   {line_rate:.2f}% (minimum: {args.min_line:.2f}%)")
    print(f"Branch coverage: {branch_rate:.2f}% (minimum: {args.min_branch:.2f}%)")

    errors = threshold_errors(line_rate, branch_rate, args.min_line, args.min_branch)
    if errors:
        for error in errors:
            print(f"ERROR: {error}", file=sys.stderr)
        return 1

    print("Coverage thresholds passed.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
