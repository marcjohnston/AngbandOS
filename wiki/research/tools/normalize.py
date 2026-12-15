"""Generate research Markdown from archived source records. Requires pandoc."""
import hashlib
import json
import re
import subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
REGISTRY = ROOT / "registry/sources.json"
FORBIDDEN = re.compile(r"cthangband", re.I)
APPROVED_SUBSTITUTIONS = {"AOS-0438", "AOS-0440"}

def sha(text):
    return hashlib.sha256(text.encode("utf-8")).hexdigest()

def main():
    registry = json.loads(REGISTRY.read_text(encoding="utf-8"))
    archives = {}
    report = []
    for source in registry["sources"]:
        if source["disposition"].startswith("excluded"):
            source["normalization"] = "excluded"
            continue
        path = ROOT / source["archive"]
        if path not in archives:
            archives[path] = json.loads(path.read_text(encoding="utf-8"))["documents"]
        locator = source["locator"]
        legacy = source["type"] == "legacy-wiki"
        record = next(d for d in archives[path] if (d["id"] == locator["wordpress_id"] if legacy else d["path"] == locator["path"]))
        original = record["content"]
        source["sha256"] = sha(original)
        entry = {"source_id": source["id"], "warnings": [], "substitutions": 0}
        text = original
        if source["id"] in APPROVED_SUBSTITUTIONS:
            text, entry["substitutions"] = FORBIDDEN.subn("AngbandOS", text)
        if FORBIDDEN.search(text) or FORBIDDEN.search(source["title"]):
            source["normalization"] = "blocked-terminology"
            report.append(entry)
            continue
        # Do not publish unreviewed third-party legacy text in the generated corpus.
        if legacy and source.get("license") == "unverified":
            source["normalization"] = "blocked-rights-review"
            report.append(entry)
            continue
        result = subprocess.run(["pandoc", "--from", "html" if legacy else "rst", "--to", "gfm", "--wrap=none"], input=text, text=True, encoding="utf-8", capture_output=True, check=True)
        if result.stderr:
            entry["warnings"].append(result.stderr.strip())
        metadata = {"source_id": source["id"], "title": source["title"], "source_type": source["type"], "retrieved": source["retrieved"], "verification_status": "unverified"}
        header = "---\n" + "\n".join(k + ": " + json.dumps(v, ensure_ascii=False) for k,v in metadata.items()) + "\n---\n\n"
        body = header + result.stdout
        if FORBIDDEN.search(body):
            source["normalization"] = "blocked-terminology"
            report.append(entry)
            continue
        slug = re.sub(r"[^a-z0-9]+", "-", source["title"].lower()).strip("-")
        dest = path.parent.parent / "normalized" / (source["id"].lower() + "-" + slug + ".md")
        dest.parent.mkdir(parents=True, exist_ok=True)
        dest.write_bytes(body.encode("utf-8"))
        source["normalized_path"] = dest.relative_to(ROOT).as_posix()
        source["normalized_sha256"] = sha(body)
        source["normalization"] = "converted-review-pending"
        report.append(entry)
    REGISTRY.write_text(json.dumps(registry, indent=2, ensure_ascii=False)+"\n", encoding="utf-8")
    dest = ROOT / "reports/normalization.json"
    dest.parent.mkdir(parents=True, exist_ok=True)
    dest.write_text(json.dumps(report, indent=2, ensure_ascii=False)+"\n", encoding="utf-8")

if __name__ == "__main__":
    main()
