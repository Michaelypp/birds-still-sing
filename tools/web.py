"""The browser version and the Unity version share their words, melodies, shapes and sounds. They live in the Unity project.
After a change in unity/Assets/BirdsStillSing/Data, bring it into the browser version:

  python3 tools/web.py             words, and the fonts cut down to the characters in use
  python3 tools/web.py --shapes    only the shapes
  python3 tools/web.py --all       everything, sounds as well (needs ffmpeg)

pip install fonttools brotli numpy"""
import base64, glob, json, os, shutil, struct, subprocess, sys, zlib

import numpy as np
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
    for name in ('kai', 'song', 'hei', 'kai-more'):
        font = TTFont(f'{DATA}/{name.split("-")[0]}.ttf')
        have = font.getBestCmap()
        # kai-more: all the other Chinese characters, for what players write themselves
        want = {c for c in have if c >= 0x2E80} - chars if '-' in name else chars
        o = subset.Options()
        o.layout_features = ['kern', 'liga', 'palt', 'vert']
        o.name_IDs = ['*']
        o.notdef_outline = True
        o.hinting = False
        s = subset.Subsetter(o)
        s.populate(unicodes=want)
        s.subset(font)
        font.flavor = 'woff2'
        font.save(f'{OUT}/{name}.woff2')
        missing = ''.join(chr(c) for c in sorted(want) if c not in have)
        print(f'{name}: {os.path.getsize(f"{OUT}/{name}.woff2") // 1024} KB', f'· not in the font: {missing}' if missing else '')


def pack(name, blob):
    """binary as text, so that it can be hosted anywhere"""
    with open(f'{OUT}/{name}.json', 'w') as f:
        json.dump({'about': f'{name} as base64', 'base64': base64.b64encode(blob).decode()}, f)
    print(f'{name}: {len(blob) // 1024} KB')


def shapes():
    """differences from one point to the next, bytes of the same kind together, then zipped: a fifth of the size (js/unpack.js)"""
    for name in ('meshes', 'sets'):
        with open(f'{DATA}/{name}.bytes', 'rb') as f:
            b = f.read()
        o, head, out = 8, [], bytearray()
        even = lambda n: (n + 3) & ~3
        two = lambda v: (v & 255).astype(np.uint8).tobytes() + (v >> 8 & 255).astype(np.uint8).tobytes()
        for _ in range(struct.unpack_from('<I', b, 4)[0]):
            title = b[o + 1 : o + 1 + b[o]].decode()
            o += 1 + b[o]
            scale, nv, ni = struct.unpack_from('<fII', b, o)
            o = even(o + 12)
            p = np.frombuffer(b, '<i2', nv * 3, o).reshape(-1, 3).astype(np.int32)
            o = even(o + nv * 6)
            n = np.frombuffer(b, np.uint8, nv * 3, o).reshape(-1, 3)
            o = even(o + nv * 3)
            c = np.frombuffer(b, np.uint8, nv * 4, o).reshape(-1, 4).astype(np.int32)
            o += nv * 4
            big = nv > 65535
            i = np.frombuffer(b, '<u4' if big else '<u2', ni, o).astype(np.int64)
            o = even(o + ni * (4 if big else 2))
            head.append([title, scale, nv, ni])
            for a in range(3):
                d = np.diff(p[:, a], prepend=0)
                d = (d + 32768 & 65535) - 32768
                out += two((d << 1 ^ d >> 31) & 65535)
            for a in range(3):
                out += n[:, a].tobytes()
            for a in range(4):
                out += (np.diff(c[:, a], prepend=0) & 255).astype(np.uint8).tobytes()
            top = np.maximum.accumulate(np.concatenate([[0], i[:-1] + 1]))  # one more than the highest number so far
            out += two(top - i)
            if big:
                out += (top - i >> 16).astype(np.uint8).tobytes()
        h = json.dumps(head).encode()
        pack(name, zlib.compress(struct.pack('<I', len(h)) + h + bytes(out), 9))


def sounds():
    index, blob = [], b''
    for f in sorted(glob.glob(f'{DATA}/Sounds/*.wav')):
        mp3 = subprocess.run(['ffmpeg', '-v', 'error', '-i', f, '-c:a', 'libmp3lame', '-b:a', '96k', '-ac', '1', '-f', 'mp3', '-'], check=True, capture_output=True).stdout
        index.append([os.path.basename(f)[:-4], len(blob), len(mp3)])
        blob += mp3
    head = json.dumps(index).encode()
    pack('sounds', struct.pack('<I', len(head)) + head + blob)


if __name__ == '__main__':
    if '--shapes' in sys.argv:
        shapes()
        sys.exit()
    words()
    fonts()
    if '--all' in sys.argv:
        shapes()
        sounds()
