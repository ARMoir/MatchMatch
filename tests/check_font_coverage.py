import re
from pathlib import Path
from fontTools.ttLib import TTFont

root = Path(__file__).resolve().parents[1] / "MatchMatch"
source = (root / "MainActivity.cs").read_text(encoding="utf-8-sig")
for theme, filename in [("Cards", "NotoSansSymbols2-Regular.ttf"), ("Mahjong", "NotoSansSymbols2-Regular.ttf"), ("Emoji", "NotoEmoji.ttf")]:
    section = source.split(f'if (Theme == "{theme}")', 1)[1].split("}", 1)[0]
    codes = [int(x, 16) for x in re.findall(r'\\U([0-9A-Fa-f]{8})', section)]
    assert len(codes) == 26 and len(set(codes)) == 26, (theme, codes)
    with TTFont(root / "Assets" / filename) as font:
        cmap = font.getBestCmap()
        missing = [f"U+{cp:04X}" for cp in codes if cp not in cmap or cmap[cp] == ".notdef"]
        assert not missing, (theme, missing)
    print(f"{theme}: all 26 tile/back glyphs present")
