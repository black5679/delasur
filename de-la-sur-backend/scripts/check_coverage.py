#!/usr/bin/env python3
"""Merge Cobertura reports by source line and enforce a minimum line rate."""

from __future__ import annotations

import argparse
from pathlib import Path
import sys
import xml.etree.ElementTree as ET


def parse_arguments() -> argparse.Namespace:
    parser = argparse.ArgumentParser()
    parser.add_argument("reports", type=Path, help="Directory containing coverage.cobertura.xml files")
    parser.add_argument("--threshold", type=float, required=True, help="Minimum line coverage percentage")
    return parser.parse_args()


def main() -> int:
    args = parse_arguments()
    report_paths = sorted(args.reports.rglob("coverage.cobertura.xml"))
    if not report_paths:
        print(f"No Cobertura reports found under {args.reports}.", file=sys.stderr)
        return 2

    lines: dict[tuple[str, int], int] = {}
    for report_path in report_paths:
        root = ET.parse(report_path).getroot()
        for class_element in root.findall(".//class"):
            filename = class_element.get("filename")
            if not filename:
                continue
            for line in class_element.findall("./lines/line"):
                number = int(line.get("number", "0"))
                hits = int(line.get("hits", "0"))
                key = (filename.replace("\\", "/"), number)
                lines[key] = max(lines.get(key, 0), hits)

    total = len(lines)
    covered = sum(hits > 0 for hits in lines.values())
    percentage = covered * 100 / total if total else 0.0
    print(
        f"Merged line coverage: {percentage:.2f}% "
        f"({covered}/{total}); required: {args.threshold:.2f}%"
    )
    if percentage < args.threshold:
        print("Coverage threshold was not met.", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
