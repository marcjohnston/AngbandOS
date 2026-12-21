#!/usr/bin/env python3
"""Verify this starter's source revision, symbol declaration lines, and method/property signatures."""
import json
import re
import subprocess
import sys
from pathlib import Path
root=Path(sys.argv[1]).resolve()
entries=json.loads(Path(sys.argv[2]).read_text())
pin=subprocess.check_output(["git","-C",str(root),"rev-parse","HEAD"],text=True).strip()
def normalize(s):
    return re.sub(r"\s+","",s).rstrip(";")
for entry in entries:
    assert entry["sourceRevision"]==pin, (entry["title"], "wrong source revision")
    for path,line,_ in entry["source"]:
        file=root/path
        assert file.resolve().is_relative_to(root)
        assert 1<=line<=len(file.read_text(encoding="utf-8-sig").splitlines())
    path,line,_=entry["source"][0]
    lines=(root/path).read_text(encoding="utf-8-sig").splitlines()
    assert re.search(r"\b(?:class|interface)\s+"+re.escape(entry["title"])+r"\b",lines[line-1]), entry["title"]
    for member in entry["members"]:
        offset=member["line"]-1
        expect=normalize(member["signature"])
        candidate=normalize("\n".join(lines[offset:offset+5]))
        equivalents=[expect]
        if expect.endswith("{get;}"):
            equivalents.append(expect.removesuffix("{get;}")+"{get{")
        assert any(candidate.startswith(form) for form in equivalents), (entry["title"], member["name"], member["line"], lines[offset])
print(f"Source-checked {len(entries)} types and {sum(len(e['members']) for e in entries)} member signatures at {pin}.")

