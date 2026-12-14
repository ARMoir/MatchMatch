# License scope and third-party notices

The root [MIT License](LICENSE) applies to Alex Moir's original code and other material he has the right to license. Third-party fonts are not relicensed under MIT.

## Bundled fonts

| File | Upstream | License |
| --- | --- | --- |
| `MatchMatch/Assets/NotoSansSymbols2-Regular.ttf` | [Google Fonts / Noto Sans Symbols 2](https://github.com/google/fonts/tree/main/ofl/notosanssymbols2) | SIL OFL 1.1; [full notice](MatchMatch/Assets/NotoSansSymbols2-OFL.txt) |
| `MatchMatch/Assets/NotoEmoji.ttf` | [Google Fonts / Noto Emoji](https://github.com/google/fonts/tree/main/ofl/notoemoji) | SIL OFL 1.1; [full notice](MatchMatch/Assets/NotoEmoji-OFL.txt) |

Exact unmodified upstream Git blob IDs: Noto Sans Symbols 2 `caf89dd0e60e23ac39ce18da823095959d409437`; Noto Emoji `c2c26ab612a88a8610ff9cfbb89299bf2aea6c7a` (upstream filename NotoEmoji[wght].ttf). The filename alone was simplified for Android. Both fonts and original copyright/license texts are bundled as Android assets.

## Removed historical material

- Microsoft Segoe UI Symbol (`seguisym.ttf`): proprietary; no redistribution permission established. [Microsoft font licensing FAQ](https://learn.microsoft.com/en-us/typography/fonts/font-faq).
- OpenSansEmoji (`OpenSansEmoji.ttf`): exact match to [MorbZ/OpenSansEmoji](https://github.com/MorbZ/OpenSansEmoji) Git blob `57d86a62bbc96352c570c8e8769b50e557d17263`; upstream Apache 2.0 claim, but underlying Symbola version and notices not independently established. Removed rather than rely on incomplete provenance.
- Historical APKs containing these assets: removed from branch tips and targeted by history cleanup. Original source and layouts preserved.

Do not treat removing files from a branch tip as purging history. Check the cleanup run and remaining refs; GitHub may retain old unreachable objects or cached views. This is a targeted font review, not a complete redistribution audit of all artwork, screenshots or third-party material.
