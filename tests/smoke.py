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

UNLOCK = (
    "RIGHT@5-55,X@60,RIGHT@65-85,X@90,RIGHT@95-110,X@115,"
    "RIGHT@120-170,X@175,X@188,X@201,X@214,X@227,X@240"
)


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


def expect_summary(output, first, second):
    expect(output, "FERMATA slice: " + first)
    expect(output, second)


def main():
    if not CART.is_file():
        raise RuntimeError(f"cartridge not found: {CART}; build it first or set FERMATA_CART")

    play = run(UNLOCK + ",RIGHT@245-285", 320)
    expect_summary(play, "stones 3/3 boss 0 hits 0",
                   "attacks 1 slams 0 weapon 1 unlocked True music True")

    start = run("R@20,START@50", 100)
    expect_summary(start, "stones 0/3 boss 6 hits 0",
                   "attacks 0 slams 0 weapon 0 unlocked False music True")

    air_slam = run(UNLOCK + ",A@250,X@255,RIGHT@270-310", 350)
    expect_summary(air_slam, "stones 3/3 boss 0 hits 0",
                   "attacks 1 slams 1 weapon 1 unlocked True music True")

    slam = run("RIGHT@30-50,START@260", 300)
    expect_summary(slam, "stones 0/3 boss 6 hits 1",
                   "attacks 1 slams 0 weapon 0 unlocked False music True")

    shock = run("START@430", 480)
    expect_summary(shock, "stones 0/3 boss 6 hits 1",
                   "attacks 3 slams 0 weapon 0 unlocked False music True")

    debris = run("RIGHT@5-145,RIGHT@430-439,START@550", 600)
    expect_summary(debris, "stones 0/3 boss 6 hits 2",
                   "attacks 4 slams 0 weapon 0 unlocked False music True")

    print("FERMATA smoke tests passed")


if __name__ == "__main__":
    try:
        main()
    except RuntimeError as error:
        print(f"FAIL: {error}", file=sys.stderr)
        sys.exit(1)
