# Read-only check of the repository: python tools/check-repository.py
# Needs only Python 3 and Git. Looks at the tracked files, so untracked private folders are not reported.
# The full build and the GPU tests need the installed game: docs/DEVELOPMENT.md.
import hashlib, re, subprocess, sys
from pathlib import Path
from urllib.parse import unquote
root = Path(__file__).resolve().parents[1]
files = subprocess.run(['git', '-C', str(root), 'ls-files', '-z'], check=True, capture_output=True).stdout.decode('utf-8').split('\0')
files = [f for f in files if f and (root/f).is_file()]
known = set(files) | {p.as_posix() for f in files for p in Path(f).parents}
fails = 0
def check(bad, what):
    global fails; bad = list(bad); fails += bool(bad); print('FAIL' if bad else 'PASS', what)
    for b in bad[:20]: print('     ', b)
data = {f: (root/f).read_bytes() for f in files}
TEXT = ('.md', '.cs', '.ps1', '.py', '.txt', '.config', '.csproj', '.props', '.hlsl', '.compute', '.shader', '.json', '.yml', '.cpp', '.csv', '.meta', '.asset', '.unity')
text, bad = {}, []
for f, b in data.items():
    if f.lower().endswith(TEXT) or f.startswith('.git') or f == '.editorconfig':
        try: text[f] = b.decode('utf-8-sig')
        except UnicodeDecodeError: bad.append(f)
check(bad, f'{len(text)} text files are UTF-8')

FORBIDDEN = re.compile(r'(^|/)(build|logs|backups|archive|obj|bin|Library|__pycache__)/|^docs/(reference|design/(Gift-Preview|design))/|\.(zip|dll|exe|pdb|cfg|log|pem|key|pfx|env)$', re.I)
check((f for f in files if FORBIDDEN.search(f)), 'no packages, binaries, logs, backups or private folders')
check((f'{f} {len(b)}' for f, b in data.items() if len(b) > 2_000_000), 'no file above 2 MB')
# The patterns are written so that this file does not match itself.
SECRET = re.compile(r'gh[opsu]_[A-Za-z0-9]{30,}|github_pat_\w{20,}|sk-[A-Za-z0-9-]{20,}|AKIA[0-9A-Z]{16}|BEGIN [A-Z ]*PRIVATE KEY|/refer{1,2}al/\w|\b7656119\d{10}\b|[A-Za-z]:[\\/]+Users[\\/]+(?!Public\b)\w+|[\w.+-]+@(?:gmail|outlook|hotmail|yahoo)\.\w+')
check((f'{f}: {m.group()[:12]}…' for f, t in text.items() for m in SECRET.finditer(t)), 'no tokens, private keys, account numbers, personal paths, addresses or referral links')

links = []
for f, t in text.items():
    # Reports and released texts are records: some name files of the predecessor project. They are not edited, so not checked.
    if not f.endswith('.md') or f.startswith('docs/research/GI_0_3') or f in ('docs/research/HDRP_RENDERING.md', 'docs/research/NATIVE_MOD_API.md') or re.match(r'releases/(stable|testing)/', f): continue
    for m in re.finditer(r'\]\(<?([^)\s>]+)>?\)|<img[^>]+src="([^"]+)"|<a[^>]+href="([^"]+)"', re.sub(r'```.*?```|`[^`\n]*`', '', t, flags=re.S)):
        u = unquote(next(g for g in m.groups() if g)).split('#')[0]
        if not u or re.match(r'\w+:', u): continue
        p = (root/f).parent.joinpath(u).resolve()
        try: r = p.relative_to(root).as_posix()
        except ValueError: r = None
        if r != '.' and r not in known and not u.endswith('.zip'): links.append(f'{f} -> {u}')
check(links, 'relative links and pictures of the current documents exist')

NAMED = ['README.md', 'AGENTS.md', 'CHANGELOG.md', 'CONTRIBUTING.md', 'SECURITY.md', 'PROJECT_STATUS.md', 'PROJECT_RESUME.md', 'AGENT_HANDOFF.md', 'docs/ARCHITECTURE.md', 'docs/DEVELOPMENT.md', 'docs/README.md']
check((f for f in NAMED if not re.search(r'(Project author|Projekto autorius)[^\n]{0,8}Ridas', text.get(f, ''))), 'main documents name the author Ridas')

bundle = 'src/shaders/prebuilt/phoenix_ultra_gi_shaders.bundle'
check([] if hashlib.sha256(data[bundle]).hexdigest().upper() == 'CBA7B912E6B96BFF7F063EAF2141A61E3CA87529589E27A66E3D1C08474999A1' else [bundle], 'prebuilt shader bundle is the released one')
version = re.search(r'<Version>([^<]+)', text['src/PhoenixGlobalIllumination.csproj']).group(1)
code = re.search(r'Version\s*=\s*"([^"]+)"', text['src/settings/ShareCode.cs']).group(1)
check([] if version == code and all(version in text[f] for f in ('src/mod.config', 'src/mod.public.config')) else [f'{version} {code}'], f'version {version} is the same in all sources')
project = text['src/PhoenixGlobalIllumination.csproj']
check([] if re.search(r'Compile Remove="diagnostics/\*\.cs;menu/LiveCard\.cs" Condition="\'\$\(Edition\)\'==\'Public\'"', project) else ['src/PhoenixGlobalIllumination.csproj'], 'Public Edition leaves out Live Tuning')
print(f'TOTAL files={len(files)} failures={fails}'); sys.exit(bool(fails))
