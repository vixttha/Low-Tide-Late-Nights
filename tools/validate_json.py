#!/usr/bin/env python3
"""Validate repository JSON syntax and reject duplicate object keys."""

from __future__ import annotations

import json
import sys
from pathlib import Path
from typing import Any

ROOT = Path(__file__).resolve().parents[1]
SCAN_ROOTS = (ROOT / "schemas", ROOT / "content", ROOT / "mods")
DRAFT_2020_12 = "https://json-schema.org/draft/2020-12/schema"


def reject_duplicate_keys(pairs: list[tuple[str, Any]]) -> dict[str, Any]:
    result: dict[str, Any] = {}
    for key, value in pairs:
        if key in result:
            raise ValueError(f"duplicate object key: {key!r}")
        result[key] = value
    return result


def reject_nonstandard_constant(value: str) -> None:
    raise ValueError(f"non-standard JSON constant: {value}")


def discover_json_files() -> list[Path]:
    files: set[Path] = set()
    for root in SCAN_ROOTS:
        if not root.exists():
            continue
        if root.is_symlink():
            raise ValueError(f"refusing to scan symlink directory: {root}")
        files.update(path for path in root.rglob("*.json") if path.is_file())
    return sorted(files)


def validate_file(path: Path) -> None:
    if path.is_symlink():
        raise ValueError("symbolic-link JSON files are not accepted")
    text = path.read_text(encoding="utf-8")
    document = json.loads(
        text,
        object_pairs_hook=reject_duplicate_keys,
        parse_constant=reject_nonstandard_constant,
    )

    if path.name.endswith(".schema.json"):
        if not isinstance(document, dict):
            raise ValueError("schema root must be an object")
        if document.get("$schema") != DRAFT_2020_12:
            raise ValueError(f"schema must declare {DRAFT_2020_12}")
        if not isinstance(document.get("$id"), str) or not document["$id"]:
            raise ValueError("schema must declare a non-empty $id")


def main() -> int:
    try:
        files = discover_json_files()
    except (OSError, ValueError) as error:
        print(f"JSON discovery failed: {error}", file=sys.stderr)
        return 1

    failures: list[str] = []
    for path in files:
        try:
            validate_file(path)
        except (OSError, UnicodeError, json.JSONDecodeError, ValueError) as error:
            failures.append(f"{path.relative_to(ROOT)}: {error}")

    if failures:
        print("JSON validation failed:")
        for failure in failures:
            print(f"  - {failure}")
        return 1

    print(f"Validated {len(files)} JSON file(s); syntax and duplicate-key checks passed.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
