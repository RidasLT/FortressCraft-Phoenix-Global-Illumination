# Packages the tested build into releases/testing/v<version>/. Refuses an existing version. Never rebuilds or publishes anything.
# Usage from the project root: python -I tools/Package.py [--public] <log folder of this version> [more documents for extra/ ...]
#   needs <log>/tests/SUMMARY.txt (tests/Run-Tests.ps1) and <log>/gi/SUMMARY.txt (tests/shaders/RunGi.ps1).
#   --public packs the Steam Workshop edition into releases/testing/v<version>-public/. It also needs <log>/tests-public/SUMMARY.txt
#   (tests/Run-Tests.ps1 -Edition Public), takes its documents from docs/release/public/ and has no INSTALL.txt in the ZIP.
#   STATUS.md, CHANGELOG.md and the INSTALL.txt inside the ZIP come from docs/release/. The DLL must be the one that Run-Tests.ps1 built and checked.
import hashlib, json, re, shutil, sys, zipfile, xml.etree.ElementTree as ET
from pathlib import Path as P
root = P(__file__).resolve().parents[1]
ID = 'InferSSD.PhoenixGlobalIllumination'
public = '--public' in sys.argv; args = [a for a in sys.argv[1:] if a != '--public']
log = P(args[0]).resolve(); docs = root/'docs/release'/('public' if public else '')
suite = 'tests-public' if public else 'tests'
extra = {'tests-SUMMARY.txt': log/suite/'SUMMARY.txt', 'gi-SUMMARY.txt': log/'gi/SUMMARY.txt', **{P(a).name: P(a).resolve() for a in args[1:]}}
def sha(b): return hashlib.sha256(b).hexdigest().upper()
def h(p): return sha(p.read_bytes())
def text(p): return p.read_text(encoding='utf-8-sig')
def need(ok, why):
    if not ok: raise SystemExit('REFUSED: ' + why)

ver = re.search(r'<Version>([\d.]+)</Version>', text(root/'src/PhoenixGlobalIllumination.csproj')).group(1)
build = re.search(r'Build="(-d\d+)?"', text(root/'src/settings/ShareCode.cs')).group(1) or ''  # -d1, -d2 ... for diagnostic packages
need(f'Version="{ver}"' in text(root/'src/settings/ShareCode.cs'), 'version in ShareCode.cs')
need(not (public and build), 'a diagnostic build has no Public Edition')
short, ver = ver, ver + (build or '-public' * public)
for d in ('stable', 'testing'): need(not (root/'releases'/d/('v'+ver)).exists(), f'version {ver} exists in releases/{d}')
config = root/'src'/('mod.public.config' if public else 'mod.config'); cfg = ET.parse(config)
label = f'{short} Public Edition' if public else f'Version {ver} '
need(cfg.findtext('Id') == ID and cfg.findtext('Version') == '1' and label in cfg.findtext('Description') and cfg.findtext('Visability') == 'Private', 'mod.config identity or version')
need(len(cfg.findtext('Description').encode()) < 8000, 'the description is longer than Steam accepts')

# The shader bundle: pinned hash, and built from exactly the sources in this project.
pre = root/'src/shaders/prebuilt'; bundle = pre/'phoenix_ultra_gi_shaders.bundle'
m = json.loads(text(pre/'phoenix-build-manifest.json'))
need(h(bundle) == m['bundle.sha256'] and m['determinism.secondBuildIdentical'] == 'true', 'bundle hash')
for k, v in m.items():
    if k.startswith('source.sha256.Assets/'): need(h(root/'src/shaders'/k.split('Assets/')[1]) == v, 'shader source differs from the bundle: ' + k)
    if k.startswith('project.sha256.'): need(h(root/'tools/ShaderBuilder'/k.split('sha256.')[1]) == v, 'builder project differs: ' + k)
dll = root/'build/bin'/('PhoenixGlobalIllumination' + '-Public' * public)/'Release/netstandard2.1'/(ID + '.dll')
raw = dll.read_bytes()
need(m['bundle.sha256'].encode('utf-16le') in raw, 'the plugin does not pin this bundle')
newest = max(p.stat().st_mtime for p in (root/'src').rglob('*') if p.is_file() and p.suffix in ('.cs', '.csproj', '.config'))
need(dll.stat().st_mtime >= newest, 'a source is newer than the DLL: run tests/Run-Tests.ps1 again')
need(b'AI-Projects' not in raw and 'AI-Projects'.encode('utf-16le') not in raw, 'the DLL contains a local path')

need(('Public Edition'.encode('utf-16le') in raw) == public, 'the DLL is of the other edition')

t = text(log/suite/'SUMMARY.txt'); g = text(log/'gi/SUMMARY.txt')
need(h(dll) in t and 'edition : ' + ('Public' if public else 'Development') in t, 'the tests did not check this DLL')
for s in {suite, 'tests'}: need('FAILURES 0' in text(log/s/'SUMMARY.txt') and not re.search(r'fail=[1-9]', text(log/s/'SUMMARY.txt') + g), 'a test failed')
need(all(x in g for x in ('ACCEPTANCE pass=290 fail=0', 'DIAGNOSE TOTAL pass=23 fail=0', 'SHADERS pass=28 fail=0', 'TOTAL pass=153 fail=0', 'different from 0.3.13: 0')), 'GI regression incomplete')
need(len(re.findall(r'section \d+ exit=0', g)) == 21, 'GI scenes incomplete')
for f in ('STATUS.md', 'CHANGELOG.md'): need(short in text(docs/f), f + ' is not about this version')

for f in extra.values(): need(f.is_file(), 'missing ' + f.name)

payload = {f'{ID}/1/mod.config': config, f'{ID}/1/plugin_{ID}.dll': dll, f'{ID}/1/GI/{bundle.name}': bundle}
if not public: payload[f'{ID}/1/INSTALL.txt'] = docs/'INSTALL.txt'
out = root/'releases/testing'/('v'+ver); out.mkdir(parents=True)
z = out/f"Phoenix-Global-Illumination-{ver.replace('-public', '-Public')}.zip"
with zipfile.ZipFile(z, 'x', zipfile.ZIP_DEFLATED) as a:
    for n, f in payload.items(): a.write(f, n)
with zipfile.ZipFile(z) as a:
    need(a.testzip() is None and a.namelist() == list(payload) and all(sha(a.read(n)) == h(f) for n, f in payload.items()), 'ZIP content')
for f in ('STATUS.md', 'CHANGELOG.md'): shutil.copyfile(docs/f, out/f)
(out/'extra').mkdir()
for n, f in extra.items(): shutil.copyfile(f, out/'extra'/n)
(out/'SHA256SUMS.txt').write_text(''.join(f'{h(f)}  {n}\n' for n, f in {z.name: z, **payload}.items()), encoding='ascii', newline='\n')
for n, f in {z.name: z, **payload}.items(): print(h(f), f.stat().st_size, n)
