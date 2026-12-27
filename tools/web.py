"""The browser version and the Unity version share their words, melodies, shapes and sounds. They live in the Unity project.
After a change in unity/Assets/BirdsStillSing/Data, bring it into the browser version:

  python3 tools/web.py          words, and the fonts cut down to the characters in use
  python3 tools/web.py --all    shapes and sounds as well (needs ffmpeg)

pip install fonttools brotli"""
import base64, glob, json, os, shutil, struct, subprocess, sys
from fontTools import subset
from fontTools.ttLib import TTFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DATA = os.path.join(ROOT, 'unity/Assets/BirdsStillSing/Data')
OUT = os.path.join(ROOT, 'assets')


def read(path):
    with open(path, encoding='utf8') as f:
        return f.read()


def words():
    json.loads(read(f'{DATA}/content.json'))  # says in which line, if a comma or a quote is missing
    shutil.copyfile(f'{DATA}/content.json', f'{OUT}/content.json')


def fonts():
    text = read(f'{OUT}/content.json') + read(f'{ROOT}/index.html') + ''.join(read(f) for f in glob.glob(f'{ROOT}/js/*.js'))
    chars = {ord(c) for c in text if ord(c) >= 32} | set(range(32, 127)) | {ord(c) for c in '·—–…“”‘’「」『』，。！？：；、（）《》←→↓↑×％０１２３４５６７８９一二三四五六七八九十▇é▲▼'}
    chars.discard(ord('☰'))  # the menu button, drawn by the system's own font
    for name in ('kai', 'song', 'hei'):
        font = TTFont(f'{DATA}/{name}.ttf')
        have = font.getBestCmap()
        o = subset.Options()
        o.layout_features = ['kern', 'liga', 'palt', 'vert']
        o.name_IDs = ['*']
        o.notdef_outline = True
        o.hinting = False
        s = subset.Subsetter(o)
        s.populate(unicodes=chars)
        s.subset(font)
        font.flavor = 'woff2'
        font.save(f'{OUT}/{name}.woff2')
        missing = ''.join(chr(c) for c in sorted(chars) if c not in have)
        print(f'{name}: {os.path.getsize(f"{OUT}/{name}.woff2") // 1024} KB', f'· not in the font: {missing}' if missing else '')


def pack(name, blob):
    """binary as text, so that it can be hosted anywhere"""
    with open(f'{OUT}/{name}.json', 'w') as f:
        json.dump({'about': f'{name} as base64', 'base64': base64.b64encode(blob).decode()}, f)
    print(f'{name}: {len(blob) // 1024} KB')


def shapes():
    with open(f'{DATA}/meshes.bytes', 'rb') as f:
        pack('meshes', f.read())


def sounds():
    index, blob = [], b''
    for f in sorted(glob.glob(f'{DATA}/Sounds/*.wav')):
        mp3 = subprocess.run(['ffmpeg', '-v', 'error', '-i', f, '-c:a', 'libmp3lame', '-b:a', '96k', '-ac', '1', '-f', 'mp3', '-'], check=True, capture_output=True).stdout
        index.append([os.path.basename(f)[:-4], len(blob), len(mp3)])
        blob += mp3
    head = json.dumps(index).encode()
    pack('sounds', struct.pack('<I', len(head)) + head + blob)


if __name__ == '__main__':
    words()
    fonts()
    if '--all' in sys.argv:
        shapes()
        sounds()
