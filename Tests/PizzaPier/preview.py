#!/usr/bin/env python3
"""Build and exercise a separate, local-only desktop preview. No changes to the host sources."""
import argparse
import hashlib
import os
from pathlib import Path
import shutil
import subprocess
import sys
import uuid

ROOT = Path(__file__).resolve().parents[2]
WORK = ROOT / ".local" / "PizzaPierExpansionPreview"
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
                (scenario == "campaign" || scenario == "handoff" || scenario == "races" || scenario == "gallery" || scenario == "boardwalk" ||
                 scenario == "family" || scenario == "coop" || scenario == "profile" || scenario == "expansion"))
            {
                yield return PizzaWalk(index,scenario);
                yield break;
            }"""
    (WORK / TRIAL).write_text(change((ROOT / TRIAL).read_text(), start, start + route))
    shutil.copyfile(Path(__file__).with_name("Walkthrough.cs.txt"), WORK / TRIAL.with_name("PizzaWalk.cs"))
    shutil.copyfile(Path(__file__).with_name("FamilyWalk.cs.txt"), WORK / TRIAL.with_name("PizzaFamily.cs"))
    shutil.copyfile(Path(__file__).with_name("PizzaFrameProbe.cs.txt"), WORK / TRIAL.with_name("PizzaFrameProbe.cs"))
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
    digest.update(Path(__file__).with_name("Walkthrough.cs.txt").read_bytes())
    digest.update(Path(__file__).with_name("FamilyWalk.cs.txt").read_bytes())
    digest.update(Path(__file__).with_name("PizzaFrameProbe.cs.txt").read_bytes())
    digest.update(Path(__file__).read_bytes())
    digest.update((ROOT / TRIAL).read_bytes())
    digest.update((ROOT / "Assets/DotyArcade/Core/Catalog/Catalog.g.cs").read_bytes())
    settings = (WORK / SETTINGS).read_text()
    if VENDOR not in settings or BUNDLE not in settings:
        raise ValueError("Preview is missing its desktop storage identity.")
    return digest.hexdigest()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("task", choices=["prepare", "build", "campaign", "handoff", "races", "gallery", "boardwalk", "family", "coop", "profile", "expansion", "module"])
    parser.add_argument("--timing", action="store_true", help="Measure frame intervals in the preview only")
    parser.add_argument("--no-app-nap", action="store_true", help="Pass -NSAppSleepDisabled YES for this Mac test only")
    parser.add_argument("--clips", action="store_true", help="Record short, game-only clips in the trial folder")
    parser.add_argument("--width", type=int, default=1440)
    parser.add_argument("--height", type=int, default=810)
    args = parser.parse_args()
    if args.no_app_nap and (PLATFORM != "mac" or args.task in ("prepare", "build")):
        parser.error("--no-app-nap applies only when launching a Mac trial.")
    env = os.environ.copy()
    env.pop("PIZZA_PIER_RUN", None)
    env.pop("PIZZA_PIER_CLIPS", None)
    env.pop("PIZZA_PIER_TIMING", None)
    if args.timing or args.task == "profile":
        env["PIZZA_PIER_TIMING"] = "1"
    if args.clips:
        if args.task not in ("campaign", "boardwalk", "coop", "expansion"):
            raise SystemExit("Clips are available for campaign, boardwalk, coop and expansion.")
        env["PIZZA_PIER_CLIPS"] = "1"

    def arcade(*params):
        subprocess.run([sys.executable, "Scripts/arcade.py", *params], cwd=WORK, env=env, check=True)

    stamp = WORK / ("pizza-pier." + PLATFORM + ".built")
    if args.task in ("prepare", "build"):
        prepare()
        arcade("check")
        if args.task == "build":
            stamp.write_text("building")
            arcade(PLATFORM)
            report = (WORK / "Logs" / (PLATFORM + ".log")).read_text(errors="replace")
            if "Shader error" in report or "error CS" in report:
                raise SystemExit("Inspect preview build errors before launching.")
            stamp.write_text(verify())
    else:
        if not stamp.is_file() or verify() != stamp.read_text():
            raise SystemExit("Build this version of the game and walkthrough first.")
        previous = set((WORK / "Artifacts").glob("*-module-*"))
        if args.task != "module":
            env["PIZZA_PIER_RUN"] = args.task
        if args.task == "boardwalk" or args.no_app_nap:
            # Keep all player inspection and isolation for the full run, which can exceed
            # the standard 350 seconds, or for comparing the Mac process launch option.
            if not 640 <= args.width <= 5120 or not 360 <= args.height <= 2880:
                raise ValueError("Choose a usable window size.")
            if PLATFORM == "mac":
                bundle = WORK / "Builds/Mac/Ayers Arcade.app/Contents"
                exe, data = bundle / "MacOS/Ayers Arcade", bundle / "Resources/Data"
            else:
                exe, data = WORK / "Builds/Windows/Ayers Arcade.exe", WORK / "Builds/Windows/Ayers Arcade_Data"
            subprocess.run([sys.executable, "Scripts/player_check.py", str(data), "--development"],
                           cwd=WORK, env=env, check=True)
            token = uuid.uuid4().hex
            name = f"{PLATFORM}-module-{args.task}-{token[:10]}"
            output = WORK / "Artifacts" / name
            output.mkdir(parents=True, exist_ok=False)
            print("Pizza Pier", args.task, "trial at", output, flush=True)
            options = ["-NSAppSleepDisabled", "YES"] if args.no_app_nap else []
            timeout = 3600 if args.task == "boardwalk" else 350
            subprocess.run([str(exe), *options, "-screen-fullscreen", "0", "-screen-width", str(args.width),
                            "-screen-height", str(args.height), "-logFile", str(WORK / "Logs" / (name + ".log")),
                            "-dotyTest", "module", "-dotyOutput", str(output), "-dotyUpdateId", token,
                            "-dotyGame", "pizza-pier"], env=env, cwd=WORK, check=True, timeout=timeout)
            report = (output / "trial.txt").read_text()
            print(report[-1300:])
            if not report.rstrip().endswith("RESULT PASS errors 0"):
                raise SystemExit(f"{args.task} trial incomplete.")
        else:
            arcade("player", "module", "--id", "pizza-pier", "--width", str(args.width), "--height", str(args.height))
        created = set((WORK / "Artifacts").glob("*-module-*")) - previous
        marker = "PASS Module entry" if args.task == "module" else "PASS Pizza Pier " + args.task
        if len(created) != 1 or marker not in (next(iter(created)) / "trial.txt").read_text():
            raise SystemExit(f"Expected exactly one completed {args.task} walkthrough.")


if __name__ == "__main__":
    main()
