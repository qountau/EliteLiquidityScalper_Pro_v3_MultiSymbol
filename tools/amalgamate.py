#!/usr/bin/env python3
"""Amalgamate the multi-file cBot into ONE paste-ready .cs for cTrader.

- Concatenates ctrader/EliteLiquidityScalper/**/*.cs in dependency order.
- Dedups `using` directives to the file head.
- Strips nested `namespace EliteLiquidityScalper { ... }` wrappers into one.
- Output: ctrader/EliteLiquidityScalperProV3.cBot.cs (+ line count report).
"""
import pathlib, re

ROOT = pathlib.Path("ctrader/EliteLiquidityScalper")
OUT = pathlib.Path("ctrader/EliteLiquidityScalperProV3.cBot.cs")

ORDER = [
    "Parameters.Generated.cs", "Enums.Generated.cs", "BuiltinEnums.cs",
    "Constants.Generated.cs", "MqlCompat.cs", "RobotShell.cs",
]

def main():
    files = sorted(ROOT.rglob("*.cs"), key=lambda p: (ORDER.index(p.name) if p.name in ORDER else 100, str(p)))
    usings, bodies = [], []
    for f in files:
        text = f.read_text(encoding="utf-8")
        for m in re.finditer(r"^using\s+[^;]+;", text, re.M):
            if m.group(0) not in usings:
                usings.append(m.group(0))
        text = re.sub(r"^using\s+[^;]+;\s*", "", text, flags=re.M)
        # unwrap single namespace block
        m = re.search(r"namespace\s+EliteLiquidityScalper\s*\{(.*)\}\s*$", text, re.S)
        bodies.append((f, m.group(1) if m else text))
    L = []
    L.append("// " + "=" * 72)
    L.append("// EliteLiquidityScalper Pro v3 — cTrader Automate (ported from MT5 v501)")
    L.append("// SINGLE-FILE BUILD. Paste into a new cBot. Do not hand-edit.")
    L.append("// Source of truth: ctrader/EliteLiquidityScalper/ (multi-file).")
    L.append("// " + "=" * 72)
    L.extend(usings)
    L.append("")
    L.append("namespace EliteLiquidityScalper")
    L.append("{")
    for f, body in bodies:
        rel = f.relative_to(ROOT)
        L.append(f"    // ---- {rel} ----")
        L.extend(("    " + ln) if ln.strip() else "" for ln in body.strip("\n").split("\n"))
        L.append("")
    L.append("}")
    L.append("")
    OUT.write_text("\n".join(L), encoding="utf-8")
    print(f"amalgamated {len(files)} files -> {OUT} ({len(L)} lines)")

if __name__ == "__main__":
    main()
