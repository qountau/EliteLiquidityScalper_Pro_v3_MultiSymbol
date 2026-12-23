#!/usr/bin/env python3
"""Duplicate-member / partial-pairing audit for the multi-file cBot (D6 gate).

static_check.py resolves names but does not check member UNIQUENESS. A
`partial void X(...);` defining declaration plus a same-signature
`private void X(...)` definition in the same partial class is CS0111
(Type already defines a member) - the compiler does NOT merge them (an
implementing declaration must itself carry `partial`).

Checks (multi-file tree, amalgam excluded):
  1. PDEF + non-partial DEF with the same name AND arity  -> CS0111 risk.
     (Same name but different arity, or different param TYPES with the
     same arity, are legal overloads - arity matches are reported for
     manual type review.)
  2. Duplicate non-partial DEFs with the same name+arity  -> CS0111 risk
     (same-file overloads with different types are legal - review).
  3. Multiple PDEFs for one name                          -> CS0756.

Usage: python3 tools/dup_audit.py
Exit 0 = clean. D6 baseline: 0 (after the SR-044 repairs:
PortfolioPass + DetectAllCandidates `private void` -> `partial void`,
SMC15_OnZoneCreated seam aligned to SMC15_DIR with `partial void` impl).
"""
import re
import subprocess
import pathlib
import sys

ROOT = pathlib.Path("ctrader/EliteLiquidityScalper")

# Manually type-reviewed: legal overloads (param TYPES differ), not CS0111.
# name -> set of arity-ok entries "file:arity".
REVIEWED_OK = {
    "Clamp": {"MqlCompat.cs:3"},          # (double..),(int..),(long..) overloads
    "MathAbs": {"MqlCompat.cs:1"},        # double/int/long overloads
    "MathMax": {"MqlCompat.cs:2"},        # double/int/long overloads
    "MathMin": {"MqlCompat.cs:2"},        # double/int/long overloads
    # NOTE: SMC15_OnZoneCreated was excepted here during D6 recon as a
    # legal int-vs-enum overload; SR-044 repair aligned the seam to
    # SMC15_DIR and made the DEF the `partial void` impl, so the pair
    # no longer trips this audit at all. Entry removed 2026-12-23.
}


def main():
    # AUDIT repair: was `git ls-files` (tracked files only) - new untracked
    # files were invisible, which is how the D6 CEG_Cell/SYN_AnyLive twins
    # shipped as "dup 0". Scan the working tree instead (ROOT excludes the
    # amalgam by construction; belt-and-braces name filter below).
    files = [str(f) for f in sorted(ROOT.rglob("*.cs"))
             if f.name != "EliteLiquidityScalperProV3.cBot.cs"]
    kinds = {}
    for f in files:
        t = pathlib.Path(f).read_text()
        t = re.sub(r'/\*.*?\*/', ' ', t, flags=re.S)
        t = re.sub(r'//[^\n]*', ' ', t)
        t = re.sub(r'"(?:\\.|[^"\\])*"', '""', t)
        t = re.sub(r"'(?:\\.|[^'\\])*'", "''", t)
        short = f.split("/")[-1]
        for m in re.finditer(
                r'\bpartial\s+(?:void|[\w<>\[\]\?]+)\s+(\w+)\s*\(([^;{}]*)\)\s*([;{])', t):
            name, args, term = m.group(1), m.group(2), m.group(3)
            ar = 0 if args.strip() == "" else args.count(',') + 1
            kinds.setdefault(name, []).append(
                ("PDEF" if term == ";" else "PIMPL", short, ar))
        for m in re.finditer(
                r'\b(?:private|public|internal|protected)\s+'
                r'(?:static\s+|virtual\s+|override\s+|sealed\s+|new\s+|async\s+)*'
                r'(?:void|[\w<>\[\]\?\.]+)\s+(\w+)\s*\(([^;{}]*)\)\s*\{', t):
            name, args = m.group(1), m.group(2)
            ar = 0 if args.strip() == "" else args.count(',') + 1
            kinds.setdefault(name, []).append(("DEF", short, ar))
    issues = []
    for name, occ in sorted(kinds.items()):
        par = sorted(set(a for k, f, a in occ if k == "PDEF"))
        defs = [(f, a) for k, f, a in occ if k == "DEF"]
        for (f, a) in defs:
            if a in par and f"{f}:{a}" not in REVIEWED_OK.get(name, set()):
                issues.append(
                    f"CS0111: {name}/{a}: partial decl + non-partial DEF at {f} "
                    f"(implementing decl must itself carry `partial`)")
    for name, occ in sorted(kinds.items()):
        defs = [(f, a) for k, f, a in occ if k == "DEF"]
        seen = {}
        for (f, a) in defs:
            seen.setdefault(a, []).append(f)
        for a, fl in seen.items():
            if len(fl) <= 1:
                continue
            if len(set(fl)) > 1:
                issues.append(
                    f"CS0111: {name}/{a} defined in {sorted(set(fl))}")
            elif f"{fl[0]}:{a}" not in REVIEWED_OK.get(name, set()):
                issues.append(
                    f"REVIEW: {name}/{a} {len(fl)}x in {fl[0]} "
                    f"(legal iff param types differ - add to REVIEWED_OK once verified)")
    for name, occ in sorted(kinds.items()):
        p = [(f, a) for k, f, a in occ if k == "PDEF"]
        if len(p) > 1:
            issues.append(f"CS0756: {name} has {len(p)} defining declarations: {p}")
    for e in sorted(set(issues)):
        print(e)
    print(f"--- {len(set(issues))} issue(s) ---")
    return 1 if issues else 0


if __name__ == '__main__':
    sys.exit(main())
