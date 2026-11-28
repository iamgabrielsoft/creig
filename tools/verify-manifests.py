import json
import os
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
APP_DIR = os.path.join(ROOT, "src", "CreigPlay")
MANIFESTS_DIR = os.path.join(APP_DIR, "Assets", "Manifests")


def check_path(rel_path: str, manifest_name: str, missing: list[str]) -> None:
    full_path = os.path.join(APP_DIR, rel_path)
    if not os.path.isfile(full_path):
        missing.append(f"{manifest_name}: {rel_path}")


def main() -> int:
    missing: list[str] = []

    with open(os.path.join(MANIFESTS_DIR, "icon-manifest.json"), encoding="utf-8") as fh:
        icons = json.load(fh)
    base = icons["basePath"]
    for icon in icons["icons"]:
        check_path(os.path.join(base, icon), "icon-manifest.json", missing)

    with open(os.path.join(MANIFESTS_DIR, "theme-preview-manifest.json"), encoding="utf-8") as fh:
        themes = json.load(fh)
    for item in themes["themes"]:
        check_path(item["dictionary"], "theme-preview-manifest.json", missing)
        check_path(item["preview"], "theme-preview-manifest.json", missing)

    with open(os.path.join(MANIFESTS_DIR, "brand-manifest.json"), encoding="utf-8") as fh:
        brand = json.load(fh)
    for key in ("mark", "wordmark", "monochrome", "banner"):
        check_path(brand["assets"][key], "brand-manifest.json", missing)
    for badge in brand["assets"]["badges"]:
        check_path(badge, "brand-manifest.json", missing)

    with open(os.path.join(MANIFESTS_DIR, "tray-states-manifest.json"), encoding="utf-8") as fh:
        tray = json.load(fh)
    for state in tray["states"]:
        check_path(state["icon"], "tray-states-manifest.json", missing)

    if missing:
        for item in missing:
            print(f"Missing asset reference: {item}", file=sys.stderr)
        return 1

    print("Verified all asset manifest references.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
