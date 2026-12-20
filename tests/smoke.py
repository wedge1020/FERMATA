#!/usr/bin/env python3
import os
from pathlib import Path
import subprocess
import sys
import tempfile

ROOT = Path(__file__).resolve().parent.parent
SIM = os.environ.get("V32SIM", "v32sim")
CART = Path(os.environ.get("FERMATA_CART", "bin/Fermata.v32"))
if not CART.is_absolute():
    CART = ROOT / CART


def run(input_script, frames):
    with tempfile.TemporaryDirectory(prefix="fermata-smoke-") as work:
        result = subprocess.run(
            [SIM, "-r", "-q", "--fast", "-x", f"--max-frames={frames}", "--console",
             f"--input={input_script}", str(CART)],
            cwd=work, stdin=subprocess.DEVNULL, capture_output=True, text=True)
    sys.stdout.write(result.stdout)
    sys.stderr.write(result.stderr)
    if result.returncode not in (0, 2):
        raise RuntimeError(f"v32sim exited with {result.returncode}")
    return result.stdout


def expect(output, text):
    if text not in output:
        raise RuntimeError(f"missing expected output: {text}")


def main():
    if not CART.is_file():
        raise RuntimeError(f"cartridge not found: {CART}; build it first or set FERMATA_CART")
    play = run("RIGHT@5-55,X@60,R@65,X@70,RIGHT@75-105,X@110,RIGHT@115-195", 240)
    expect(play, "FERMATA slice: stones 3/3 hits 0 weapon 1 music True")
    start = run("START@50", 100)
    expect(start, "FERMATA slice: stones 0/3 hits 0 weapon 0 music True")
    air_slam = run("RIGHT@5-55,R@56,A@60,X@65,START@100", 140)
    expect(air_slam, "FERMATA slice: stones 1/3 hits 0 weapon 1 music True")
    print("FERMATA smoke tests passed")


if __name__ == "__main__":
    try:
        main()
    except RuntimeError as error:
        print(f"FAIL: {error}", file=sys.stderr)
        sys.exit(1)
