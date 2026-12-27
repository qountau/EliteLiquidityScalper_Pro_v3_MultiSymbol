#!/usr/bin/env python3
"""One-shot SR-056 port: apply the v5.03-vs-amalgam hunks back into the tree.

Reads v503.diff.tmp (unified diff, v5.03 LEFT vs current amalgam RIGHT):
  '-' lines = v5.03 text (TARGET), '+' lines = current tree text (SOURCE).
Strips the amalgam's 4-space body indent, requires each old-block to occur
EXACTLY ONCE in its tree file, then replaces. Any ambiguity aborts loudly.
"""
import pathlib, re, sys

ROOT = pathlib.Path("ctrader/EliteLiquidityScalper")
DIFF = pathlib.Path("v503.diff.tmp")

HUNK_FILE = {
    4004: "MqlCompat.cs", 4021: "MqlCompat.cs",
    4197: "RobotShell.cs", 4221: "RobotShell.cs", 4303: "RobotShell.cs", 4313: "RobotShell.cs",
    5691: "Engines/BarPassEngine.cs",
    5985: "Engines/CtxStatsEngine.cs",
    6300: "Engines/D4State.cs",
    8050: "Engines/ExecEngine.cs", 8096: "Engines/ExecEngine.cs", 8173: "Engines/ExecEngine.cs",
    9177: "Engines/ExecEngine.cs", 9189: "Engines/ExecEngine.cs", 9216: "Engines/ExecEngine.cs",
    9222: "Engines/ExecEngine.cs", 9632: "Engines/ExecEngine.cs",
    11819: "Engines/IFVGEngine.cs", 11897: "Engines/IFVGEngine.cs",
    12527: "Engines/LedgerEngine.cs", 12661: "Engines/LedgerEngine.cs",
    16134: "Engines/SMC15Engine.cs",
    17723: "Engines/ScoreEngine.cs",
    19046: "Engines/TradingCoreEngine.cs", 19097: "Engines/TradingCoreEngine.cs",
    19361: "Engines/TradingCoreEngine.cs", 19426: "Engines/TradingCoreEngine.cs",
    20637: "Engines/VPEngine.cs", 20643: "Engines/VPEngine.cs", 20727: "Engines/VPEngine.cs",
    21503: "MarketData.cs",
}

def detree(amalgam_line: str) -> str:
    """Strip the amalgam's 4-space body indent (blank lines stay blank)."""
    if amalgam_line.startswith("    "):
        return amalgam_line[4:]
    assert amalgam_line == "", f"non-blank line without 4-space indent: {amalgam_line!r}"
    return ""

def main() -> None:
    hunks, cur = [], None
    for ln in DIFF.read_text(encoding="utf-8").splitlines():
        m = re.match(r"@@ -(\d+)", ln)
        if m:
            cur = {"start": int(m.group(1)), "raw": []}
            hunks.append(cur)
            continue
        if cur is None or ln.startswith(("---", "+++", "\\")):
            continue
        assert ln and ln[0] in " +-", f"bad diff line: {ln!r}"
        cur["raw"].append((ln[0], ln[1:]))

    SKIP = {24292}  # trailing-newline hunk only (builder always ends file with newline)
    unknown = [h["start"] for h in hunks if h["start"] not in HUNK_FILE and h["start"] not in SKIP]
    assert not unknown, f"unmapped hunks: {unknown}"
    code_hunks = [h for h in hunks if h["start"] in HUNK_FILE]
    assert len(code_hunks) == len(HUNK_FILE), f"expected {len(HUNK_FILE)} code hunks, got {len(code_hunks)}"
    for h in code_hunks:
        h["old"], h["new"] = [], []
        for prefix, content in h["raw"]:
            body = detree(content)
            if prefix == " ":
                h["old"].append(body); h["new"].append(body)
            elif prefix == "+":
                h["old"].append(body)
            else:
                h["new"].append(body)

    # group new/old blocks per file, apply sequentially with exactly-once guard
    by_file: dict[str, list] = {}
    for h in code_hunks:
        by_file.setdefault(HUNK_FILE[h["start"]], []).append(h)
    for rel, hs in sorted(by_file.items()):
        p = ROOT / rel
        text = p.read_text(encoding="utf-8")
        for h in hs:
            old = "\n".join(h["old"]) + "\n"
            new = "\n".join(h["new"]) + "\n"
            n = text.count(old)
            assert n == 1, f"{rel} @v503:{h['start']}: old-block occurs {n}x (need exactly 1)"
            text = text.replace(old, new, 1)
        p.write_text(text, encoding="utf-8")
        print(f"OK  {rel}: {len(hs)} hunk(s)")
    print(f"PORTED {len(code_hunks)} hunks across {len(by_file)} files")

if __name__ == "__main__":
    main()
