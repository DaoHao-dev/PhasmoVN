# PhasmoVN

An unofficial Vietnamese translation for **Phasmophobia** with a Windows launcher in English and Vietnamese. It translates 2,489 text entries and offers an optional handwritten font for Vietnamese accents.

**[Download PhasmoVN 2.3 for Windows x64](https://github.com/DaoHao-dev/PhasmoVN/releases/download/v2.3.0/PhasmoVN-2.3.zip)** · [Release notes](https://github.com/DaoHao-dev/PhasmoVN/releases/tag/v2.3.0) · [English guide](GUIDE.txt) · [Hướng dẫn tiếng Việt](HUONG-DAN.txt)

![PhasmoVN home screen with Play on Steam, Settings and the language switch](docs/launcher.png)

> [!WARNING]
> **Single-player only.** Modifying game files can result in a multiplayer ban. Restore the original game file before playing online. Read the [Kinetic Games Code of Conduct](https://www.kineticgames.co.uk/code-of-conduct).

## Get started

You need **Steam build 27442193**, Windows x64 and about **1.8 GB** of free space on the game drive. The launcher checks the game file before making changes. Other builds are unsupported.

1. Close Phasmophobia, extract the release ZIP and run `PhasmoVN-2.3.exe`.
2. Open **Settings**. If the game is missing, click **Browse** and select `Phasmophobia.exe`.
3. Choose a translation mode. The launcher backs up the original file and verifies it using SHA-256.
4. Press **Esc**, click **Play on Steam** and set the in-game text language to **English**. This is the language slot the Vietnamese translation uses.

The launcher starts in English. Click **Tiếng Việt** in the upper right to switch the launcher to Vietnamese, or **English** to switch back. This preference is saved locally and leaves the game files unchanged.

![Translation modes, backup status and restore controls in Settings](docs/settings.png)

| Mode | When to use it |
| --- | --- |
| **Sổ Tay Việt** | Fill in missing Vietnamese accents in the game's handwritten text. |
| **Original font** | Keep Vietnamese accents and use the game's existing fonts. |
| **No accents** | Remove diacritics if some characters still do not display correctly. |

The launcher uses your Steam library artwork when available. The screenshots show the built-in background. The game, Steam artwork and original game files are not included.

## Restore the game

Close Phasmophobia and select **Settings → Restore original**. Keep the backup at `PhasmoVN_Backup\27442193\resources.assets.bak` in your game folder while using the patch.

If Steam updates the game or the file check fails, use **Steam → Properties → Installed Files → Verify integrity of game files**. Never copy a backup from an older build into a newer one.

## Build from source

Run these commands in PowerShell at the repository root on Windows x64 with .NET Framework 4.8 and WPF.

```powershell
.\src\compile.ps1
.\work\qa.exe preview test
```

The compiler produces `PhasmoVN-2.3.exe`. The three bundled patches in `patches/` let you compile without Python or a local copy of the game. The interface test checks both languages, page navigation, camera controls and translation states.

### Rebuild the translation patches

Edit `src/vi*.txt`, `src/ghosts.txt` and `src/odd.txt`. Use Python 3.11 or newer and an unmodified file from the supported Steam build. Replace the example path with your own.

```powershell
python -B src/build.py "D:\SteamLibrary\steamapps\common\Phasmophobia\PhasmoVN_Backup\27442193\resources.assets.bak"
.\src\compile.ps1
.\work\qa.exe roundtrip
```

When `work/vn.gz` exists, the build uses all three patches in `work/`. The round-trip test needs the game closed and a valid original file or backup. It applies all modes to a temporary copy, verifies restoration and checks that an unsupported file stays untouched. Update the three files in `patches/` only after the test passes. Keep game files and the temporary `work/` folder out of Git.

## Credits

Sổ Tay Việt is derived from [Caveat](https://github.com/google/fonts/tree/main/ofl/caveat) by The Caveat Project Authors and distributed under the [SIL Open Font License 1.1](src/OFL-Caveat.txt). It is bundled with the optional font patch and does not require a system-wide installation.
