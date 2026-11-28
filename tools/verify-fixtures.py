import json
import os
import sys
import xml.etree.ElementTree as ET

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FIXTURES_DIR = os.path.join(ROOT, "tests", "Fixtures")


def main() -> int:
    json_checked = 0
    xml_checked = 0
    errors = []

    for dirpath, _, filenames in os.walk(FIXTURES_DIR):
        for filename in sorted(filenames):
            full_path = os.path.join(dirpath, filename)
            rel_path = os.path.relpath(full_path, ROOT)
            if filename.endswith(".json"):
                json_checked += 1
                try:
                    with open(full_path, encoding="utf-8") as fh:
                        json.load(fh)
                except Exception as exc:
                    errors.append((rel_path, str(exc)))
            elif filename.endswith(".ttml") and "malformed" not in filename:
                xml_checked += 1
                try:
                    ET.parse(full_path)
                except Exception as exc:
                    errors.append((rel_path, str(exc)))

    if errors:
        for rel_path, message in errors:
            print(f"Fixture validation error in {rel_path}: {message}", file=sys.stderr)
        return 1

    print(f"Verified {json_checked} JSON fixtures and {xml_checked} well-formed TTML fixtures.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
