import json
import os
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
RESOURCES_DIR = os.path.join(ROOT, "src", "CreigPlay.Localization", "Resources")


def main() -> int:
    canonical_path = os.path.join(RESOURCES_DIR, "en-US.json")
    with open(canonical_path, encoding="utf-8") as fh:
        canonical = json.load(fh)

    canonical_keys = set(canonical.keys())
    errors = []
    checked = 0

    for filename in sorted(os.listdir(RESOURCES_DIR)):
        if not filename.endswith(".json"):
            continue
        checked += 1
        full_path = os.path.join(RESOURCES_DIR, filename)
        with open(full_path, encoding="utf-8") as fh:
            data = json.load(fh)

        keys = set(data.keys())
        missing = sorted(canonical_keys - keys)
        extra = sorted(keys - canonical_keys)
        empty = sorted(k for k, v in data.items() if not isinstance(v, str) or not v.strip())

        if missing or extra or empty:
            errors.append((filename, missing, extra, empty))

    if errors:
        for filename, missing, extra, empty in errors:
            print(f"Locale error in {filename}: missing={missing} extra={extra} empty={empty}", file=sys.stderr)
        return 1

    print(f"Verified {checked} locale files ({len(canonical_keys)} keys each).")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
