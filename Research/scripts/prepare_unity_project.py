"""Verify archived bytes, optionally restore research/tests into a NEW external Unity project."""
import argparse
import hashlib
import json
import pathlib
import shutil

ROOT = pathlib.Path(__file__).resolve().parents[2]
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--output', type=pathlib.Path, help='New external project directory; omit for verification only.')
args = parser.parse_args()
manifest = json.loads((ROOT/'Research/relocation-manifest.json').read_text(encoding='utf-8'))
for name, expected in manifest['files'].items():
    source = ROOT/'Research/unity'/name
    assert hashlib.sha256(source.read_bytes()).hexdigest() == expected, name
print('Archived file SHA-256 verified:', len(manifest['files']))
if args.output:
    output = args.output.resolve()
    if output.exists() or output.is_relative_to(ROOT) or ROOT.is_relative_to(output):
        raise SystemExit('Output must be a new directory outside this repository, not an ancestor.')
    output.mkdir(parents=True)
    for name in ('Assets', 'Packages', 'ProjectSettings'):
        shutil.copytree(ROOT/name, output/name)
    for name, expected in manifest['files'].items():
        destination = output/name
        if destination.exists():
            raise SystemExit('Refusing to overwrite: '+str(destination))
        destination.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(ROOT/'Research/unity'/name, destination)
        assert hashlib.sha256(destination.read_bytes()).hexdigest() == expected, name
    print('Prepared external project:', output)
    print('Unity 6000.3.3f1 required. No Unity compilation or tests were executed by this script.')
