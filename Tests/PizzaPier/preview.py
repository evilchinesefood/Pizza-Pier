#!/usr/bin/env python3
"""Build and exercise a separate, local-only desktop preview. No changes to the host sources."""
import argparse
import hashlib
import os
from pathlib import Path
import shutil
import subprocess
import sys

ROOT = Path(__file__).resolve().parents[2]
WORK = ROOT / ".local" / "PizzaPierPreview"
SETTINGS = Path("ProjectSettings/ProjectSettings.asset")
MODULE = Path("Assets/DotyArcade/Games/PizzaPier")
TRIAL = Path("Assets/DotyArcade/Runtime/Trials/ModuleTrial.cs")
BUNDLE = "com.dotyfamily.arcade.pizzapierpreview"
VENDOR = "Ayers Family Pizza Pier Preview"
PLATFORM = "windows" if sys.platform == "win32" else "mac"


def change(text, before, after):
    if text.count(before) != 1:
        raise ValueError("Host contract changed. Inspect " + before)
    return text.replace(before, after)


def prepare():
    # Never ingest another checkout's Library, Builds, test data or signing settings.
    if WORK.is_symlink() or WORK.resolve().parent != ROOT / ".local":
        raise ValueError("Preview must reside in this game's own working directory.")
    marker = WORK / "pizza-pier.preview"
    if WORK.exists() and not marker.is_file():
        raise ValueError("Another project already occupies the preview folder.")
    WORK.mkdir(exist_ok=True, parents=True)
    marker.write_text("Pizza Pier development copy\n")
    for folder in ("Assets", "Packages", "ProjectSettings", "Scripts", "Samples", "GameData"):
        shutil.copytree(ROOT / folder, WORK / folder, dirs_exist_ok=True,
                        ignore=shutil.ignore_patterns(".DS_Store", "__pycache__", "*.pyc", "*.log"))
    # The ordinary app shares player data with other desktop builds. Give the preview a
    # distinct company directory and bundle ID while retaining the Arcade name and UI.
    settings = (ROOT / SETTINGS).read_text()
    settings = change(settings, "  companyName: Ayers Family\n", "  companyName: " + VENDOR + "\n")
    settings = change(settings, "    Standalone: com.dotyfamily.arcade\n", "    Standalone: " + BUNDLE + "\n")
    (WORK / SETTINGS).write_text(settings)
    # Hook into the existing, opt-in virtual gamepad harness only in this secondary project.
    start = '            results.AppendLine("MODULE "+id+" / "+Catalog.Games[index].Content);'
    route = """
            if (id == "pizza-pier" && Environment.GetEnvironmentVariable("PIZZA_PIER_RUN") is string scenario &&
                (scenario == "campaign" || scenario == "handoff" || scenario == "races" || scenario == "gallery"))
            {
                yield return PizzaWalk(index,scenario);
                yield break;
            }"""
    (WORK / TRIAL).write_text(change((ROOT / TRIAL).read_text(), start, start + route))
    shutil.copyfile(Path(__file__).with_name("Walkthrough.cs.txt"), WORK / TRIAL.with_name("PizzaWalk.cs"))
    verify()


def verify():
    if not (WORK / "pizza-pier.preview").is_file():
        raise SystemExit("Build the desktop preview first.")
    source = {p.relative_to(ROOT) for p in (ROOT / MODULE).rglob("*") if p.is_file() and p.name != ".DS_Store"}
    copy = {p.relative_to(WORK) for p in (WORK / MODULE).rglob("*") if p.is_file() and p.name != ".DS_Store"}
    if source != copy:
        raise SystemExit(f"Preview file list differs: {source ^ copy}")
    digest = hashlib.sha256()
    for name in sorted(source):
        data = (ROOT / name).read_bytes()
        if data != (WORK / name).read_bytes():
            raise SystemExit(f"Rebuild to update {name}")
        digest.update(data)
    print("Identical module files:", len(source), "SHA-256", digest.hexdigest(), flush=True)
    settings = (WORK / SETTINGS).read_text()
    if VENDOR not in settings or BUNDLE not in settings:
        raise ValueError("Preview is missing its desktop storage identity.")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("task", choices=["prepare", "build", "campaign", "handoff", "races", "gallery", "module"])
    parser.add_argument("--width", type=int, default=1440)
    parser.add_argument("--height", type=int, default=810)
    args = parser.parse_args()
    env = os.environ.copy()
    env.pop("PIZZA_PIER_RUN", None)

    def arcade(*params):
        subprocess.run([sys.executable, "Scripts/arcade.py", *params], cwd=WORK, env=env, check=True)

    if args.task in ("prepare", "build"):
        prepare()
        arcade("check")
        if args.task == "build":
            arcade(PLATFORM)
            report = (WORK / "Logs" / (PLATFORM + ".log")).read_text(errors="replace")
            if "Shader error" in report or "error CS" in report:
                raise SystemExit("Inspect preview build errors before launching.")
            verify()
    else:
        verify()
        if args.task != "module":
            env["PIZZA_PIER_RUN"] = args.task
        arcade("player", "module", "--id", "pizza-pier", "--width", str(args.width), "--height", str(args.height))


if __name__ == "__main__":
    main()
