import os
import sys
import xml.etree.ElementTree as ET

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC_DIR = os.path.join(ROOT, "src")


def main() -> int:
    checked = 0
    errors = []

    for dirpath, dirnames, filenames in os.walk(SRC_DIR):
        dirnames[:] = [d for d in dirnames if d not in ("bin", "obj")]
        for filename in sorted(filenames):
            if not filename.endswith((".xaml", ".svg")):
                continue
            checked += 1
            path = os.path.join(dirpath, filename)
            try:
                ET.parse(path)
            except ET.ParseError as exc:
                errors.append((os.path.relpath(path, ROOT), str(exc)))

    if errors:
        for rel_path, message in errors:
            print(f"XML parse error in {rel_path}: {message}", file=sys.stderr)
        return 1

    print(f"Verified {checked} XAML and SVG files.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
